using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed class FoundationUi : MonoBehaviour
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

        public static FoundationUi CreateMenuCanvas()
        {
            var view = new GameObject("Screen Camera", typeof(Camera));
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

        public void ShowWelcome(Action enter)
        {
            ShowBackdrop();
            AddWelcomeShade();
            Vector2 left = new Vector2(0, .5f);
            Label(safeArea, "English", 82, Amber, left, new Vector2(247, 87), new Vector2(424, 104),
                TextAnchor.MiddleLeft, true, true);
            Label(safeArea, "Adventure World", 48, Paper, left, new Vector2(257, 20), new Vector2(444, 65),
                TextAnchor.MiddleLeft, true, true);
            Label(safeArea, "Gặp Mira tại quảng trường làng.", 23, Paper, left, new Vector2(238, -36), new Vector2(406, 42),
                TextAnchor.MiddleLeft, false, true);
            MakeButton("Vào làng", left, new Vector2(131, -106), new Vector2(194, 60), Amber, Ink, enter).Select();
        }

        public void ShowMira(Action back)
        {
            ShowBackdrop();
            Backplate(transform, "Evening shade", new Color32(16, 47, 55, 160));
            Vector2 center = new Vector2(.5f, .5f);
            RectTransform sheet = Rect("Mira dialogue", safeArea);
            Place(sheet, center, Vector2.zero, new Vector2(740, 334));
            Panel(sheet, Paper, false);
            RectTransform portrait = Rect("Mira portrait", sheet);
            Place(portrait, center, new Vector2(-195, 0), new Vector2(290, 290));
            AddArtwork(portrait, "MiraPortrait");
            Label(sheet, "Học cùng Mira", 40, Ink, center, new Vector2(155, 88), new Vector2(356, 62),
                TextAnchor.MiddleLeft, true);
            Label(sheet, "“Hello! I’m Mira.”", 28, Teal, center, new Vector2(155, 24), new Vector2(356, 50),
                TextAnchor.MiddleLeft, true);
            Label(sheet, "Mira chào bạn ở Starter Village.\nBài học đang được chuẩn bị.", 21, Ink, center,
                new Vector2(155, -40), new Vector2(356, 66), TextAnchor.MiddleLeft);
            MakeButton("Về làng", center, new Vector2(54, -113), new Vector2(156, 55), Teal, Paper, back).Select();
        }

        private void ShowBackdrop()
        {
            RectTransform art = Rect("Village illustration", transform);
            art.SetAsFirstSibling();
            RawImage view = AddArtwork(art, "VillageWelcome");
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

        public Button ShowVillageControls(Action back, Action talk)
        {
            MakeButton("Về menu", new Vector2(0, 1), new Vector2(82, -42), new Vector2(132, 54), Ink, Paper, back);
            RectTransform hint = Rect("Village objective", safeArea);
            Place(hint, new Vector2(.5f, 1), new Vector2(0, -42), new Vector2(216, 50));
            Panel(hint, Teal, false);
            Label(hint, "Đi tới chỗ Mira", 24, Paper, new Vector2(.5f, .5f), Vector2.zero, hint.sizeDelta);

            AddDirection(0, "▲", Vector2.up, new Vector2(110, 139));
            AddDirection(1, "◀", Vector2.left, new Vector2(48, 77));
            AddDirection(2, "▼", Vector2.down, new Vector2(110, 77));
            AddDirection(3, "▶", Vector2.right, new Vector2(172, 77));

            return MakeButton("Gặp Mira", new Vector2(1, 0), new Vector2(-111, 77), new Vector2(188, 60),
                Amber, Ink, talk);
        }

        public Vector2 TouchMove
        {
            get
            {
                Vector2 input = Vector2.zero;
                foreach (HoldDirection direction in directions)
                    input += direction.Movement;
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
            Color background, Color foreground, Action onClick)
        {
            RectTransform rect = Rect(title, safeArea);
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
