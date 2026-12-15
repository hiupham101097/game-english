using EnglishAdventure.Diagnostics;
using EnglishAdventure.Presentation;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EnglishAdventure.Bootstrap
{
    public sealed class SceneEntry : MonoBehaviour
    {
        private const string Menu = "MainMenu";
        private const string Bootstrap = "Bootstrap";
        private const string Village = "StarterVillage";
        private const string Learning = "Learning";
        [SerializeField] private Shader villageShader = null;
        private readonly IMiraLessonRepository miraLessons = new OfflineMiraLessonRepository();
        private PlacementOnboarding onboarding;
        private MiraLesson miraLesson;

        private void Start()
        {
            string scene = gameObject.scene.name;
            if (scene != Bootstrap && PlacementSave.Load() == null)
            {
                Open(Bootstrap);
                return;
            }

            switch (scene)
            {
                case Bootstrap:
                    PlaytestTrace.Mark(PlaytestEvent.BootstrapOpened);
                    if (PlacementSave.Load() == null)
                        StartOnboarding(FoundationUi.CreateMenuCanvas(), false);
                    else
                        Open(Menu);
                    break;
                case Menu:
                    CreateMenu();
                    PlaytestTrace.Mark(PlaytestEvent.MenuOpened);
                    break;
                case Village:
                    MiraLessonStatus status = MiraLesson.LoadStatus(miraLessons.Load());
                    gameObject.AddComponent<VillageScene>().Initialize(villageShader, status, () => Open(Menu), () => Open(Learning));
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
                case Bootstrap:
                    onboarding?.Back();
                    break;
                case Village:
                    Open(Menu);
                    break;
                case Learning:
                    if (miraLesson == null)
                        Open(Village);
                    else
                        miraLesson.Back();
                    break;
            }
        }

        private void CreateMenu()
        {
            FoundationUi ui = FoundationUi.CreateMenuCanvas();
            ui.ShowWelcome(() => Open(Village), () => StartOnboarding(ui, true));
        }

        private void StartOnboarding(FoundationUi ui, bool isRetake)
        {
            if (onboarding != null)
                return;

            ui.BeginPlacement();
            onboarding = new PlacementOnboarding(ui, () => Open(Menu), isRetake ? (System.Action)(() => Open(Menu)) : null);
            onboarding.Render();
        }

        private void CreateLearning()
        {
            FoundationUi ui = FoundationUi.CreateMenuCanvas();
            MiraLessonData data = miraLessons.Load();
            if (data == null)
            {
                ui.BeginPlacement();
                ui.ShowPracticeFeedback("Bài với Mira chưa sẵn sàng", "Hãy thử mở lại bài.",
                    "Về làng", () => Open(Village), null, null);
                return;
            }

            miraLesson = new MiraLesson(ui, PlacementSave.Load(), data, () => Open(Village));
            miraLesson.ShowIntroduction();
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
