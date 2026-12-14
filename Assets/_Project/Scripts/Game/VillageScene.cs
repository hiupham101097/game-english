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
            camera.backgroundColor = new Color32(159, 217, 247, 255);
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
            Material grass = MakeMaterial(new Color32(121, 166, 76, 255));
            Material sand = MakeMaterial(new Color32(218, 177, 117, 255));
            Material paving = MakeMaterial(new Color32(244, 212, 161, 255));
            Material timber = MakeMaterial(new Color32(110, 70, 48, 255));
            Material stone = MakeMaterial(new Color32(211, 188, 153, 255));
            Material leaves = MakeMaterial(new Color32(56, 126, 78, 255));
            Material lightLeaves = MakeMaterial(new Color32(141, 186, 75, 255));
            Material plaster = MakeMaterial(new Color32(255, 224, 173, 255));
            Material teal = MakeMaterial(new Color32(39, 133, 137, 255));
            Material clay = MakeMaterial(new Color32(188, 90, 62, 255));
            Material gold = MakeMaterial(new Color32(251, 179, 73, 255));
            Material window = MakeMaterial(new Color32(71, 109, 141, 255));
            Material crystal = MakeMaterial(new Color32(78, 219, 211, 255));
            crystal.EnableKeyword("_EMISSION");
            crystal.SetColor("_EmissionColor", new Color(.05f, .5f, .46f));

            Shape("Meadow", PrimitiveType.Cube, new Vector3(0, -.2f, 0), new Vector3(32, .4f, 32), grass);
            Shape("Footpath", PrimitiveType.Cube, new Vector3(0, .006f, -2), new Vector3(3.4f, .01f, 20), sand, false);
            Shape("Square", PrimitiveType.Cylinder, new Vector3(0, .012f, 4), new Vector3(8, .01f, 8), sand, false);
            for (int row = 0; row < 13; row++)
            {
                for (int lane = -1; lane <= 1; lane++)
                {
                    var position = new Vector3(lane * 1.02f + (row % 2) * .14f, .024f, -8.5f + row * .95f);
                    GameObject paver = Shape("Path stone", PrimitiveType.Cube, position,
                        new Vector3(.95f, .035f, .86f), (row + lane + 1) % 4 == 0 ? stone : paving, false);
                    paver.transform.rotation = Quaternion.Euler(0, (row % 3 - 1) * 3, 0);
                }
            }
            for (int i = -1; i <= 1; i += 2)
            {
                Shape("Village Boundary", PrimitiveType.Cube, new Vector3(i * 15, .6f, 0), new Vector3(.45f, 1.2f, 30), timber);
                Shape("Village Boundary", PrimitiveType.Cube, new Vector3(0, .6f, i * 15), new Vector3(30, 1.2f, .45f), timber);

                Material roof = i < 0 ? teal : clay;
                float houseX = i * 5.6f;
                float houseZ = i < 0 ? 4.8f : 6.5f;
                Shape("Cottage", PrimitiveType.Cube, new Vector3(houseX, 1.05f, houseZ), new Vector3(3.7f, 2.1f, 3.4f), plaster);
                GameObject gable = Shape("Cottage gable", PrimitiveType.Cube, new Vector3(houseX, 1.95f, houseZ),
                    new Vector3(2.05f, 2.05f, 3.39f), plaster, false);
                gable.transform.rotation = Quaternion.Euler(0, 0, 45f);
                for (int side = -1; side <= 1; side += 2)
                {
                    var slope = Shape("Glazed roof", PrimitiveType.Cube, new Vector3(houseX + side * 1.02f, 2.77f, houseZ),
                        new Vector3(2.62f, .22f, 3.87f), roof, false);
                    slope.transform.rotation = Quaternion.Euler(0, 0, -34f * side);
                    var sill = new Vector3(houseX + side * 1.12f, 1.18f, houseZ - 1.72f);
                    Shape("Window frame", PrimitiveType.Cube, sill, new Vector3(.79f, .82f, .13f), timber, false);
                    Shape("Blue pane", PrimitiveType.Cube, sill + Vector3.back * .07f, new Vector3(.61f, .64f, .05f), window, false);
                    Shape("Window crossbar", PrimitiveType.Cube, sill + Vector3.back * .11f, new Vector3(.62f, .07f, .035f), timber, false);
                    Shape("Flower box", PrimitiveType.Cube, sill + new Vector3(0, -.43f, -.13f), new Vector3(.93f, .21f, .31f), clay, false);
                    Shape("Window flowers", PrimitiveType.Sphere, sill + new Vector3(0, -.29f, -.17f), new Vector3(.68f, .23f, .24f), gold, false);
                }
                Shape("Painted door", PrimitiveType.Cube, new Vector3(houseX, .76f, houseZ - 1.75f),
                    new Vector3(.83f, 1.52f, .13f), i < 0 ? clay : teal, false);
                Shape("Cottage chimney", PrimitiveType.Cube, new Vector3(houseX + .88f, 3.02f, houseZ + .92f),
                    new Vector3(.52f, 1.18f, .53f), stone, false);

                for (int row = 0; row < 4; row++)
                {
                    float x = i * (5f + row * 1.45f);
                    float z = -8f + row * 5.3f;
                    Shape("Tree Trunk", PrimitiveType.Cylinder, new Vector3(x, .8f, z), new Vector3(.35f, .8f, .35f), timber);
                    Shape("Tree crown", PrimitiveType.Sphere, new Vector3(x, 2.2f, z), new Vector3(2.4f, 2.45f, 2f), leaves, false);
                    Shape("Sunlit leaves", PrimitiveType.Sphere, new Vector3(x - .51f, 2.65f, z - .19f),
                        new Vector3(1.67f, 1.53f, 1.58f), lightLeaves, false);
                    Shape("Wayside flowers", PrimitiveType.Sphere, new Vector3(i * (2.25f + row % 2 * .55f), .16f, z),
                        new Vector3(.61f, .33f, .53f), row % 2 == 0 ? gold : clay, false);
                }
            }

            Shape("Plaza rim", PrimitiveType.Cylinder, new Vector3(0, .025f, 7.3f), new Vector3(3.1f, .035f, 3.1f), paving, false);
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
            BuildCharacter(mira.transform, new Color32(113, 69, 153, 255), true);

            var sun = new GameObject("Sun", typeof(Light));
            sun.transform.rotation = Quaternion.Euler(46, -32, 0);
            Light light = sun.GetComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, .95f, .82f);
            light.intensity = 1.38f;
            light.shadows = LightShadows.Soft;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.57f, .68f, .77f);
        }

        private void BuildCharacter(Transform parent, Color coat, bool guide = false)
        {
            Material fabric = MakeMaterial(coat);
            Material face = MakeMaterial(new Color32(237, 179, 125, 255));
            Material leather = MakeMaterial(new Color32(85, 58, 49, 255));
            Material hair = MakeMaterial(new Color32(65, 38, 31, 255));
            Material trim = MakeMaterial(new Color32(245, 183, 73, 255));
            Part("Coat", PrimitiveType.Capsule, new Vector3(0, .72f, 0), new Vector3(.58f, .49f, .48f), fabric);
            Part("Head", PrimitiveType.Sphere, new Vector3(0, 1.37f, 0), new Vector3(.51f, .49f, .49f), face);
            Part("Hair", PrimitiveType.Sphere, new Vector3(0, 1.47f, -.055f), new Vector3(.55f, .41f, .50f), hair);
            Part("Coat clasp", PrimitiveType.Sphere, new Vector3(0, 1.02f, .23f), new Vector3(.16f, .15f, .075f), trim);
            if (guide)
            {
                Part("Ponytail", PrimitiveType.Capsule, new Vector3(.19f, 1.22f, -.21f), new Vector3(.26f, .29f, .27f), hair);
                Part("Field book", PrimitiveType.Cube, new Vector3(.15f, .80f, .24f), new Vector3(.31f, .33f, .12f), trim);
            }
            else
            {
                Part("Satchel", PrimitiveType.Cube, new Vector3(0, .82f, -.24f), new Vector3(.35f, .38f, .18f), leather);
            }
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
