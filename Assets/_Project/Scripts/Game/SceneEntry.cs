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
        private PlacementOnboarding onboarding;

        private void Start()
        {
            string scene = gameObject.scene.name;
            if ((scene == Village || scene == Learning) && PlacementSave.Load() == null)
            {
                Open(Menu);
                return;
            }

            switch (scene)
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
                case Menu:
                    onboarding?.Back();
                    break;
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
            bool canEnter = PlacementSave.Load() != null;
            ui.ShowWelcome(canEnter, () =>
            {
                if (canEnter) Open(Village);
                else StartOnboarding(ui);
            }, () => StartOnboarding(ui));
        }

        private void StartOnboarding(FoundationUi ui)
        {
            if (onboarding != null)
                return;

            ui.BeginPlacement();
            onboarding = new PlacementOnboarding(ui, () => Open(Village), () => Open(Menu));
            onboarding.Render();
        }

        private void CreateLearning()
        {
            FoundationUi ui = FoundationUi.CreateMenuCanvas();
            ui.ShowMira(PlacementSave.Load(), () => Open(Village));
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
