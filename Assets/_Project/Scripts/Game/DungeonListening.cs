using System;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    internal enum DungeonDoor { Crystal, Flame, Pillar }
    internal enum DungeonRune { Moon, Sun, Star }

    [Serializable]
    internal sealed class DungeonListeningBank
    {
        public DungeonListeningLesson[] lessons;

        internal static DungeonListeningLesson Load(EnglishLevel level)
        {
            TextAsset asset = Resources.Load<TextAsset>("DungeonListening");
            if (asset == null)
                return null;

            try
            {
                var bank = JsonUtility.FromJson<DungeonListeningBank>(asset.text);
                int index = (int)level;
                if (bank?.lessons?.Length != 6 || bank.lessons[index] == null)
                    return null;
                DungeonListeningLesson lesson = bank.lessons[index];
                return lesson.IsValid(level) ? lesson : null;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }

    [Serializable]
    internal sealed class DungeonListeningLesson
    {
        public string level;
        public string door;
        public string passage;
        public string doorHint;
        public string firstRune;
        public string secondRune;
        public string seal;
        public string sealHint;

        internal DungeonDoor Door => Enum.Parse<DungeonDoor>(door);
        internal DungeonRune FirstRune => Enum.Parse<DungeonRune>(firstRune);
        internal DungeonRune SecondRune => Enum.Parse<DungeonRune>(secondRune);
        internal AudioClip PassageClip { get; private set; }
        internal AudioClip SealClip { get; private set; }

        internal bool IsValid(EnglishLevel expected)
        {
            if (level != expected.ToString() || !MiraLessonData.HasText(passage, doorHint, seal, sealHint) ||
                !NamedValue<DungeonDoor>(door) || !NamedValue<DungeonRune>(firstRune) ||
                !NamedValue<DungeonRune>(secondRune) || firstRune == secondRune)
                return false;
            PassageClip = Resources.Load<AudioClip>("LearningAudio/DungeonPassage" + level);
            SealClip = Resources.Load<AudioClip>("LearningAudio/DungeonSeal" + level);
            return PassageClip != null && SealClip != null;
        }

        private static bool NamedValue<T>(string value) where T : struct, Enum =>
            Enum.TryParse(value, out T parsed) && parsed.ToString() == value && Enum.IsDefined(typeof(T), parsed);
    }

    internal sealed class DungeonListening
    {
        private static readonly string[] DoorNames = { "Crystal Door", "Flame Door", "Pillar Door" };
        private const float Reach = .94f;
        private readonly FoundationUi ui;
        private readonly DungeonListeningLesson lesson;
        private readonly AdventureTrial trial;
        private readonly DungeonPortcullis[] doors;
        private readonly DungeonPortcullis seal;
        private readonly RectTransform[] markers;
        private readonly RectTransform echoMarker;
        private readonly RectTransform instructions;
        private readonly Text doorFeedback;
        private readonly Text transcript;
        private readonly Vector2 echo;
        private readonly Button hear;
        private readonly Button inspect;
        private int nearbyDoor = -1;
        private bool heard;
        private bool heardSeal;
        private DungeonRune? selectedRune;
        private Text sealFeedback;

        internal DungeonListening(FoundationUi ui, WorldArt art, DungeonListeningLesson lesson, AdventureTrial trial,
            Func<Vector2, Vector2> mapPoint)
        {
            this.ui = ui;
            this.lesson = lesson;
            this.trial = trial;
            Sprite bar = art.MakeSprite(Texture2D.whiteTexture, WorldArt.Full(Texture2D.whiteTexture), new Vector2(.5f, .5f), 1f);
            doors = new DungeonPortcullis[DoorNames.Length];
            markers = new RectTransform[doors.Length];
            for (int i = 0; i < doors.Length; i++)
            {
                Vector2 point = mapPoint(AdventurePaths.DungeonDoors[i]);
                doors[i] = new DungeonPortcullis(art, bar, DoorNames[i], point, .94f, .95f, 1.28f);
                markers[i] = ui.CreateVillageMarker(DoorNames[i], 155);
            }
            seal = new DungeonPortcullis(art, bar, "Rune Gate", mapPoint(AdventurePaths.DungeonSeal), 1.30f, 1.31f, 1.45f);
            echo = mapPoint(AdventurePaths.DungeonEcho);
            echoMarker = ui.CreateVillageMarker("Đá vọng âm", 148);
            instructions = ui.CreateDungeonDirections(lesson.level, lesson.passage, PlayDirections, out doorFeedback, out transcript);
            instructions.gameObject.SetActive(false);
            hear = ui.VillageAction("Nghe chỉ dẫn", PlayDirections);
            inspect = ui.VillageAction("Thử mở cửa", OpenNearbyDoor);
            hear.gameObject.SetActive(false);
            inspect.gameObject.SetActive(false);

            if (!trial.NeedsDungeonPassage)
                RevealPassage(true);
            if (trial.Cleared)
                seal.Open(true);
        }

        internal bool CanStand(Vector2 point)
        {
            if (seal.Blocks(point))
                return false;
            foreach (DungeonPortcullis door in doors)
                if (door.Blocks(point))
                    return false;
            return true;
        }

        internal void Update(Vector2 player, float deltaTime)
        {
            foreach (DungeonPortcullis door in doors)
                door.Animate(deltaTime);
            seal.Animate(deltaTime);
            if (!trial.NeedsDungeonPassage)
                return;

            nearbyDoor = -1;
            if (heard)
            {
                for (int i = 0; i < doors.Length; i++)
                    if (Near(player, doors[i].Position + Vector2.down * .37f))
                        nearbyDoor = i;
            }
            hear.gameObject.SetActive(!heard && Near(player, echo));
            inspect.gameObject.SetActive(nearbyDoor >= 0);
        }

        internal void Frame(Camera view)
        {
            ui.PositionVillageMarker(echoMarker, view.WorldToScreenPoint(echo + new Vector2(-.70f, .55f)));
            for (int i = 0; i < doors.Length; i++)
                ui.PositionVillageMarker(markers[i], view.WorldToScreenPoint(doors[i].Position + Vector2.up * 1.23f));
        }

        internal void Interact()
        {
            if (inspect.gameObject.activeSelf)
                OpenNearbyDoor();
            else if (hear.gameObject.activeSelf)
                PlayDirections();
        }

        internal void ShowSeal(Action cleared, Action retreat)
        {
            heardSeal = false;
            selectedRune = null;
            sealFeedback = ui.ShowDungeonSeal(lesson, () =>
            {
                heardSeal = true;
                if (!selectedRune.HasValue)
                    sealFeedback.text = "Chọn biểu tượng thứ nhất.";
                ui.PlayPracticeAudio(lesson.SealClip);
            }, rune => SelectRune(rune, cleared), retreat);
        }

        private void SelectRune(DungeonRune rune, Action cleared)
        {
            if (!heardSeal)
            {
                sealFeedback.text = "Nghe mật lệnh để biết thứ tự.";
                return;
            }
            if (!selectedRune.HasValue)
            {
                selectedRune = rune;
                sealFeedback.text = $"Đã chọn {rune}. Chọn biểu tượng thứ hai.";
                return;
            }
            bool unlocked = trial.OpenDungeonSeal(lesson, selectedRune.Value, rune);
            selectedRune = null;
            if (!unlocked)
            {
                sealFeedback.text = lesson.sealHint;
                return;
            }
            seal.Open(false);
            cleared();
        }

        private void PlayDirections()
        {
            heard = true;
            hear.gameObject.SetActive(false);
            instructions.gameObject.SetActive(true);
            ui.PlayPracticeAudio(lesson.PassageClip);
        }

        private void OpenNearbyDoor()
        {
            if (!heard || nearbyDoor < 0)
                return;
            if (trial.OpenDungeonPassage(lesson, (DungeonDoor)nearbyDoor))
            {
                ui.StopPracticeAudio();
                RevealPassage(false);
            }
            else
            {
                transcript.gameObject.SetActive(false);
                doorFeedback.gameObject.SetActive(true);
                doorFeedback.text = "Cửa vẫn khóa. " + lesson.doorHint;
            }
        }

        private void RevealPassage(bool instant)
        {
            int index = (int)lesson.Door;
            doors[index].Open(instant);
            markers[index].GetComponentInChildren<Text>().text = DoorNames[index] + " · Mở";
            echoMarker.gameObject.SetActive(false);
            instructions.gameObject.SetActive(false);
            hear.gameObject.SetActive(false);
            inspect.gameObject.SetActive(false);
        }

        private static bool Near(Vector2 player, Vector2 target) => (player - target).sqrMagnitude <= Reach * Reach;
    }

    internal sealed class DungeonPortcullis
    {
        private readonly BoxCollider2D barrier;
        private readonly Transform grate;
        private float opening;
        private bool lifting;
        internal Vector2 Position => barrier.transform.position;

        internal DungeonPortcullis(WorldArt art, Sprite sprite, string name, Vector2 location, float width, float height, float blockWidth)
        {
            GameObject frame = art.Place(name + " lock", location);
            barrier = frame.AddComponent<BoxCollider2D>();
            barrier.size = new Vector2(blockWidth, .50f);
            barrier.isTrigger = true;
            var gate = new GameObject("Portcullis");
            grate = gate.transform;
            grate.SetParent(frame.transform, false);
            int order = Mathf.RoundToInt(-100 * location.y) + 2;
            Color32 iron = new Color32(45, 42, 49, 255);
            Color32 edge = new Color32(151, 116, 75, 255);
            for (int i = 0; i < 5; i++)
            {
                float x = width * (i - 2) / 4f;
                Rail(sprite, new Vector2(x, height * .5f), new Vector2(.09f, height), iron, order);
                Rail(sprite, new Vector2(x - .018f, height * .52f), new Vector2(.018f, height * .91f), edge, order + 1);
            }
            Rail(sprite, new Vector2(0, height * .28f), new Vector2(width + .09f, .09f), iron, order + 2);
            Rail(sprite, new Vector2(0, height * .74f), new Vector2(width + .09f, .09f), edge, order + 2);
        }

        internal bool Blocks(Vector2 point) => barrier.enabled && barrier.OverlapPoint(point);

        internal void Open(bool instant)
        {
            barrier.enabled = false;
            lifting = !instant;
            if (instant) grate.gameObject.SetActive(false);
        }

        internal void Animate(float deltaTime)
        {
            if (!lifting)
                return;
            opening = Mathf.MoveTowards(opening, 1f, deltaTime * 2.8f);
            grate.localPosition = Vector3.up * (opening * .8f);
            grate.localScale = new Vector3(1f, 1f - opening, 1f);
            if (opening >= 1f)
            {
                lifting = false;
                grate.gameObject.SetActive(false);
            }
        }

        private void Rail(Sprite sprite, Vector2 position, Vector2 size, Color color, int sorting)
        {
            var part = new GameObject("Iron bar", typeof(SpriteRenderer));
            part.transform.SetParent(grate, false);
            part.transform.localPosition = position;
            part.transform.localScale = new Vector3(size.x, size.y, 1f);
            SpriteRenderer renderer = part.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = sorting;
        }
    }
}
