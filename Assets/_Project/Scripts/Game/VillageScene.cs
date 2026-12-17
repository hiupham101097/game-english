using System;
using EnglishAdventure.Diagnostics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed class VillageScene : MonoBehaviour
    {
        private const float GuideHeight = 1.72f;
        private const float TalkRadius = 1.35f;
        private static readonly Vector2[] PavingOutline =
        {
            new Vector2(.44f, .94f), new Vector2(.44f, .85f), new Vector2(.405f, .80f),
            new Vector2(.27f, .76f), new Vector2(.17f, .68f), new Vector2(.12f, .57f),
            new Vector2(.14f, .46f), new Vector2(.21f, .37f), new Vector2(.34f, .29f),
            new Vector2(.49f, .26f), new Vector2(.62f, .29f), new Vector2(.76f, .35f),
            new Vector2(.85f, .44f), new Vector2(.88f, .55f), new Vector2(.84f, .66f),
            new Vector2(.76f, .73f), new Vector2(.61f, .80f), new Vector2(.56f, .85f), new Vector2(.56f, .94f),
        };
        private static readonly Vector2[] GardenOutline =
        {
            new Vector2(.453f, .026f), new Vector2(.547f, .026f), new Vector2(.555f, .365f),
            new Vector2(.64f, .394f), new Vector2(.72f, .438f), new Vector2(.80f, .516f),
            new Vector2(.833f, .60f), new Vector2(.823f, .68f), new Vector2(.779f, .758f),
            new Vector2(.678f, .827f), new Vector2(.554f, .869f), new Vector2(.44f, .868f),
            new Vector2(.321f, .828f), new Vector2(.22f, .761f), new Vector2(.163f, .685f),
            new Vector2(.154f, .607f), new Vector2(.183f, .525f), new Vector2(.267f, .446f),
            new Vector2(.362f, .397f), new Vector2(.442f, .368f),
        };

        private WorldArt art;
        private PolygonCollider2D paving;
        private Collider2D crystalBase;
        private Camera villageCamera;
        private FoundationUi ui;
        private StandaloneInputModule inputModule;
        private PlayerMotor player;
        private VillageStop[] stops;
        private VillageStop activeStop;
        private float mapWidth;
        private bool gardenArea;
#if UNITY_EDITOR
        private bool movementObserved;
#endif

        internal void Initialize(MiraLessonStatus lessonStatus, EnglishLevel level, bool garden, bool atGardenGate,
            Action back, Action meetMira, Action openLibrary, Action openVocabulary, Action changeArea,
            Action openSpeaking, Action openWriting, Action openForest)
        {
            gardenArea = garden;
            ui = FoundationUi.Create();
            Texture2D map = WorldArt.Load(garden ? "VillageGarden2D" : "VillageMap2D");
            Texture2D guide = WorldArt.Load("Mira2D");
            Texture2D explorerSheet = WorldArt.Load("Explorer2D");
            if (map == null || guide == null || explorerSheet == null)
            {
                ui.BeginPlacement();
                ui.ShowPracticeFeedback("Chưa mở được làng", "Hãy thử mở lại làng.", "Về menu", back, null, null);
                enabled = false;
                return;
            }

            art = new WorldArt(transform);
            mapWidth = WorldArt.MapHeight * map.width / map.height;
            art.AddMap(map);
            BuildPaving();

            Vector2 miraPosition = MapPoint(new Vector2(.54f, .565f));
            if (!garden)
            {
                Sprite mira = art.MakeSprite(guide, WorldArt.Full(guide), new Vector2(.49f, .012f), GuideHeight);
                art.AddCharacter("Mira", miraPosition, mira);
            }

            var spawn = new Vector2(.5f, garden ? .21f : atGardenGate ? .82f : .855f);
            player = art.AddExplorer(explorerSheet, MapPoint(spawn),
                point => paving.OverlapPoint(point) && (crystalBase == null || !crystalBase.OverlapPoint(point)));

            villageCamera = art.AddCamera();

            inputModule = EventSystem.current.GetComponent<StandaloneInputModule>();
            ui.ShowVillageControls(lessonStatus, level, back, garden);
            stops = garden ? new[]
            {
                CreateStop("Quảng trường", "Về quảng trường", 150, MapPoint(new Vector2(.50f, .055f)),
                    MapPoint(new Vector2(.50f, .12f)), changeArea, .85f),
                CreateStop("Luyện nói", "Luyện nói", 132, MapPoint(new Vector2(.32f, .66f)),
                    MapPoint(new Vector2(.32f, .615f)), openSpeaking),
                CreateStop("Luyện viết", "Luyện viết", 132, MapPoint(new Vector2(.68f, .66f)),
                    MapPoint(new Vector2(.68f, .615f)), openWriting),
                CreateStop("Rừng", "Vào rừng", 94, MapPoint(new Vector2(.50f, .84f)),
                    MapPoint(new Vector2(.50f, .88f)), openForest, .9f),
            } : new[]
            {
                CreateStop("Mira", "Gặp Mira", 88, miraPosition, miraPosition + Vector2.up * (GuideHeight + .26f), meetMira),
                CreateStop("Thư viện", "Vào thư viện", 126, MapPoint(new Vector2(.255f, .408f)),
                    MapPoint(new Vector2(.215f, .336f)), openLibrary),
                CreateStop("Sổ từ vựng", "Mở sổ từ vựng", 136, MapPoint(new Vector2(.754f, .432f)),
                    MapPoint(new Vector2(.782f, .360f)), openVocabulary),
                CreateStop("Vườn học", "Ra vườn học", 122, MapPoint(new Vector2(.50f, .975f)),
                    MapPoint(new Vector2(.50f, .963f)), changeArea, .85f),
            };
            FrameVillage();
        }

        private void Update()
        {
            BaseInput input = inputModule.input;
            var keyboard = new Vector2(input.GetAxisRaw("Village Horizontal"), input.GetAxisRaw("Village Vertical"));
            Vector2 movement = keyboard + ui.TouchMove;
#if UNITY_EDITOR
            if (!movementObserved && movement.sqrMagnitude > 0.01f)
            {
                movementObserved = true;
                PlaytestTrace.Mark(PlaytestEvent.MovementInputStarted);
            }
#endif
            player.Move(movement, Time.deltaTime);
            VillageStop nearest = FindStop();
            if (activeStop != nearest)
            {
                if (activeStop != null) activeStop.Button.gameObject.SetActive(false);
                activeStop = nearest;
                if (nearest != null) nearest.Button.gameObject.SetActive(true);
                if (!gardenArea && nearest == stops[0])
                    PlaytestTrace.Mark(PlaytestEvent.MiraInRange);
            }

            if (input.GetButtonDown("Talk to Mira"))
                Interact();
        }

        private void LateUpdate() => FrameVillage();

        private void FrameVillage()
        {
            villageCamera.orthographicSize = Mathf.Max(WorldArt.MapHeight, mapWidth / villageCamera.aspect) * .5f;
            foreach (VillageStop stop in stops)
                ui.PositionVillageMarker(stop.Marker, villageCamera.WorldToScreenPoint(stop.MarkerPosition));
        }

        private VillageStop CreateStop(string label, string action, float width, Vector2 approach, Vector2 marker,
            Action open, float radius = TalkRadius)
        {
            Button button = ui.VillageAction(action, Interact);
            button.gameObject.SetActive(false);
            return new VillageStop(approach, marker, ui.CreateVillageMarker(label, width), button, open, radius);
        }

        private VillageStop FindStop()
        {
            VillageStop found = null;
            float best = float.PositiveInfinity;
            foreach (VillageStop stop in stops)
            {
                float distance = ((Vector2)player.transform.position - stop.Approach).sqrMagnitude;
                if (distance > best || distance > stop.RadiusSquared)
                    continue;
                best = distance;
                found = stop;
            }
            return found;
        }

        private void Interact()
        {
            VillageStop stop = FindStop();
            if (stop == null)
                return;
            if (!gardenArea && stop == stops[0])
                PlaytestTrace.Mark(PlaytestEvent.MiraInteracted);
            stop.Open();
        }

        private void BuildPaving()
        {
            // Collision is traced just inside the painted curb so the feet stay on the paving.
            paving = art.Place("Walkable paving", Vector2.zero).AddComponent<PolygonCollider2D>();
            paving.points = Array.ConvertAll(gardenArea ? GardenOutline : PavingOutline, MapPoint);
            paving.isTrigger = true;

            if (gardenArea)
                return;
            var baseCollider = art.Place("Knowledge Crystal", MapPoint(new Vector2(.50f, .35f))).AddComponent<BoxCollider2D>();
            baseCollider.size = new Vector2(mapWidth * .11f, WorldArt.MapHeight * .18f);
            baseCollider.isTrigger = true;
            crystalBase = baseCollider;
        }

        private Vector2 MapPoint(Vector2 point) => new Vector2((point.x - .5f) * mapWidth, (.5f - point.y) * WorldArt.MapHeight);

        private void OnDestroy() => art?.Dispose();

        private sealed class VillageStop
        {
            internal readonly Vector2 Approach;
            internal readonly Vector2 MarkerPosition;
            internal readonly RectTransform Marker;
            internal readonly Button Button;
            internal readonly Action Open;
            internal readonly float RadiusSquared;

            internal VillageStop(Vector2 approach, Vector2 markerPosition, RectTransform marker, Button button,
                Action open, float radius)
            {
                Approach = approach;
                MarkerPosition = markerPosition;
                Marker = marker;
                Button = button;
                Open = open;
                RadiusSquared = radius * radius;
            }
        }
    }
}
