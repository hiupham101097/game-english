using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    internal sealed class AdventureScene : MonoBehaviour
    {
        private static readonly string[] Maps = { "AdventureForestFork", "AdventureDungeonPassages", "AdventureBattlefield" };
        private static readonly string[] Names = { "Rừng", "Hầm ngục", "Chiến trường" };
        private static readonly string[] Monsters = { "Quái Rêu", "Vệ Binh Đá", "Giáp Cổ" };
        private static readonly Rect[] MonsterSlices =
        {
            new Rect(0f, .117f, .284f, .59f),
            new Rect(.284f, .117f, .382f, .77f),
            new Rect(.666f, .117f, .334f, .77f),
        };
        private static readonly float[] MonsterHeights = { 1.52f, 1.88f, 2.04f };
        private const float Reach = 1.33f;

        private WorldArt art;
        private Camera view;
        private FoundationUi ui;
        private PlayerMotor player;
        private StandaloneInputModule input;
        private SpriteRenderer monsterSprite;
        private Transform monster;
        private RectTransform monsterMarker;
        private RectTransform exitMarker;
        private Button challengeButton;
        private Button practiceBattle;
        private PlacementProfile learner;
        private Button advanceButton;
        private AdventureTrial trial;
        private Vector2 patrolCentre;
        private Vector2 exit;
        private float mapWidth;
        private float patrolTime;
        private float monsterHeight;
        private string monsterName;
        private string nextArea;
        private bool openEncounter;
        private bool inForest;
        private ForestTrailInteraction trail;
        private ForestNavigation forestNavigation;
        private DungeonPortcullis forestGate;
        private Queue<Vector2> walkRoute;
        private Action onArrival;
        private float lastWalkProgress;
        private Vector2 lastStepPosition;
        private DungeonListening dungeon;
        private Button reviewMission;

        internal void Initialize(AdventureRegion region, PlacementProfile profile, Action retreat, Action advance)
        {
            learner = profile;
            int index = (int)region;
            EnglishLevel level = profile.Level;
            ui = FoundationUi.Create();
            Texture2D map = WorldArt.Load(Maps[index]);
            Texture2D explorer = WorldArt.Load("Explorer2D");
            Texture2D monsters = WorldArt.Load("AdventureMonsters");
            bool inDungeon = region == AdventureRegion.Dungeon;
            DungeonListeningLesson listening = inDungeon ? DungeonListeningBank.Load(level) : null;
            if (map == null || explorer == null || monsters == null || (inDungeon && listening == null))
            {
                ui.BeginPlacement();
                ui.ShowPracticeFeedback("Chưa mở được khu này", "Hãy quay lại vườn.", "Về vườn", retreat, null, null);
                enabled = false;
                return;
            }

            art = new WorldArt(transform);
            trial = new AdventureTrial(region, level);
            inForest = region == AdventureRegion.Forest;
            mapWidth = WorldArt.MapHeight * map.width / map.height;
            art.AddMap(map);
            view = art.AddCamera();
            Vector2[][] paths = AdventurePaths.For(region);
            GameObject terrain = art.Place("Adventure trail", Vector2.zero);
            var paving = Array.ConvertAll(paths, path =>
            {
                var collider = terrain.AddComponent<PolygonCollider2D>();
                collider.points = Array.ConvertAll(path, MapPoint);
                collider.isTrigger = true;
                return collider;
            });

            monsterName = GuardianQuest.Find(region, level)?.monster ?? Monsters[index];
            patrolCentre = MapPoint(region switch
            {
                AdventureRegion.Forest => AdventurePaths.ForestMonster,
                AdventureRegion.Dungeon => AdventurePaths.DungeonMonster,
                _ => new Vector2(.50f, .53f),
            });
            Rect bounds = MonsterSlices[index];
            var slice = new Rect(bounds.x * monsters.width, bounds.y * monsters.height, bounds.width * monsters.width,
                bounds.height * monsters.height);
            monsterHeight = MonsterHeights[index];
            Sprite sprite = art.MakeSprite(monsters, slice, new Vector2(.5f, .035f), monsterHeight);
            monsterSprite = art.AddCharacter("Adventure monster", patrolCentre, sprite);
            monster = monsterSprite.transform.parent;
            Vector2 spawn = region switch
            {
                AdventureRegion.Forest => AdventurePaths.ForestStart,
                AdventureRegion.Dungeon => AdventurePaths.DungeonStart,
                _ => new Vector2(.50f, .88f),
            };
            bool CanStand(Vector2 point) => Walkable(paving, point) && (dungeon == null || dungeon.CanStand(point)) &&
                (forestGate == null || !forestGate.Blocks(point)) &&
                (trial.Cleared || (point - (Vector2)monster.position).sqrMagnitude > .20f);
            player = art.AddExplorer(explorer, MapPoint(spawn), CanStand);

            ui.ShowAdventureControls(Names[index], retreat, () => OpenQuest(region));
            monsterMarker = inForest
                ? ui.ForestLandmark(monsterName, 142, () => SeekForest(AdventurePaths.ForestGuardianApproach, OpenEncounter))
                : ui.CreateVillageMarker(monsterName, 156);
            challengeButton = ui.VillageAction(inDungeon ? "Mở cổng đá" : "Thách đấu", OpenEncounter);
            challengeButton.gameObject.SetActive(false);
            if (region == AdventureRegion.Battlefield)
            {
                practiceBattle = ui.VillageAction("Đấu luyện", OpenEncounter);
                practiceBattle.gameObject.SetActive(trial.Cleared);
            }
            if (inForest)
            {
                Sprite rail = art.MakeSprite(Texture2D.whiteTexture, WorldArt.Full(Texture2D.whiteTexture), new Vector2(.5f, .5f), 1f);
                forestGate = new DungeonPortcullis(art, rail, "Forest Gate", MapPoint(AdventurePaths.ForestGate), 1f, .92f, 1.21f);
                if (trial.Cleared) forestGate.Open(true);
                forestNavigation = new ForestNavigation(MapPoint, CanStand);
                trail = new ForestTrailInteraction(ui, trial, MapPoint, SeekForest);
                var review = DailyReview.For(level.ToString(), profile.Age);
                if (review?.ForestReady == true)
                    reviewMission = ui.CreateForestReviewButton(() =>
                        SeekForest(AdventurePaths.ForestSignApproach, () => OpenReviewMission(review)));
            }
            if (inDungeon)
                dungeon = new DungeonListening(ui, art, listening, trial, MapPoint);

            if (region != AdventureRegion.Battlefield)
            {
                nextArea = Names[index + 1];
                exit = MapPoint(inForest ? AdventurePaths.ForestExit : AdventurePaths.DungeonExit);
                exitMarker = inForest
                    ? ui.ForestLandmark(nextArea, 145, () => SeekForest(AdventurePaths.ForestExit, advance))
                    : ui.CreateVillageMarker(nextArea, 152);
                advanceButton = ui.VillageAction(region == AdventureRegion.Forest ? "Vào hầm ngục" : "Ra chiến trường", advance);
                advanceButton.gameObject.SetActive(false);
                exitMarker.gameObject.SetActive(trial.Cleared);
            }

            input = EventSystem.current.GetComponent<StandaloneInputModule>();
            monster.gameObject.SetActive(!trial.Cleared);
            monsterMarker.gameObject.SetActive(!trial.Cleared && !trial.NeedsForestTrail);
            FrameMap();
        }

        private void OpenReviewMission(DailyReview review)
        {
            openEncounter = true;
            ui.BeginEncounter();
            ShowCard();

            void ShowCard() => ui.ShowDailyReviewCard("Rừng · Chỉ dẫn của Mira", review.Forest, CloseEncounter, choice =>
            {
                bool correct = choice == review.Forest.correct;
                ui.ShowLibraryExplanation(correct ? "Đúng · Đã đọc được chỉ dẫn" : "Thử lại chỉ dẫn",
                    review.Forest.Feedback(choice), correct ? "Đi theo chỉ dẫn" : "Thử lại",
                    correct ? Follow : ShowCard, null, null, CloseEncounter, "Về rừng");
            });

            void Follow()
            {
                CloseEncounter();
                Vector2 destination = review.Destination == ForestTrailSide.WoodenBridge ? AdventurePaths.ForestBridge : AdventurePaths.ForestArch;
                SeekForest(destination, () =>
                {
                    review.CompleteForest();
                    reviewMission.gameObject.SetActive(false);
                    openEncounter = true;
                    ui.BeginEncounter();
                    ui.ShowPracticeFeedback("Đã đến đúng điểm hẹn", "Bạn đã dùng chỉ dẫn tiếng Anh để tìm đường.",
                        "Tiếp tục đi", CloseEncounter, null, null);
                });
            }
        }

        private void Update()
        {
            if (openEncounter)
                return;

            BaseInput controls = input.input;
            var keyboard = new Vector2(controls.GetAxisRaw("Village Horizontal"), controls.GetAxisRaw("Village Vertical"));
            Vector2 manual = keyboard + ui.TouchMove;
            if (manual.sqrMagnitude > .01f) CancelWalk();
            player.Move(walkRoute == null ? manual : FollowWalk(), Time.deltaTime);
            if (openEncounter) return;
            if (!trial.Cleared && !Near(monster.position))
                Patrol();
            forestGate?.Animate(Time.deltaTime);
            trail?.Update(player.transform.position);
            if (inForest) monsterMarker.gameObject.SetActive(!trial.Cleared && !trial.NeedsForestTrail);
            dungeon?.Update(player.transform.position, Time.deltaTime);
            bool challenge = CanChallenge();
            bool advance = trial.Cleared && advanceButton != null && Near(exit, dungeon == null ? Reach : .48f);
            challengeButton.gameObject.SetActive(challenge);
            if (advanceButton != null)
                advanceButton.gameObject.SetActive(advance);

            if (!controls.GetButtonDown("Talk to Mira"))
                return;
            CancelWalk();
            if (challenge || (practiceBattle != null && trial.Cleared))
                OpenEncounter();
            else if (advance)
                advanceButton.onClick.Invoke();
            else if (dungeon != null)
                dungeon.Interact();
            else
                trail?.Interact();
        }

        private void SeekForest(Vector2 point, Action arrived)
        {
            if (openEncounter) return;
            Vector2 target = MapPoint(point);
            Queue<Vector2> route = forestNavigation.FindRoute(player.transform.position, target);
            CancelWalk();
            if (route == null)
            {
                trail.ShowCannotReach();
                return;
            }
            walkRoute = route;
            onArrival = arrived;
            lastWalkProgress = Time.unscaledTime;
            lastStepPosition = player.transform.position;
        }

        private Vector2 FollowWalk()
        {
            Vector2 position = player.transform.position;
            if ((position - lastStepPosition).sqrMagnitude > .0001f)
            {
                lastWalkProgress = Time.unscaledTime;
                lastStepPosition = position;
            }
            while (walkRoute.Count > 0 && (walkRoute.Peek() - position).sqrMagnitude <= .10f * .10f)
                walkRoute.Dequeue();
            if (walkRoute.Count == 0)
            {
                Action finished = onArrival;
                CancelWalk();
                finished();
                return Vector2.zero;
            }
            if (Time.unscaledTime - lastWalkProgress > 1.2f)
            {
                CancelWalk();
                trail.ShowCannotReach();
                return Vector2.zero;
            }
            Vector2 delta = walkRoute.Peek() - position;
            return delta.normalized * Mathf.Min(1f, delta.magnitude * 5f);
        }

        private void CancelWalk()
        {
            walkRoute = null;
            onArrival = null;
        }

        private void Patrol()
        {
            patrolTime += Time.deltaTime;
            float range = dungeon != null ? .29f : inForest ? .52f : 1.15f;
            Vector2 next = patrolCentre + Vector2.right * (range * Mathf.Sin(patrolTime * 1.15f));
            monsterSprite.flipX = next.x > monster.position.x;
            monster.position = next;
            monsterSprite.sortingOrder = Mathf.RoundToInt(-100 * next.y);
            monsterSprite.transform.localScale = new Vector3(1f, 1f + .033f * Mathf.Sin(patrolTime * 5), 1f);
        }

        private bool Near(Vector2 point, float reach = Reach) =>
            (point - (Vector2)player.transform.position).sqrMagnitude <= reach * reach;

        private bool CanChallenge() => !trial.Cleared && !trial.NeedsForestTrail && !trial.NeedsDungeonPassage && Near(monster.position);

        private static bool Walkable(PolygonCollider2D[] paths, Vector2 point)
        {
            foreach (PolygonCollider2D path in paths)
                if (path.OverlapPoint(point))
                    return true;
            return false;
        }

        private void LateUpdate() => FrameMap();

        private void FrameMap()
        {
            view.orthographicSize = Mathf.Max(WorldArt.MapHeight, mapWidth / view.aspect) * .5f;
            Vector3 markerOffset = inForest ? new Vector3(1.65f, .93f, 0) : Vector3.up * (monsterHeight + .24f);
            ui.PositionVillageMarker(monsterMarker, view.WorldToScreenPoint(monster.position + markerOffset));
            if (exitMarker != null)
                ui.PositionVillageMarker(exitMarker, view.WorldToScreenPoint(exit + Vector2.up * (inForest ? -.06f : .36f)));
            trail?.Frame(view);
            dungeon?.Frame(view);
        }

        private void OpenQuest(AdventureRegion region)
        {
            if (openEncounter) return;
            CancelWalk();
            player.Move(Vector2.zero, 0f);
            openEncounter = true;
            ui.BeginEncounter();
            var level = learner.Level;
            int index = (int)region;
            string badge = GuardianQuest.Badge(region, level);
            int step = GuardianQuest.Progress(region, level);
            var quest = GuardianQuest.Find(region, level);
            if (quest == null)
            {
                ui.ShowPracticeFeedback("Chưa mở được nhiệm vụ", "Hãy thử lại sau.", "Quay lại", CloseEncounter, null, null);
                return;
            }
            if (!trial.Cleared)
            {
                string goal = region switch
                {
                    AdventureRegion.Forest => trial.NeedsForestTrail ? "Đọc biển chỉ đường và tìm đúng lối." : "Gặp Quái Rêu để mở lối vào hầm ngục.",
                    AdventureRegion.Dungeon => trial.NeedsDungeonPassage ? "Nghe chỉ dẫn và chọn đúng cửa." : "Nghe mật lệnh và chọn hai cổ tự theo thứ tự.",
                    _ => $"Thách đấu Giáp Cổ. Đã phá {trial.BrokenWards}/2 lớp khiên."
                };
                ui.ShowPracticeFeedback(Names[index] + " · " + level, goal + "\nVượt ải để nhận nhiệm vụ từ " + monsterName + ".",
                    "Quay lại", CloseEncounter, null, null);
                return;
            }

            void Summary(bool earned)
            {
                ui.ShowGuardianCollection((earned ? "Nhận huy hiệu · " : "Huy hiệu · ") + badge,
                    level, MonsterSlices, quest, CloseEncounter);
            }

            void Ask()
            {
                if (step == 2) { Summary(false); return; }
                bool handled = false;
                ui.ShowGuardianReply(monsterName, MonsterSlices[index], badge, quest, step, correct =>
                {
                    if (handled) return;
                    handled = true;
                    if (!correct)
                    {
                        quest.MarkPractice(1 << step);
                        ui.ShowLibraryExplanation("Thử lại lời đáp", quest.lines[step] + "\n\nBạn chọn sai · " + quest.others[step] +
                            "\n\nGợi ý · " + (step == 0 ? quest.firstNote : quest.note) + "\n\nLời đáp phù hợp · " + quest.answers[step],
                            "Thử lại", Ask, null, null, CloseEncounter, "Để sau");
                        return;
                    }
                    quest.CompleteReply(step);
                    step++;
                    if (step == 2) Summary(true);
                    else Ask();
                }, CloseEncounter);
            }
            Ask();
        }

        private void OpenEncounter()
        {
            if (openEncounter || (!CanChallenge() && !(practiceBattle != null && trial.Cleared)))
                return;
            player.Move(Vector2.zero, 0f);
            openEncounter = true;
            ui.BeginEncounter();
            if (practiceBattle != null)
                new BattleDuel(ui, trial, learner, CloseEncounter).Show();
            else if (dungeon == null)
                ShowQuestion();
            else
                dungeon.ShowSeal(() => ui.ShowPracticeFeedback("Cổng đá đã mở", "Đi qua cổng để ra Chiến trường.",
                    "Tiếp tục đi", CloseEncounter, null, null), CloseEncounter);
        }

        private void ShowQuestion()
        {
            PracticeQuestion question = trial.Question;
            ui.ShowWardQuestion(monsterName + " · Dấu đường", question, option =>
            {
                if (!trial.Answer(question, option))
                    ui.ShowPracticeFeedback("Chưa đúng", AnswerFeedback.Choice(question,option), "Thử lại", ShowQuestion, "Rút lui", CloseEncounter);
                else
                    ui.ShowPracticeFeedback("Đã mở đường tới " + nextArea, question.explanation,
                        "Tiếp tục đi", CloseEncounter, null, null);
            }, CloseEncounter, trial.QuestionTranslation);
        }

        internal bool TryCloseEncounter()
        {
            if (!openEncounter)
                return false;
            CloseEncounter();
            return true;
        }

        private void CloseEncounter()
        {
            ui.CloseEncounter();
            openEncounter = false;
            if (!trial.Cleared)
                return;
            if (practiceBattle != null) practiceBattle.gameObject.SetActive(true);
            forestGate?.Open(false);
            trail?.ShowCleared();
            monster.gameObject.SetActive(false);
            monsterMarker.gameObject.SetActive(false);
            challengeButton.gameObject.SetActive(false);
            if (exitMarker != null)
                exitMarker.gameObject.SetActive(true);
        }

        private Vector2 MapPoint(Vector2 point) => new Vector2((point.x - .5f) * mapWidth, (.5f - point.y) * WorldArt.MapHeight);

        private void OnDestroy() => art?.Dispose();
    }

    internal sealed class ForestTrailInteraction
    {
        private readonly FoundationUi ui;
        private readonly AdventureTrial trial;
        private readonly Vector2 sign;
        private readonly Vector2 arch;
        private readonly Vector2 bridge;
        private readonly RectTransform signMarker;
        private readonly RectTransform archMarker;
        private readonly RectTransform bridgeMarker;
        private readonly RectTransform panel;
        private readonly RectTransform status;
        private readonly Text objective;
        private readonly Text feedback;
        private readonly Button read;
        private readonly Button inspect;
        private ForestTrailSide? nearbyTrail;
        private bool readSign;

        internal ForestTrailInteraction(FoundationUi ui, AdventureTrial trial, Func<Vector2, Vector2> mapPoint,
            Action<Vector2, Action> seek)
        {
            this.ui = ui;
            this.trial = trial;
            sign = mapPoint(AdventurePaths.ForestSignApproach);
            arch = mapPoint(AdventurePaths.ForestArch);
            bridge = mapPoint(AdventurePaths.ForestBridge);
            signMarker = ui.ForestLandmark("Biển chỉ đường", 156, () => seek(AdventurePaths.ForestSignApproach, Read));
            archMarker = ui.ForestLandmark("Vòm đá", 130, () => seek(AdventurePaths.ForestArch, () => Inspect(ForestTrailSide.StoneArch)));
            bridgeMarker = ui.ForestLandmark("Cầu gỗ", 130, () => seek(AdventurePaths.ForestBridge, () => Inspect(ForestTrailSide.WoodenBridge)));
            panel = ui.CreateForestClue(trial.Clue, out feedback);
            objective = ui.CreateForestObjective();
            status = (RectTransform)objective.transform.parent;
            panel.gameObject.SetActive(false);
            read = ui.VillageAction("Đọc biển", Read);
            inspect = ui.VillageAction("Kiểm tra lối đi", InspectNearby);
            read.gameObject.SetActive(false);
            inspect.gameObject.SetActive(false);
            if (trial.Cleared) ShowCleared();
            else if (!trial.NeedsForestTrail) ShowTrailFound();
            else objective.text = "Bấm Biển chỉ đường hoặc tới gần rồi nhấn E.";
        }

        internal void Update(Vector2 player)
        {
            if (!trial.NeedsForestTrail)
                return;

            nearbyTrail = Near(player, arch) ? ForestTrailSide.StoneArch :
                Near(player, bridge) ? ForestTrailSide.WoodenBridge : (ForestTrailSide?)null;
            read.gameObject.SetActive(!readSign && Near(player, sign));
            inspect.gameObject.SetActive(nearbyTrail.HasValue);
        }

        internal void Frame(Camera view)
        {
            ui.PositionVillageMarker(signMarker, view.WorldToScreenPoint(sign + new Vector2(-1.22f, .64f)));
            ui.PositionVillageMarker(archMarker, view.WorldToScreenPoint(arch + Vector2.up * .65f));
            ui.PositionVillageMarker(bridgeMarker, view.WorldToScreenPoint(bridge + Vector2.up * .65f));
        }

        internal void Interact()
        {
            if (read.gameObject.activeSelf)
                Read();
            else if (inspect.gameObject.activeSelf)
                InspectNearby();
        }

        internal void ShowCleared()
        {
            HideLandmarks();
            objective.text = "Cổng đã mở. Đi tới Hầm ngục.";
        }

        internal void ShowCannotReach()
        {
            if (panel.gameObject.activeSelf)
                feedback.text = "Chưa tới được đó. Đi men theo lối mòn rồi bấm lại.";
            else
                objective.text = "Chưa tới được đó. Đi men theo lối mòn rồi bấm lại.";
        }

        private void Read()
        {
            if (!trial.NeedsForestTrail)
                return;
            readSign = true;
            read.gameObject.SetActive(false);
            status.gameObject.SetActive(false);
            panel.gameObject.SetActive(true);
            feedback.text = "Bấm vào lối đã chọn hoặc đi tới đó rồi nhấn E.";
        }

        private void InspectNearby()
        {
            if (nearbyTrail.HasValue) Inspect(nearbyTrail.Value);
        }

        private void Inspect(ForestTrailSide side)
        {
            if (!trial.NeedsForestTrail)
                return;
            if (!readSign)
            {
                objective.text = "Đọc Biển chỉ đường trước khi thử lối này.";
                return;
            }
            if (!trial.FollowForestTrail(side))
            {
                feedback.text = trial.Clue.Hint;
                return;
            }
            ShowTrailFound();
        }

        private void ShowTrailFound()
        {
            HideLandmarks();
            objective.text = "Đã tìm thấy dấu đường. Tới gặp Quái Rêu.";
        }

        private void HideLandmarks()
        {
            read.gameObject.SetActive(false);
            inspect.gameObject.SetActive(false);
            signMarker.gameObject.SetActive(false);
            archMarker.gameObject.SetActive(false);
            bridgeMarker.gameObject.SetActive(false);
            panel.gameObject.SetActive(false);
            status.gameObject.SetActive(true);
        }

        private static bool Near(Vector2 player, Vector2 point) => (player - point).sqrMagnitude <= .95f * .95f;
    }
}
