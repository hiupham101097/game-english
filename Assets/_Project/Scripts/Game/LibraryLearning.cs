using System;
using System.Linq;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal sealed class LibraryLearning
    {
        private readonly FoundationUi ui;
        private readonly Action leave;
        private readonly LibraryLesson[] lessons;
        private readonly PlacementProfile profile;
        private readonly LearningSituation situation;
        private readonly StudioPlan plan;
        private readonly StudioReading[] extraReading;
        private LibraryLesson lesson;
        private LearningSituation activeSituation;
        private Action back;
        private Action returnFromSkill;

        internal LibraryLearning(FoundationUi ui, PlacementProfile profile, Action leave)
        {
            this.ui = ui;
            this.profile = profile;
            situation = LearningSituation.For(profile);
            this.leave = leave;
            lessons = LibraryLessonBank.Load();
            var studio = StudioLearningContent.Load();
            plan = studio?.PlanFor(profile);
            extraReading = studio?.ReadingFor(profile) ?? Array.Empty<StudioReading>();
        }

        internal void Back() => back();

        internal void ShowLevels()
        {
            back = leave;
            if (lessons == null)
            {
                ui.ShowPracticeFeedback("Chưa mở được thư viện", "Hãy thử mở lại.", "Về làng", leave, null, null);
                return;
            }

            ui.ShowLibraryLevels(lessons, index => Select(index, null), OpenPersonalPlan, leave,
                extraReading.Length == 0 ? null : () => ShowExtraReading(0, ShowLevels));
        }

        private void Select(int index, LearningSituation context)
        {
            lesson = lessons[index];
            activeSituation = context;
            ShowSkills();
        }

        private void ShowSkills()
        {
            back = ShowLevels;
            ui.ShowLibrarySkills(lesson, activeSituation, skill => OpenSkill(skill, ShowSkills), ShowLevels);
        }

        private void OpenPersonalPlan()
        {
            if (plan == null)
                Select((int)profile.Level, situation);
            else
                ShowPlanStep(0);
        }

        private void ShowPlanStep(int index)
        {
            back = ShowLevels;
            StudioPlanStep step = plan.steps[index];
            Action returnToStep = () => ShowPlanStep(index);
            ui.ShowStudioPlan(plan, index, ShowLevels,
                () =>
                {
                    if (step.Skill == PracticeSkill.Reading && extraReading.Length > 0)
                        ShowExtraReading(0, returnToStep);
                    else
                        OpenPlanSkill(step.Skill, returnToStep);
                },
                index > 0 ? () => ShowPlanStep(index - 1) : null,
                index + 1 < plan.steps.Length ? () => ShowPlanStep(index + 1) : null);
        }

        private void ShowExtraReading(int index, Action returnTo)
        {
            back = returnTo;
            StudioReading reading = extraReading[index];
            PracticeQuestion question = reading.ToQuestion();
            string heading = $"{profile.Level} · Câu {index + 1}/{extraReading.Length}";
            ui.ShowLibraryQuestion(heading, question, reading.passage, false, null, choice =>
            {
                if (question.options[choice] != question.answer)
                {
                    ui.ShowPracticeFeedback("Chưa đúng", question.hint, "Thử lại",
                        () => ShowExtraReading(index, returnTo), "Quay lại", returnTo);
                    return;
                }
                bool last = index + 1 == extraReading.Length;
                ui.ShowPracticeFeedback("Đúng", question.explanation, last ? "Quay lại" : "Câu tiếp",
                    last ? returnTo : () => ShowExtraReading(index + 1, returnTo), last ? null : "Quay lại",
                    last ? null : returnTo);
            }, returnTo, "Quay lại", () => OpenReadingMicrophone(profile.Level.ToString(), reading.passage,
                () => ShowExtraReading(index, returnTo)));
        }

        internal void OpenPlanSkill(PracticeSkill skill)
        {
            OpenPlanSkill(skill, ShowSkills);
        }

        private void OpenPlanSkill(PracticeSkill skill, Action returnTo)
        {
            if (lessons == null)
            {
                ShowLevels();
                return;
            }
            lesson = lessons[(int)profile.Level];
            activeSituation = situation;
            OpenSkill(skill, returnTo);
        }

        private void OpenSkill(PracticeSkill skill, Action returnTo)
        {
            returnFromSkill = returnTo;
            back = returnTo;
            switch (skill)
            {
                case PracticeSkill.Listening:
                    ShowQuestion(skill, lesson.listening, false);
                    break;
                case PracticeSkill.Reading:
                    ShowQuestion(skill, lesson.reading, false);
                    break;
                case PracticeSkill.Speaking:
                    LibraryProduction speaking = activeSituation?.Task(profile.Level, false) ?? lesson.speaking;
                    ShowSpeaking(speaking);
                    break;
                case PracticeSkill.Writing:
                    ShowWriting(0);
                    break;
            }
        }

        private void ShowQuestion(PracticeSkill skill, PracticeQuestion question, bool transcript)
        {
            back = returnFromSkill;
            bool listening = skill == PracticeSkill.Listening;
            ui.ShowLibraryQuestion(lesson.level, question, listening ? null : lesson.passage, transcript,
                listening ? () => ShowQuestion(skill, question, !transcript) : null, choice =>
                {
                    if (question.options[choice] == question.answer)
                    {
                        lesson.Mark(skill);
                        ui.ShowPracticeFeedback("Đúng", question.explanation, "Về bài học", returnFromSkill, null, null);
                    }
                    else
                    {
                        ui.ShowPracticeFeedback("Chưa đúng", question.hint, "Thử lại",
                            () => ShowQuestion(skill, question, transcript), "Về bài học", returnFromSkill);
                    }
                }, returnFromSkill, readAloud: listening ? null : () => OpenReadingMicrophone(lesson.level, lesson.passage,
                    () => ShowQuestion(skill, question, transcript)));
        }

        private void OpenReadingMicrophone(string level, string passage, Action returnToReading)
        {
            back = returnToReading;
            ui.ShowMicrophone(level, passage, true, returnToReading);
        }

        private void ShowSpeaking(LibraryProduction speaking)
        {
            back = returnFromSkill;
            ui.ShowLibrarySpeaking(lesson.level, speaking.prompt, () =>
            {
                back = () => ShowSpeaking(speaking);
                ui.ShowMicrophone(lesson.level, speaking.prompt, false, back, () =>
                {
                    lesson.Mark(PracticeSkill.Speaking, activeSituation);
                    returnFromSkill();
                });
            }, () => ShowModel(PracticeSkill.Speaking, speaking.model), returnFromSkill);
        }

        private void ShowWriting(int index)
        {
            LibraryProduction writing = activeSituation?.Task(profile.Level, true) ?? lesson.writing;
            var level = Enum.Parse<EnglishLevel>(lesson.level);
            WritingTask task = WritingTask.For(level, index, writing);
            string draft = lesson.LoadDraft(activeSituation, index);
            void Save() => lesson.SaveDraft(draft, activeSituation, index);
            back = () => { Save(); returnFromSkill(); };
            ui.ShowLibraryWriting(lesson.level, task, index, draft, value => draft = value, next =>
            {
                Save();
                ShowWriting(next);
            }, () =>
            {
                Save();
                back = () => ShowWriting(index);
                ui.ShowWritingExample(task, back, () =>
                {
                    lesson.Mark(PracticeSkill.Writing, activeSituation);
                    returnFromSkill();
                });
            }, Save, back);
        }

        private void ShowModel(PracticeSkill skill, string model)
        {
            back = returnFromSkill;
            ui.ShowLibraryModel(model, () =>
            {
                lesson.Mark(skill, activeSituation);
                returnFromSkill();
            }, returnFromSkill);
        }
    }

    [Serializable]
    internal sealed class LibraryLessonBank
    {
        private static readonly string[] Levels = { "A1", "A2", "B1", "B2", "C1", "C2" };
        public LibraryLesson[] lessons;

        internal static LibraryLesson[] Load()
        {
            TextAsset asset = Resources.Load<TextAsset>("LibraryLessons");
            try
            {
                var bank = asset == null ? null : JsonUtility.FromJson<LibraryLessonBank>(asset.text);
                if (bank?.lessons != null && bank.lessons.Length == Levels.Length &&
                    bank.lessons.All(item => item != null && item.IsValid()) &&
                    bank.lessons.Select(item => item.level).SequenceEqual(Levels))
                    return bank.lessons;
            }
            catch (ArgumentException)
            {
                // Present the same unavailable state for malformed and missing data.
            }

            Debug.LogWarning("Library lessons are missing or invalid.");
            return null;
        }
    }

    [Serializable]
    internal sealed class LibraryLesson
    {
        public string level;
        public string topic;
        public string passage;
        public PracticeQuestion listening;
        public PracticeQuestion reading;
        public LibraryProduction speaking;
        public LibraryProduction writing;

        private string SaveKey => "EnglishAdventure.Library.v1." + level;
        private int CompletedMask => PlayerPrefs.GetInt(SaveKey) & 15;

        internal bool Complete => CompletedMask == 15;
        internal bool HasPracticed(PracticeSkill skill, LearningSituation situation)
        {
            string key = ProgressKey(skill, situation);
            return (PlayerPrefs.GetInt(key) & (1 << (int)skill)) != 0;
        }

        internal bool IsValid() =>
            MiraLessonData.HasText(level, topic, passage) &&
            listening != null && listening.IsValid() && MiraLessonData.HasText(listening.audio, listening.transcript) &&
            reading != null && reading.IsValid() && speaking != null && writing != null &&
            MiraLessonData.HasText(speaking.prompt, speaking.model, writing.prompt, writing.model);

        internal void Mark(PracticeSkill skill, LearningSituation situation = null)
        {
            string key = ProgressKey(skill, situation);
            PlayerPrefs.SetInt(key, (PlayerPrefs.GetInt(key) & 15) | (1 << (int)skill));
            PlayerPrefs.Save();
        }

        private string ProductionKey(LearningSituation situation) =>
            situation == null ? SaveKey : SaveKey + ".situation." + situation.Id;

        private string ProgressKey(PracticeSkill skill, LearningSituation situation) =>
            skill == PracticeSkill.Speaking || skill == PracticeSkill.Writing ? ProductionKey(situation) : SaveKey;

        private string DraftKey(LearningSituation situation, int index) => ProductionKey(situation) +
            (index == 0 ? ".draft" : $".writing.v1.{index}.draft");

        internal string LoadDraft(LearningSituation situation, int index) => PlayerPrefs.GetString(DraftKey(situation, index));

        internal void SaveDraft(string draft, LearningSituation situation, int index)
        {
            string key = DraftKey(situation, index);
            if (PlayerPrefs.GetString(key) == draft)
                return;
            PlayerPrefs.SetString(key, draft);
            PlayerPrefs.Save();
        }
    }

    [Serializable]
    internal sealed class LibraryProduction
    {
        public string prompt;
        public string model;
    }
}
