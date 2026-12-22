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
        private enum LearningPage { Mira, Library, Vocabulary, GardenSpeaking, GardenWriting }
        private enum VillageArrival { Entrance, GardenGate, Garden }
        private static LearningPage nextLearningPage;
        private static VillageArrival nextVillageArrival;
        private static AdventureRegion? nextAdventure;
        private readonly IMiraLessonRepository miraLessons = new OfflineMiraLessonRepository();
        private PlacementOnboarding onboarding;
        private bool choosingProfile;
        private MiraLesson miraLesson;
        private bool inBreakfast;
        private LibraryLearning library;
        private AdventureScene adventure;

        private void Start()
        {
            string scene = gameObject.scene.name;
            if (CloudPlayer.Enabled && !CloudPlayer.Guest && CloudPlayer.Current == null)
            {
                FoundationUi.CreateMenuCanvas().ShowAccount(() => Open(Bootstrap));
                return;
            }
            if (scene != Bootstrap && PlacementSave.Load() == null)
            {
                nextAdventure = null;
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
                    if (nextAdventure.HasValue)
                        CreateAdventure();
                    else
                        CreateVillage();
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
            CloudPlayer.Current?.Retry();
            if (!Input.GetKeyDown(KeyCode.Escape))
                return;

            switch (gameObject.scene.name)
            {
                case Menu:
                case Bootstrap:
                    if (choosingProfile) Open(Bootstrap);
                    else onboarding?.Back();
                    break;
                case Village:
                    if (adventure == null)
                        Open(Menu);
                    else if (!adventure.TryCloseEncounter())
                        OpenVillage(VillageArrival.Garden);
                    break;
                case Learning:
                    if (inBreakfast)
                        Open(Village);
                    else if (library != null)
                        library.Back();
                    else if (miraLesson != null)
                        miraLesson.Back();
                    else
                        Open(Village);
                    break;
            }
        }

        private void CreateMenu()
        {
            FoundationUi ui = FoundationUi.CreateMenuCanvas();
            ui.ShowWelcome(() => Open(Village), () => StartOnboarding(ui, true));
            ui.AddProfileButton(() => ChooseProfile(ui), false);
        }

        private void ChooseProfile(FoundationUi ui)
        {
            choosingProfile = true;
            ui.BeginPlacement();
            ui.ShowProfiles(slot =>
            {
                if (!enabled) return;
                LearnerPrefs.SwitchTo(slot);
                Open(Bootstrap);
            }, () => Open(Bootstrap));
        }

        private void CreateVillage()
        {
            VillageArrival arrival = nextVillageArrival;
            nextVillageArrival = VillageArrival.Entrance;
            bool garden = arrival == VillageArrival.Garden;
            MiraLessonStatus status = MiraLesson.LoadStatus(miraLessons.Load());
            gameObject.AddComponent<VillageScene>().Initialize(status, PlacementSave.Load().Level, garden,
                arrival == VillageArrival.GardenGate, () => Open(Menu), () => OpenLearning(LearningPage.Mira),
                () => OpenLearning(LearningPage.Library), () => OpenLearning(LearningPage.Vocabulary),
                () => OpenVillage(garden ? VillageArrival.GardenGate : VillageArrival.Garden),
                () => OpenLearning(LearningPage.GardenSpeaking), () => OpenLearning(LearningPage.GardenWriting),
                () => OpenAdventure(AdventureRegion.Forest));
        }

        private void CreateAdventure()
        {
            AdventureRegion region = nextAdventure.Value;
            nextAdventure = null;
            adventure = gameObject.AddComponent<AdventureScene>();
            adventure.Initialize(region, PlacementSave.Load(), () => OpenVillage(VillageArrival.Garden),
                () => OpenAdventure((AdventureRegion)((int)region + 1)));
        }

        private void StartOnboarding(FoundationUi ui, bool isRetake)
        {
            if (onboarding != null)
                return;

            ui.BeginPlacement();
            onboarding = new PlacementOnboarding(ui, () => Open(Menu), isRetake ? (System.Action)(() => Open(Menu)) : null,
                () => ChooseProfile(ui));
            onboarding.Render();
        }

        private void CreateLearning()
        {
            LearningPage page = nextLearningPage;
            nextLearningPage = LearningPage.Mira;
            FoundationUi ui = FoundationUi.CreateMenuCanvas();
            bool garden = page == LearningPage.GardenSpeaking || page == LearningPage.GardenWriting;
            if (page == LearningPage.Library || garden)
            {
                ui.BeginPlacement();
                library = new LibraryLearning(ui, PlacementSave.Load(),
                    () => OpenVillage(garden ? VillageArrival.Garden : VillageArrival.Entrance));
                if (garden)
                    library.OpenPlanSkill(page == LearningPage.GardenSpeaking ? PracticeSkill.Speaking : PracticeSkill.Writing);
                else
                    library.ShowLevels();
                return;
            }

            MiraLessonData data = miraLessons.Load();
            if (data == null)
            {
                ui.BeginPlacement();
                ui.ShowPracticeFeedback("Bài với Mira chưa sẵn sàng", "Hãy thử mở lại bài.",
                    "Về làng", () => Open(Village), null, null);
                return;
            }

            PlacementProfile profile = PlacementSave.Load();
            MiraBreakfastUnit unit = page == LearningPage.Mira ? MiraBreakfastUnit.Load() : null;
            MiraBreakfast breakfast = null;
            if (unit != null)
                breakfast = new MiraBreakfast(ui, unit, () =>
                {
                    inBreakfast = false;
                    miraLesson.ShowIntroduction();
                }, () => Open(Village));
            System.Action openBreakfast = breakfast == null ? null : () =>
            {
                inBreakfast = true;
                breakfast.Start();
            };
            miraLesson = new MiraLesson(ui, profile, data, () => Open(Village), openBreakfast);
            if (page == LearningPage.Vocabulary)
                miraLesson.OpenVillageVocabulary();
            else if (profile.StartWithBasics && breakfast != null && !breakfast.Finished)
                openBreakfast();
            else
                miraLesson.ShowIntroduction();
        }

        private void OpenLearning(LearningPage page)
        {
            if (!enabled)
                return;
            nextLearningPage = page;
            Open(Learning);
        }

        private void OpenVillage(VillageArrival arrival)
        {
            if (!enabled)
                return;
            nextVillageArrival = arrival;
            Open(Village);
        }

        private void OpenAdventure(AdventureRegion region)
        {
            if (!enabled)
                return;
            nextAdventure = region;
            Open(Village);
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
