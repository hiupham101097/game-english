using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed partial class FoundationUi : MonoBehaviour
    {
        private static readonly Color Ink = new Color32(20, 49, 57, 255);
        private static readonly Color Paper = new Color32(255, 246, 224, 255);
        private static readonly Color Amber = new Color32(255, 208, 102, 255);
        private static readonly Color Teal = new Color32(33, 92, 91, 255);

        private readonly HoldDirection[] directions = new HoldDirection[4];
        private RectTransform safeArea;
        private Rect lastSafeArea;
        private Vector2Int screenSize;
        private Font font;
        private Sprite panelSprite;
        private Texture2D panelTexture;
        private Texture2D backdropShade;
        private RectTransform placementPage;
        private static readonly Vector2 Center = new Vector2(.5f, .5f);

        public static FoundationUi CreateMenuCanvas()
        {
            var view = new GameObject("Screen Camera", typeof(Camera), typeof(AudioListener));
            Camera camera = view.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Ink;
            camera.cullingMask = 0;
            return Create();
        }

        public static FoundationUi Create()
        {
            var root = new GameObject("Interface", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster), typeof(FoundationUi));
            new GameObject("Event System", typeof(EventSystem), typeof(StandaloneInputModule));
            return root.GetComponent<FoundationUi>();
        }

        private void Awake()
        {
            GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 540);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            safeArea = Rect("Safe Area", transform);
            ApplySafeArea();
        }

        private void Update()
        {
            if (lastSafeArea != Screen.safeArea || screenSize.x != Screen.width || screenSize.y != Screen.height)
                ApplySafeArea();
        }

        private void ApplySafeArea()
        {
            lastSafeArea = Screen.safeArea;
            screenSize = new Vector2Int(Screen.width, Screen.height);
            if (screenSize.x <= 0 || screenSize.y <= 0)
                return;

            Vector2 scale = new Vector2(1f / screenSize.x, 1f / screenSize.y);
            safeArea.anchorMin = Vector2.Scale(lastSafeArea.min, scale);
            safeArea.anchorMax = Vector2.Scale(lastSafeArea.max, scale);
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
        }

        public void ShowWelcome(Action primary, Action retake)
        {
            ShowBackdrop();
            AddWelcomeShade();
            Vector2 left = new Vector2(0, .5f);
            Label(safeArea, "English", 82, Amber, left, new Vector2(247, 87), new Vector2(424, 104),
                TextAnchor.MiddleLeft, true, true);
            Label(safeArea, "Adventure World", 48, Paper, left, new Vector2(257, 20), new Vector2(444, 65),
                TextAnchor.MiddleLeft, true, true);
            MakeButton("Bắt đầu chơi", left, new Vector2(144, -106), new Vector2(220, 60), Amber, Ink, primary).Select();
            MakeButton("Đánh giá lại", left, new Vector2(144, -178), new Vector2(220, 54), Teal, Paper, retake);
        }

        internal void BeginPlacement()
        {
            foreach (Transform child in safeArea)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
            if (transform.Find("Village illustration") == null)
                ShowBackdrop();
            if (transform.Find("Placement shade") == null)
                Backplate(transform, "Placement shade", new Color32(16, 47, 55, 144));
        }

        internal void ShowPlacementChoices(string progress, string prompt, string[] options,
            int selected, Action<int> choose, Action back)
        {
            ShowPlacementPage(progress);
            bool expanded = options.Length > 4;
            Label(placementPage, prompt, 30, Ink, Center, new Vector2(0, expanded ? 117 : 76),
                new Vector2(720, 93), TextAnchor.MiddleLeft, true);

            Button first = null;
            for (int i = 0; i < options.Length; i++)
            {
                int option = i;
                bool isSelected = i == selected;
                float y = expanded ? 42 - (i / 2) * 57 : -52 - (i / 2) * 70;
                Button button = MakeButton(options[i], Center, new Vector2(i % 2 == 0 ? -183 : 183, y),
                    new Vector2(344, expanded ? 49 : 56), isSelected ? Amber : Teal, isSelected ? Ink : Paper,
                    () => choose(option), placementPage);
                if (i == 0 || isSelected)
                    first = button;
            }
            if (back != null)
                MakeButton("Quay lại", Center, new Vector2(-285, -192), new Vector2(150, 48), Ink, Paper, back, placementPage);
            first?.Select();
        }

        internal void ShowPlacementResult(PlacementProfile profile, Action enter, Action back, Action nextCheck, Action review = null)
        {
            ShowPlacementPage("Bài nên học");
            StudioPlan plan = StudioLearningContent.Load()?.PlanFor(profile);
            Label(placementPage, profile.StartingPoint, 38, Ink, Center, new Vector2(0, 98), new Vector2(720, 58),
                TextAnchor.MiddleLeft, true);
            string topic = profile.StartWithBasics ? "Bữa sáng cùng Mira" : plan?.title ?? LearningSituation.For(profile).Topic;
            Label(placementPage, topic, 27, Ink, Center, new Vector2(0, 32), new Vector2(720, 52), TextAnchor.MiddleLeft);
            string nextStep = profile.StartWithBasics ? "Gặp Mira ở quảng trường để học từ và câu ngắn." :
                plan != null || profile.Level != EnglishLevel.A1
                ? "Vào thư viện và chọn Bài của bạn."
                : "Gặp Mira để làm quen. Bài của bạn ở thư viện.";
            Label(placementPage, nextStep, 22, Teal, Center,
                new Vector2(0, -13), new Vector2(720, 42), TextAnchor.MiddleLeft);
            if (profile.Marks != null)
            {
                string[] skills = { "Nghe", "Nói", "Đọc", "Viết" };
                for (int i = 0; i < skills.Length; i++)
                {
                    string mark = profile.Marks[i] switch
                    {
                        PlacementMark.MeetsTask => "Đạt yêu cầu",
                        PlacementMark.NeedsPractice => "Cần luyện thêm",
                        _ => "Chưa đánh giá",
                    };
                    Label(placementPage, $"{skills[i]} · {mark}", 20, Ink, Center,
                        new Vector2(i % 2 == 0 ? -184 : 184, -92 - (i / 2) * 32), new Vector2(350, 28), TextAnchor.MiddleLeft);
                }
                Label(placementPage, $"Kết quả bài {profile.TestedBand}", 18, Teal, Center,
                    new Vector2(0, -55), new Vector2(720, 28), TextAnchor.MiddleLeft, true);
            }
            if (nextCheck != null)
                MakeButton("Thử cấp cao hơn", Center, new Vector2(0, -192), new Vector2(228, 54), Teal, Paper, nextCheck, placementPage);
            if (review != null)
                MakeButton("Xem nhận xét", Center, new Vector2(245, 177), new Vector2(224, 41), Teal, Paper, review, placementPage);
            MakeButton("Quay lại", Center, new Vector2(-285, -192), new Vector2(150, 48), Ink, Paper, back, placementPage);
            MakeButton("Tới menu chính", Center, new Vector2(248, -192), new Vector2(224, 54), Amber, Ink, enter, placementPage).Select();
        }

        private void ShowPlacementPage(string progress = null)
        {
            if (practiceAudio != null) practiceAudio.Stop();
            if (placementPage != null)
            {
                placementPage.gameObject.SetActive(false);
                Destroy(placementPage.gameObject);
            }

            placementPage = Rect("Placement", safeArea);
            Place(placementPage, Center, Vector2.zero, new Vector2(790, 462));
            Panel(placementPage, Paper, false);
            if (progress != null)
                Label(placementPage, progress, 21, Teal, Center, new Vector2(0, 176),
                    new Vector2(720, 40), TextAnchor.MiddleLeft, true);
        }

        internal void ShowMira(string overview, string lessonAction, Action start, Action vocabulary, Action back, Action breakfast = null)
        {
            BeginPlacement();
            Vector2 center = new Vector2(.5f, .5f);
            RectTransform sheet = Rect("Mira dialogue", safeArea);
            Place(sheet, center, Vector2.zero, new Vector2(740, 400));
            Panel(sheet, Paper, false);
            RectTransform portrait = Rect("Mira portrait", sheet);
            Place(portrait, center, new Vector2(-195, 27), new Vector2(290, 290));
            Panel(portrait, new Color32(217, 234, 219, 255), false);
            RectTransform portraitImage = Rect("Mira artwork", portrait);
            Place(portraitImage, center, Vector2.zero, new Vector2(270, 270));
            AddArtwork(portraitImage, "Mira2D").uvRect = new Rect(.10f, .48f, .80f, .52f);
            Label(sheet, "Học cùng Mira", 40, Ink, center, new Vector2(155, 88), new Vector2(356, 62),
                TextAnchor.MiddleLeft, true);
            Label(sheet, overview, 23, Ink, center,
                new Vector2(155, -13), new Vector2(356, 91), TextAnchor.MiddleLeft);
            MakeButton("Từ vựng", center, new Vector2(-195, -151), new Vector2(175, 52), Teal, Paper, vocabulary);
            MakeButton("Về làng", center, new Vector2(39, -113), new Vector2(128, 55), Teal, Paper, back);
            MakeButton(lessonAction, center, new Vector2(225, -113), new Vector2(206, 55), Amber, Ink, start).Select();
            if (breakfast != null)
                MakeButton("Bữa sáng cùng Mira", center, new Vector2(126, -177), new Vector2(301, 44), Teal, Paper, breakfast);
        }

        private void ShowBackdrop()
        {
            RectTransform art = Rect("Village illustration", transform);
            art.SetAsFirstSibling();
            RawImage view = AddArtwork(art, "VillageMap2D");
            if (view.texture == null)
                return;

            var fit = art.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectRatio = (float)view.texture.width / view.texture.height;
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        }

        private static RawImage AddArtwork(RectTransform rect, string name)
        {
            RawImage image = rect.gameObject.AddComponent<RawImage>();
            image.texture = Resources.Load<Texture2D>("Visuals/" + name);
            image.color = image.texture == null ? Color.clear : Color.white;
            image.raycastTarget = false;
            return image;
        }

        private void AddWelcomeShade()
        {
            RectTransform plate = Rect("Title contrast", transform);
            plate.SetSiblingIndex(1);
            plate.anchorMin = Vector2.zero;
            plate.anchorMax = new Vector2(.61f, 1f);
            plate.offsetMin = plate.offsetMax = Vector2.zero;
            const int width = 64;
            backdropShade = new Texture2D(width, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[width];
            for (int x = 0; x < width; x++)
            {
                float alpha = 1f - Mathf.SmoothStep(0f, 1f, (float)x / (width - 1));
                pixels[x] = new Color32(14, 43, 49, (byte)(168f * alpha));
            }
            backdropShade.SetPixels32(pixels);
            backdropShade.Apply(false, true);
            var image = plate.gameObject.AddComponent<RawImage>();
            image.texture = backdropShade;
            image.raycastTarget = false;
        }

        private void Backplate(Transform parent, string name, Color color)
        {
            RectTransform plate = Rect(name, parent);
            plate.SetSiblingIndex(1);
            plate.anchorMin = Vector2.zero;
            plate.anchorMax = Vector2.one;
            plate.offsetMin = plate.offsetMax = Vector2.zero;
            var image = plate.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
        }

        internal void ShowVillageControls(MiraLessonStatus status, EnglishLevel level, Action back, bool garden)
        {
            MakeButton("Về menu", new Vector2(0, 1), new Vector2(82, -42), new Vector2(132, 54), Ink, Paper, back);
            string objective = garden ? "Vườn học" : level != EnglishLevel.A1 ? "Đến thư viện để vào bài" : status switch
            {
                MiraLessonStatus.InProgress => "Gặp Mira để luyện tiếp",
                MiraLessonStatus.Finished => "Đã hoàn thành bài với Mira",
                _ => "Đi tới chỗ Mira",
            };
            RectTransform hint = Rect("Village objective", safeArea);
            Place(hint, new Vector2(garden ? 1 : .5f, 1), new Vector2(garden ? -105 : 0, -42),
                new Vector2(garden ? 170 : 340, 50));
            Panel(hint, Teal, false);
            Label(hint, objective, 24, Paper, Center, Vector2.zero, new Vector2(garden ? 150 : 312, 50));

            AddWorldPad();
        }

        private void AddWorldPad()
        {
            if (!Application.isMobilePlatform)
                return;
            AddDirection(0, "▲", Vector2.up, new Vector2(110, 139));
            AddDirection(1, "◀", Vector2.left, new Vector2(48, 77));
            AddDirection(2, "▼", Vector2.down, new Vector2(110, 77));
            AddDirection(3, "▶", Vector2.right, new Vector2(172, 77));
        }
        internal Button VillageAction(string title, Action action) =>
            MakeButton(title, new Vector2(1, 0), new Vector2(-132, 77), new Vector2(232, 60), Amber, Ink, action);

        internal RectTransform CreateVillageMarker(string name, float width)
        {
            RectTransform marker = Rect(name + " marker", safeArea);
            Place(marker, Center, Vector2.zero, new Vector2(width, 30));
            Panel(marker, Teal, false);
            Label(marker, name, 18, Paper, Center, Vector2.zero, new Vector2(width - 8, 28),
                TextAnchor.MiddleCenter, true);
            return marker;
        }

        internal void PositionVillageMarker(RectTransform marker, Vector2 screenPoint)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(safeArea, screenPoint, null, out Vector2 position))
                marker.anchoredPosition = position;
        }

        public Vector2 TouchMove
        {
            get
            {
                Vector2 input = Vector2.zero;
                foreach (HoldDirection direction in directions)
                    if (direction != null) input += direction.Movement;
                return input;
            }
        }

        private void AddDirection(int index, string title, Vector2 direction, Vector2 position)
        {
            Button button = MakeButton(title, Vector2.zero, position, new Vector2(58, 58), Ink, Paper, null);
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            directions[index] = button.gameObject.AddComponent<HoldDirection>();
            directions[index].SetDirection(direction);
        }

        private Button MakeButton(string title, Vector2 anchor, Vector2 position, Vector2 size,
            Color background, Color foreground, Action onClick, Transform parent = null)
        {
            RectTransform rect = Rect(title, parent != null ? parent : safeArea);
            Place(rect, anchor, position, size);
            Image image = Panel(rect, background, true);
            var shadow = rect.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color32(17, 43, 48, 160);
            shadow.effectDistance = new Vector2(0, -4);
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(.9f, .96f, 1f);
            colors.pressedColor = new Color(.76f, .83f, .86f);
            colors.selectedColor = new Color(1f, .93f, .76f);
            button.colors = colors;
            Label(rect, title, 23, foreground, new Vector2(.5f, .5f), Vector2.zero, size, TextAnchor.MiddleCenter, true);
            if (onClick != null)
                button.onClick.AddListener(() => onClick());
            return button;
        }

        private RectTransform Label(Transform parent, string content, int size, Color color,
            Vector2 anchor, Vector2 position, Vector2 dimensions, TextAnchor alignment = TextAnchor.MiddleCenter,
            bool bold = false, bool shadowed = false)
        {
            RectTransform rect = Rect(content, parent);
            Place(rect, anchor, position, dimensions);
            Text text = rect.gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.color = color;
            text.text = content;
            text.alignment = alignment;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.raycastTarget = false;
            if (shadowed)
            {
                var shadow = rect.gameObject.AddComponent<Shadow>();
                shadow.effectColor = new Color32(12, 37, 42, 230);
                shadow.effectDistance = new Vector2(1, -3);
            }
            return rect;
        }

        private Image Panel(RectTransform rect, Color color, bool clickable)
        {
            if (panelSprite == null)
            {
                const int size = 36;
                const int radius = 12;
                panelTexture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = x + .5f - Mathf.Clamp(x + .5f, radius, size - radius);
                    float dy = y + .5f - Mathf.Clamp(y + .5f, radius, size - radius);
                    byte alpha = (byte)(255f * Mathf.Clamp01(radius + .5f - Mathf.Sqrt(dx * dx + dy * dy)));
                    pixels[y * size + x] = new Color32(255, 255, 255, alpha);
                }
                panelTexture.SetPixels32(pixels);
                panelTexture.Apply(false, true);
                panelSprite = Sprite.Create(panelTexture, new Rect(0, 0, size, size), new Vector2(.5f, .5f),
                    100, 0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
            }
            var panel = rect.gameObject.AddComponent<Image>();
            panel.sprite = panelSprite;
            panel.type = Image.Type.Sliced;
            panel.color = color;
            panel.raycastTarget = clickable;
            return panel;
        }

        private void OnDestroy()
        {
            if (panelSprite != null) Destroy(panelSprite);
            if (panelTexture != null) Destroy(panelTexture);
            if (backdropShade != null) Destroy(backdropShade);
        }

        private static RectTransform Rect(string name, Transform parent)
        {
            var gameObject = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)gameObject.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
    }
}
