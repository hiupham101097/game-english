using System;
using System.Collections.Generic;
using EnglishAdventure.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed class VillageScene : MonoBehaviour
    {
        private const float TalkRadius = 2.6f;
        private static readonly Vector3 MiraPosition = new Vector3(0f, 0f, 4f);
        private readonly List<Material> materials = new List<Material>();
        private FoundationUi ui;
        private PlayerMotor player;
        private Button talkButton;
        private Action talk;
        private Shader surfaceShader;
#if UNITY_EDITOR
        private bool movementObserved;
#endif

        public void Initialize(Shader shader, Action back, Action meetMira)
        {
            talk = meetMira;
            surfaceShader = shader;
            BuildVillage();

            var explorer = new GameObject("Explorer");
            explorer.transform.position = new Vector3(0f, 0.1f, -5f);
            var controller = explorer.AddComponent<CharacterController>();
            controller.center = new Vector3(0f, .9f, 0f);
            controller.height = 1.8f;
            controller.radius = .34f;
            player = explorer.AddComponent<PlayerMotor>();
            BuildCharacter(explorer.transform, new Color32(38, 102, 160, 255));

            var cameraObject = new GameObject("Village Camera", typeof(Camera));
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(187, 227, 233, 255);
            cameraObject.AddComponent<FollowCamera>().Follow(explorer.transform);

            ui = FoundationUi.Create();
            talkButton = ui.ShowVillageControls(back, TryTalk);
            talkButton.gameObject.SetActive(false);
        }

        private void Update()
        {
            var keyboard = new Vector2(
                Axis(KeyCode.D, KeyCode.RightArrow, KeyCode.A, KeyCode.LeftArrow),
                Axis(KeyCode.W, KeyCode.UpArrow, KeyCode.S, KeyCode.DownArrow));
            Vector2 movement = keyboard + ui.TouchMove;
#if UNITY_EDITOR
            if (!movementObserved && movement.sqrMagnitude > 0.01f)
            {
                movementObserved = true;
                PlaytestTrace.Mark(PlaytestEvent.MovementInputStarted);
            }
#endif
            player.Move(movement, Time.deltaTime);

            bool canTalk = IsNearMira();
            if (talkButton.gameObject.activeSelf != canTalk)
            {
                talkButton.gameObject.SetActive(canTalk);
                if (canTalk)
                    PlaytestTrace.Mark(PlaytestEvent.MiraInRange);
            }

            if (Input.GetKeyDown(KeyCode.E))
                TryTalk();
        }

        private void OnDestroy()
        {
            foreach (Material material in materials)
                Destroy(material);
        }

        private void TryTalk()
        {
            if (IsNearMira())
            {
                PlaytestTrace.Mark(PlaytestEvent.MiraInteracted);
                talk();
            }
        }

        private bool IsNearMira()
        {
            Vector3 offset = player.transform.position - MiraPosition;
            return new Vector2(offset.x, offset.z).sqrMagnitude <= TalkRadius * TalkRadius;
        }

        private static float Axis(KeyCode positive, KeyCode alternatePositive, KeyCode negative, KeyCode alternateNegative)
        {
            float forward = Input.GetKey(positive) || Input.GetKey(alternatePositive) ? 1f : 0f;
            float backward = Input.GetKey(negative) || Input.GetKey(alternateNegative) ? 1f : 0f;
            return forward - backward;
        }

        private void BuildVillage()
        {
            Material grass = MakeMaterial(new Color32(92, 147, 100, 255));
            Material sand = MakeMaterial(new Color32(215, 183, 125, 255));
            Material timber = MakeMaterial(new Color32(107, 72, 53, 255));
            Material stone = MakeMaterial(new Color32(176, 174, 149, 255));
            Material leaves = MakeMaterial(new Color32(39, 101, 75, 255));
            Material plaster = MakeMaterial(new Color32(249, 221, 166, 255));
            Material roof = MakeMaterial(new Color32(152, 66, 48, 255));
            Material crystal = MakeMaterial(new Color32(79, 206, 201, 255));

            Shape("Meadow", PrimitiveType.Cube, new Vector3(0, -.2f, 0), new Vector3(32, .4f, 32), grass);
            Shape("Footpath", PrimitiveType.Cube, new Vector3(0, .006f, -2), new Vector3(3.4f, .01f, 20), sand, false);
            Shape("Square", PrimitiveType.Cylinder, new Vector3(0, .012f, 4), new Vector3(8, .01f, 8), sand, false);
            for (int i = -1; i <= 1; i += 2)
            {
                Shape("Village Boundary", PrimitiveType.Cube, new Vector3(i * 15, .6f, 0), new Vector3(.45f, 1.2f, 30), timber);
                Shape("Village Boundary", PrimitiveType.Cube, new Vector3(0, .6f, i * 15), new Vector3(30, 1.2f, .45f), timber);

                Shape("House", PrimitiveType.Cube, new Vector3(i * 6, 1, 6), new Vector3(3.7f, 2, 3.4f), plaster);
                GameObject gable = Shape("Roof", PrimitiveType.Cube, new Vector3(i * 6, 2.05f, 6),
                    new Vector3(2.85f, 2.85f, 3.75f), roof, false);
                gable.transform.rotation = Quaternion.Euler(0, 0, 45);
                Shape("Door", PrimitiveType.Cube, new Vector3(i * 6, .65f, 4.285f), new Vector3(.75f, 1.3f, .1f), timber, false);

                for (int row = 0; row < 4; row++)
                {
                    float x = i * (7.8f + row % 2 * 2f);
                    float z = -9f + row * 5f;
                    Shape("Tree Trunk", PrimitiveType.Cylinder, new Vector3(x, .8f, z), new Vector3(.35f, .8f, .35f), timber);
                    Shape("Tree Crown", PrimitiveType.Sphere, new Vector3(x, 2.2f, z), new Vector3(1.9f, 2.3f, 1.9f), leaves, false);
                }
            }

            Shape("Crystal Plinth", PrimitiveType.Cylinder, new Vector3(0, .25f, 7.3f), new Vector3(1.5f, .25f, 1.5f), stone);
            var gem = new GameObject("Knowledge Crystal");
            gem.transform.SetPositionAndRotation(new Vector3(0, .5f, 7.3f), Quaternion.Euler(0, 15, 0));
            gem.AddComponent<KnowledgeCrystal>().Initialize(crystal);

            var mira = new GameObject("Mira");
            mira.transform.position = MiraPosition;
            mira.transform.rotation = Quaternion.Euler(0, 180, 0);
            var collider = mira.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0, .85f, 0);
            collider.height = 1.7f;
            collider.radius = .36f;
            BuildCharacter(mira.transform, new Color32(180, 91, 52, 255));

            var sun = new GameObject("Sun", typeof(Light));
            sun.transform.rotation = Quaternion.Euler(46, -32, 0);
            Light light = sun.GetComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.25f;
            light.shadows = LightShadows.Soft;
            RenderSettings.ambientLight = new Color(.59f, .65f, .7f);
        }

        private void BuildCharacter(Transform parent, Color coat)
        {
            Material fabric = MakeMaterial(coat);
            Material face = MakeMaterial(new Color32(237, 179, 125, 255));
            Material leather = MakeMaterial(new Color32(85, 58, 49, 255));
            Part("Coat", PrimitiveType.Capsule, new Vector3(0, .72f, 0), new Vector3(.58f, .49f, .48f), fabric);
            Part("Head", PrimitiveType.Sphere, new Vector3(0, 1.37f, 0), new Vector3(.51f, .49f, .49f), face);
            Part("Satchel", PrimitiveType.Cube, new Vector3(0, .82f, -.24f), new Vector3(.35f, .38f, .18f), leather);
            Part("Left Boot", PrimitiveType.Cube, new Vector3(-.15f, .14f, .06f), new Vector3(.19f, .27f, .26f), leather);
            Part("Right Boot", PrimitiveType.Cube, new Vector3(.15f, .14f, .06f), new Vector3(.19f, .27f, .26f), leather);

            void Part(string name, PrimitiveType kind, Vector3 localPosition, Vector3 scale, Material material)
            {
                GameObject piece = Shape(name, kind, Vector3.zero, scale, material, false);
                piece.transform.SetParent(parent, false);
                piece.transform.localPosition = localPosition;
            }
        }

        private Material MakeMaterial(Color color)
        {
            var material = new Material(surfaceShader) { color = color };
            materials.Add(material);
            return material;
        }

        private static GameObject Shape(string name, PrimitiveType kind, Vector3 position, Vector3 scale,
            Material material, bool solid = true)
        {
            GameObject shape = GameObject.CreatePrimitive(kind);
            shape.name = name;
            shape.transform.position = position;
            shape.transform.localScale = scale;
            shape.GetComponent<Renderer>().sharedMaterial = material;
            if (!solid)
            {
                Collider collider = shape.GetComponent<Collider>();
                collider.enabled = false;
                Destroy(collider);
            }
            return shape;
        }
    }
}
