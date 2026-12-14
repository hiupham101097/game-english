using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed class FoundationUi : MonoBehaviour
    {
        private static readonly Color Ink = new Color32(21, 47, 46, 255);
        private static readonly Color Paper = new Color32(255, 246, 222, 255);
        private static readonly Color Amber = new Color32(251, 192, 98, 255);

        private readonly HoldDirection[] directions = new HoldDirection[4];
        private RectTransform safeArea;
        private Rect lastSafeArea;
        private Vector2Int screenSize;
        private Font font;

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

        public void ShowScreen(string title, string description, string action, Action onClick)
        {
            Label(safeArea, title, 47, Paper, new Vector2(.5f, .5f), new Vector2(0, 75), new Vector2(820, 80));
            Label(safeArea, description, 24, Paper, new Vector2(.5f, .5f), new Vector2(0, 12), new Vector2(750, 54));
            Button button = MakeButton(action, new Vector2(.5f, .5f), new Vector2(0, -77),
                new Vector2(230, 60), Amber, Ink, onClick);
            button.Select();
        }

        public Button ShowVillageControls(Action back, Action talk)
        {
            MakeButton("Về menu", new Vector2(0, 1), new Vector2(82, -42), new Vector2(132, 54), Ink, Paper, back);
            RectTransform hint = Rect("Village objective", safeArea);
            Place(hint, new Vector2(.5f, 1), new Vector2(0, -42), new Vector2(216, 50));
            Image hintBackground = hint.gameObject.AddComponent<Image>();
            hintBackground.color = Ink;
            hintBackground.raycastTarget = false;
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
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = background;
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(.91f, .91f, .91f);
            colors.pressedColor = new Color(.74f, .74f, .74f);
            colors.selectedColor = new Color(.87f, .87f, .87f);
            button.colors = colors;
            Label(rect, title, 23, foreground, new Vector2(.5f, .5f), Vector2.zero, size);
            if (onClick != null)
                button.onClick.AddListener(() => onClick());
            return button;
        }

        private RectTransform Label(Transform parent, string content, int size, Color color,
            Vector2 anchor, Vector2 position, Vector2 dimensions)
        {
            RectTransform rect = Rect(content, parent);
            Place(rect, anchor, position, dimensions);
            Text text = rect.gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.color = color;
            text.text = content;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            return rect;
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
