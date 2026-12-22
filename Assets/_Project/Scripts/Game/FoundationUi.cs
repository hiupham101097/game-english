using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed partial class FoundationUi : MonoBehaviour
    {
        private static readonly Color Ink = new Color32(20, 48, 49, 255);
        private static readonly Color Paper = new Color32(252, 249, 240, 255);
        private static readonly Color Amber = new Color32(245, 201, 115, 255);
        private static readonly Color Teal = new Color32(22, 85, 78, 255);

        private readonly HoldDirection[] directions = new HoldDirection[4];
        private RectTransform safeArea;
        private Rect lastSafeArea;
        private Vector2Int screenSize;
        private Font font;
        private Font titleFont;
        private static readonly Color Jade = new Color32(12, 63, 59, 255);
        private static readonly Color Mist = new Color32(229, 240, 233, 255);
        private static readonly Color Brass = new Color32(207, 168, 95, 255);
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
            if (titleFont == null && (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor))
                titleFont = Font.CreateDynamicFontFromOSFont("Georgia", 78);
            var title = Label(safeArea, "English", 78, Paper, left, new Vector2(265, 89), new Vector2(410, 112),
                TextAnchor.MiddleLeft, true);
            var subtitle = Label(safeArea, "Adventure World", 38, Amber, left, new Vector2(272, 19), new Vector2(420, 65),
                TextAnchor.MiddleLeft);
            if (titleFont != null)
            {
                title.GetComponent<Text>().font = titleFont;
                subtitle.GetComponent<Text>().font = titleFont;
            }
            Ornament(safeArea, left, 72, 165);
            Rule(safeArea, left, 175, 165, 164, 1, Brass);
            MakeButton("Bắt đầu chơi", left, new Vector2(180, -88), new Vector2(240, 56), Amber, Ink, primary).Select();
            MakeButton("Đánh giá lại", left, new Vector2(180, -155), new Vector2(240, 48), Teal, Paper, retake);
        }

        internal void AddProfileButton(Action choose, bool agePage)
        {
            MakeButton($"Đổi hồ sơ · {LearnerPrefs.Active + 1}", agePage ? Center : new Vector2(1, 1),
                agePage ? new Vector2(240, -192) : new Vector2(-142, -54),
                new Vector2(232, 48), Ink, Paper, choose, agePage ? placementPage : safeArea);
        }

        internal void ShowProfiles(Action<int> choose, Action back)
        {
            var account = CloudPlayer.Current;
            ShowPlacementPage(account == null ? "Hồ sơ trên máy này" : "Tài khoản · " + account.User);
            if (CloudPlayer.Enabled)
            {
                var exit = MakeButton(account == null ? "Đăng nhập" : "Đăng xuất", Center, new Vector2(230, -184),
                    new Vector2(190, 48), Ink, Paper, null, placementPage);
                exit.onClick.AddListener(async () =>
                {
                    placementPage.gameObject.AddComponent<CanvasGroup>().interactable = false;
                    exit.GetComponentInChildren<Text>().text = "Đang thoát…";
                    CloudPlayer.Guest = false;
                    if (account != null) await account.Close();
                    UnityEngine.SceneManagement.SceneManager.LoadScene("Bootstrap");
                });
                if (account != null) Label(placementPage, account.Status, 15, Ink, Center, new Vector2(0,-140), new Vector2(680,34), TextAnchor.MiddleCenter);
            }
            Label(placementPage, "Ai đang chơi?", 30, Ink, Center, new Vector2(0, 124),
                new Vector2(660, 54), TextAnchor.MiddleLeft, true);
            int active = LearnerPrefs.Active;
            for (int i = 0; i < LearnerPrefs.Count; i++)
            {
                int slot = i;
                var profile = PlacementSave.LoadFor(slot);
                string level = profile == null ? "Chưa đánh giá" : profile.StartWithBasics ? "Pre-A1" : profile.Level.ToString();
                bool current = active == slot;
                string title = $"Người chơi {slot + 1}  ·  {level}" + (current ? "  ·  Đang dùng" : "");
                var button = MakeButton(title, Center, new Vector2(0, 58 - 74 * i), new Vector2(660, 58),
                    current ? Amber : Teal, Ink, () => choose(slot), placementPage);
                button.name = $"Hồ sơ {slot + 1}";
                if (current) button.Select();
            }
            MakeButton("Quay lại", Center, new Vector2(-252, -184), new Vector2(156, 48), Ink, Paper, back, placementPage);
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
                Backplate(transform, "Placement shade", new Color32(7, 31, 33, 190));
        }

        internal void ShowPlacementChoices(string progress, string prompt, string[] options,
            int selected, Action<int> choose, Action back)
        {
            ShowPlacementPage(progress);
            bool expanded = options.Length > 4;
            Label(placementPage, prompt, 30, Ink, Center, new Vector2(0, expanded ? 111 : 90),
                new Vector2(720, 93), TextAnchor.MiddleLeft, true);

            Button first = null;
            for (int i = 0; i < options.Length; i++)
            {
                int option = i;
                bool isSelected = i == selected;
                float y = expanded ? 42 - (i / 2) * 61 : -10 - (i / 2) * 80;
                Button button = MakeButton(options[i], Center, new Vector2(i % 2 == 0 ? -183 : 183, y),
                    new Vector2(344, expanded ? 49 : 62), isSelected ? Amber : Teal, isSelected ? Ink : Paper,
                    () => choose(option), placementPage);
                if (i == 0 || isSelected)
                    first = button;
            }
            if (back != null)
                MakeButton("Quay lại", Center, new Vector2(-285, -192), new Vector2(150, 48), Ink, Paper, back, placementPage);
            first?.Select();
        }

        internal void ShowPlacementResult(PlacementProfile profile, Action enter, Action back, Action nextCheck, Action review = null, Action startA1 = null)
        {
            bool pending = startA1 != null;
            bool partial = Array.Exists(profile.Marks, mark => mark == PlacementMark.NotAssessed);
            ShowPlacementPage(pending ? "Đánh giá đầu vào" : "Bài nên học");
            StudioPlan plan = pending ? null : StudioLearningContent.Load()?.PlanFor(profile);
            string heading = pending ? $"Chưa xác nhận cấp {profile.TestedBand}" :
                partial && profile.Level == profile.TestedBand ? (profile.StartWithBasics ? "Tạm bắt đầu ở Pre-A1" : "Tạm bắt đầu ở A1") :
                profile.StartingPoint;
            Label(placementPage, heading, 34, Ink, Center, new Vector2(0, 98), new Vector2(720, 58),
                TextAnchor.MiddleLeft, true);
            string topic = pending ? (partial ? "Còn kỹ năng chưa đánh giá." : "Có kỹ năng cần luyện thêm.") :
                profile.StartWithBasics ? "Bữa sáng cùng Mira" : plan?.title ?? LearningSituation.For(profile).Topic;
            Label(placementPage, topic, 27, Ink, Center, new Vector2(0, 32), new Vector2(720, 52), TextAnchor.MiddleLeft);
            string nextStep = pending ? "Quay lại để bổ sung bài hoặc thử đề dễ hơn." :
                partial && profile.Level != profile.TestedBand ? $"Giữ cấp {profile.Level} đã đạt trong lượt này." :
                partial ? "Bạn có thể bổ sung kỹ năng còn thiếu khi đánh giá lại." :
                profile.StartWithBasics ? "Gặp Mira ở quảng trường để học từ và câu ngắn." :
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
            if (pending)
            {
                if (profile.TestedBand > EnglishLevel.A2)
                    PracticeButton("Thử đề A1", -15, -192, 199, startA1);
                PracticeButton("Thử đề " + (profile.TestedBand - 1), 240, -192, 236, nextCheck, true).Select();
            }
            else if (nextCheck != null)
                MakeButton("Thử cấp cao hơn", Center, new Vector2(0, -192), new Vector2(228, 54), Teal, Paper, nextCheck, placementPage);
            if (review != null)
                MakeButton("Xem nhận xét", Center, new Vector2(245, 206), new Vector2(224, 41), Teal, Paper, review, placementPage);
            MakeButton("Quay lại", Center, new Vector2(-285, -192), new Vector2(150, 48), Ink, Paper, back, placementPage);
            if (!pending) MakeButton("Tới menu chính", Center, new Vector2(248, -192), new Vector2(224, 54), Amber, Ink, enter, placementPage).Select();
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
            Place(placementPage, Center, Vector2.zero, new Vector2(822, 488));
            var surface = Panel(placementPage, Paper, false);
            var depth = surface.gameObject.AddComponent<Shadow>();
            depth.effectDistance = new Vector2(0, -5);
            depth.effectColor = new Color32(6, 27, 26, 80);
            if (progress == null) return;

            var header = Rect("Page header", placementPage);
            Place(header, Center, new Vector2(0, 212), new Vector2(822, 64));
            Panel(header, Jade, false);
            Rule(placementPage, Center, 0, 184, 822, 18, Jade);
            Rule(placementPage, Center, 0, 175, 822, 2, Brass);
            Ornament(placementPage, Center, -350, 208);
            Label(placementPage, progress, 22, Paper, Center, new Vector2(16, 208),
                new Vector2(688, 60), TextAnchor.MiddleLeft, true);
        }

        private static RectTransform Rule(Transform parent, Vector2 anchor, float x, float y,
            float width, float height, Color color)
        {
            var rect = Rect("Detail", parent);
            Place(rect, anchor, new Vector2(x, y), new Vector2(width, height));
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return rect;
        }

        private static void Ornament(Transform parent, Vector2 anchor, float x, float y)
        {
            var diamond = Rule(parent, anchor, x, y, 15, 15, Brass);
            diamond.localRotation = Quaternion.Euler(0, 0, 45);
            Rule(diamond, Center, 0, 0, 11, 11, Jade);
            Rule(diamond, Center, 0, 0, 6, 6, Amber);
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
            plate.anchorMax = new Vector2(.79f, 1f);
            plate.offsetMin = plate.offsetMax = Vector2.zero;
            const int width = 64;
            backdropShade = new Texture2D(width, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[width];
            for (int x = 0; x < width; x++)
            {
                float alpha = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.28f, 1f, (float)x / (width - 1)));
                pixels[x] = new Color32(6, 37, 36, (byte)(252f * Mathf.Sqrt(alpha)));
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
            bool lesson = parent != null && parent == placementPage;
            bool secondary = lesson && background == Teal && position.y < 175;
            if (secondary)
            {
                background = Mist;
                foreground = Jade;
            }
            Image image = Panel(rect, background, true);
            var shadow = rect.gameObject.AddComponent<Shadow>();
            shadow.effectColor = secondary ? new Color32(28, 86, 75, 64) : new Color32(16, 39, 37, 97);
            shadow.effectDistance = new Vector2(0, secondary ? -1 : -2);
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            if (lesson || titleFont != null)
                rect.gameObject.AddComponent<FocusEdge>().Bind(shadow, secondary ? Teal : Brass);
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(.86f, .96f, .94f);
            colors.pressedColor = new Color(.76f, .83f, .86f);
            colors.selectedColor = secondary ? new Color(.77f, .93f, .9f) : new Color(1f, .96f, .86f);
            colors.fadeDuration = .09f;
            button.colors = colors;
            Label(rect, title, lesson ? (size.y <= 43 ? 18 : 20) : 21, foreground, Center, Vector2.zero,
                size, TextAnchor.MiddleCenter, true);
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
            if (studioClip != null) Destroy(studioClip);
            if (duelShadow != null) Destroy(duelShadow);
            if (titleFont != null) Destroy(titleFont);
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
