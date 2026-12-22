using System.Collections.Generic;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal sealed class WorldArt
    {
        internal const float MapHeight = 10f;
        private const float ExplorerHeight = 1.58f;
        private readonly Transform parent;
        private readonly List<Sprite> sprites = new List<Sprite>();
        private Texture2D shadowTexture;
        private Sprite shadow;

        internal WorldArt(Transform parent) => this.parent = parent;

        internal static Texture2D Load(string name) => Resources.Load<Texture2D>("Visuals/" + name);

        internal GameObject Place(string name, Vector2 position)
        {
            var item = new GameObject(name);
            item.transform.SetParent(parent);
            item.transform.position = position;
            return item;
        }

        internal SpriteRenderer AddMap(Texture2D texture) =>
            AddSprite(Place("Village Map", Vector2.zero), MakeSprite(texture, Full(texture), new Vector2(.5f, .5f), MapHeight), -1000);

        internal Camera AddCamera()
        {
            Camera view = Place("Village Camera", Vector2.zero).AddComponent<Camera>();
            view.transform.position = Vector3.back * 10f;
            view.orthographic = true;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color32(19, 48, 51, 255);
            view.gameObject.AddComponent<AudioListener>();
            return view;
        }

        internal PlayerMotor AddExplorer(Texture2D idle, Vector2 position, System.Func<Vector2, bool> canStand)
        {
            int halfWidth = idle.width / 2;
            var rect = new Rect(0, 0, halfWidth, idle.height);
            Sprite front = MakeSprite(idle, rect, new Vector2(.5f, .015f), ExplorerHeight);
            rect.x = halfWidth;
            Sprite rear = MakeSprite(idle, rect, new Vector2(.5f, .015f), ExplorerHeight);
            SpriteRenderer figure = AddCharacter("Explorer", position, front);
            PlayerMotor motor = figure.transform.parent.gameObject.AddComponent<PlayerMotor>();
            motor.Initialize(figure, rear, LoadWalkFrames(), canStand);
            return motor;
        }

        private Sprite[][] LoadWalkFrames()
        {
            Texture2D sheet = Load("ExplorerWalk");
            if (sheet == null)
                return null;
            var frames = new Sprite[2][];
            int width = sheet.width / 4;
            int height = sheet.height / 2;
            for (int row = 0; row < frames.Length; row++)
            {
                frames[row] = new Sprite[4];
                for (int i = 0; i < frames[row].Length; i++)
                    frames[row][i] = MakeSprite(sheet, new Rect(i * width, (1 - row) * height, width, height),
                        new Vector2(.5f, .029f), ExplorerHeight * 1.045f);
            }
            return frames;
        }

        internal SpriteRenderer AddCharacter(string name, Vector2 position, Sprite art)
        {
            if (shadow == null)
            {
                shadowTexture = MakeShadowTexture();
                shadow = MakeSprite(shadowTexture, Full(shadowTexture), new Vector2(.5f, .5f), .20f);
            }

            Transform feet = Place(name, position).transform;
            var groundShadow = new GameObject("Contact shadow");
            groundShadow.transform.SetParent(feet, false);
            AddSprite(groundShadow, shadow, -900);
            var figure = new GameObject("Sprite");
            figure.transform.SetParent(feet, false);
            return AddSprite(figure, art, Mathf.RoundToInt(-100 * position.y));
        }

        internal static Rect Full(Texture2D texture) => new Rect(0, 0, texture.width, texture.height);

        internal Sprite MakeSprite(Texture2D texture, Rect rect, Vector2 pivot, float height)
        {
            Sprite sprite = Sprite.Create(texture, rect, pivot, rect.height / height, 0, SpriteMeshType.FullRect);
            sprites.Add(sprite);
            return sprite;
        }

        private static SpriteRenderer AddSprite(GameObject target, Sprite sprite, int order)
        {
            var renderer = target.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            return renderer;
        }

        internal static Texture2D MakeShadowTexture()
        {
            const int width = 48;
            const int height = 12;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var offset = new Vector2((x + .5f) * 2f / width - 1f, (y + .5f) * 2f / height - 1f);
                byte alpha = (byte)(105 * Mathf.Clamp01(1f - offset.sqrMagnitude));
                pixels[y * width + x] = new Color32(31, 39, 29, alpha);
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        internal void Dispose()
        {
            foreach (Sprite sprite in sprites)
                Object.Destroy(sprite);
            if (shadowTexture != null)
                Object.Destroy(shadowTexture);
        }
    }
}
