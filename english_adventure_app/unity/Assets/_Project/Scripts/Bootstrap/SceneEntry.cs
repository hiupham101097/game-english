using EnglishAdventure.Diagnostics;
using EnglishAdventure.Presentation;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EnglishAdventure.Bootstrap
{
    public sealed class SceneEntry : MonoBehaviour
    {
        private const string Menu = "MainMenu";
        private const string Village = "StarterVillage";
        private const string Learning = "Learning";
        [SerializeField] private Shader villageShader = null;

        private void Start()
        {
            switch (gameObject.scene.name)
            {
                case "Bootstrap":
                    PlaytestTrace.Mark(PlaytestEvent.BootstrapOpened);
                    Open(Menu);
                    break;
                case Menu:
                    CreateMenu();
                    PlaytestTrace.Mark(PlaytestEvent.MenuOpened);
                    break;
                case Village:
                    gameObject.AddComponent<VillageScene>().Initialize(villageShader, () => Open(Menu), () => Open(Learning));
                    PlaytestTrace.Mark(PlaytestEvent.VillageOpened);
                    break;
                case Learning:
                    CreateLearning();
                    PlaytestTrace.Mark(PlaytestEvent.LearningOpened);
                    break;
            }
        }

        private void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Escape))
                return;

            switch (gameObject.scene.name)
            {
                case Village:
                    Open(Menu);
                    break;
                case Learning:
                    Open(Village);
                    break;
            }
        }

        private void CreateMenu()
        {
            FoundationUi ui = FoundationUi.CreateMenuCanvas();
            ui.ShowScreen("English Adventure World", "Gặp Mira tại quảng trường làng.", "Vào làng", () => Open(Village));
        }

        private void CreateLearning()
        {
            FoundationUi ui = FoundationUi.CreateMenuCanvas();
            ui.ShowScreen("Học cùng Mira", "Bài học sẽ được bổ sung ở giai đoạn tiếp theo.",
                "Về làng", () => Open(Village));
        }

        private void Open(string scene)
        {
            if (!enabled)
                return;

            enabled = false;
            SceneManager.LoadSceneAsync(scene);
        }
    }
}
