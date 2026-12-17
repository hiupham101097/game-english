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
        private readonly LibraryLesson[] continuations;
        private readonly PlacementProfile profile;
        private readonly LearningSituation situation;
        private readonly StudioPlan plan;
        private readonly StudioReading[] extraReading;
        private readonly DrillBank drills;
        private readonly DrillBank courses;
        private readonly GuidedCourseContent guided;
        private readonly AgeReviewBank ageReviews = AgeReviewBank.Load();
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
            var bank = LibraryLessonBank.Load();
            lessons = bank?.lessons;
            continuations = bank?.continuations;
            drills = DrillBank.Load();
            courses = DrillBank.Load("LibraryCourses", course: true);
            guided = GuidedCourseContent.Load();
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

            ui.ShowLibraryLevels(lessons, continuations, index => Select(index, null), OpenPersonalPlan, leave,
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
            int level = (int)Enum.Parse<EnglishLevel>(lesson.level);
            bool first = lesson == lessons[level];
            LibraryLesson other = first ? continuations[level] : lessons[level];
            DrillSet practice = drills?.For(lesson.level, profile.Age);
            DrillSet course = courses?.For(lesson.level, profile.Age);
            DailyReview daily = DailyReview.For(lesson.level, profile.Age);
            ui.ShowLibrarySkills(lesson, first ? activeSituation : null, skill => OpenSkill(skill, ShowSkills), ShowLevels,
                () => ShowGuide(ShowSkills), first ? "Bài tiếp theo" : "Bài trước", () =>
                {
                    lesson = other;
                    ShowSkills();
                }, practice == null ? null : () =>
                {
                    var activity = new LibraryDrills(ui, practice, ShowSkills, daily);
                    back = activity.Back;
                    activity.Show();
                }, course == null ? null : () =>
                {
                    var activity = new LibraryCourse(ui, course, profile.Age, ShowSkills, guided?.Find(course));
                    back = activity.Back;
                    activity.ShowMenu();
                }, () => ShowSchedule(level, daily, course));
        }

        private void ShowSchedule(int level, DailyReview gap, DrillSet course)
        {
            back = ShowSkills;
            void Home() => ShowSchedule(level, gap, course);
            var listening = new SkillReview(profile.Age, lesson.level, PracticeSkill.Listening);
            var reading = new SkillReview(profile.Age, lesson.level, PracticeSkill.Reading);
            var reviews = new[] { listening, reading }.Where(item => item.Day > 0).OrderBy(item => item.Day).ToArray();
            string schedule = reviews.Length == 0 ? "Chưa có lịch ôn Nghe hoặc Đọc" :
                string.Join("  ·  ", reviews.Select(item => item.Schedule));
            int focus = PlayerPrefs.GetInt($"EnglishAdventure.Library.Course.v1.{profile.Age}.{lesson.level}.focus", -1);
            var target = course == null ? null : guided?.Find(course);
            bool hasGoal = target != null && focus >= 0 && focus < LibraryCourse.SkillNames.Length;
            var due = reviews.FirstOrDefault(item => item.Due && focus == (item.Skill == PracticeSkill.Listening ? 0 : 1))
                ?? reviews.FirstOrDefault(item => item.Due);
            string reason = reviews.Length == 0 ? "Nếu chọn sai ở bài Nghe hoặc Đọc, bạn sẽ có bài ôn vào hôm sau." :
                "Trong lúc chờ, bạn có thể luyện thêm theo chặng.";
            string label = null;
            Action start = null;
            if (due != null)
            {
                reason = due.Name + " · " + due.Reason;
                label = "Ôn " + due.Name.ToLowerInvariant();
                var personal = due.AgeTurn ? ageReviews?.Find(profile.Age, lesson.level, due.Skill) : null;
                start = () => ReviewQuestion(due, due.Continuation ? continuations[level] : lessons[level], personal, Home);
            }
            else if (target != null)
            {
                label = "Buổi học 4 kỹ năng";
                if (hasGoal)
                {
                    reason = "Mục tiêu bạn đã chọn · " + LibraryCourse.SkillNames[focus];
                    label = "Luyện " + LibraryCourse.SkillNames[focus].ToLowerInvariant();
                }
                start = () =>
                {
                    var activity = new LibraryCourse(ui, course, profile.Age, Home, target);
                    back = activity.Back;
                    if (hasGoal) activity.PracticeFocus(focus);
                    else activity.ShowGuidedIntro();
                };
            }
            ui.ShowDailyReviewHome(lesson.level, schedule, reason, label, start, gap, () =>
            {
                back = Home;
                gap.Question(ui, Home);
            }, ShowSkills);
        }

        private void ReviewQuestion(SkillReview review, LibraryLesson source, AgeReviewLesson personal, Action home)
        {
            bool listening = review.Skill == PracticeSkill.Listening;
            PracticeQuestion question = listening ? personal?.listening ?? source.listening : personal?.reading ?? source.reading;
            string passage = personal?.passage ?? source.passage;
            bool heard = false, assisted = false;
            back = home;
            void Render(bool transcript)
            {
                assisted |= transcript;
                ui.ShowLibraryQuestion(source.level, question, listening ? null : passage, transcript,
                    () => Render(!transcript), choice =>
                    {
                        bool correct = question.options[choice] == question.answer;
                        bool independent = !listening || (heard && !assisted);
                        review.Answer(correct, independent, personal != null);
                        string note = correct && !independent ? "Lần sau hãy nghe trước khi chọn và thử ẩn lời thoại.\n" : "";
                        string body = note + review.Schedule + "\n\n" + ChoiceExplanation(question, choice);
                        if (listening) body += "\n\nLời nghe · " + question.transcript;
                        ui.ShowLibraryExplanation(correct ? "Đúng · Giải thích" : "Ôn lại vào ngày mai", body,
                            "Về lịch ôn", home, null, null);
                    }, home, "Về lịch ôn", played: () => heard = true);
            }
            Render(false);
        }

        private void ShowGuide(Action returnTo)
        {
            back = returnTo;
            var guidance = lesson.guide;
            var speaking = PersonalTask(false);
            var writing = PersonalTask(true);
            if (speaking != null && writing != null)
            {
                guidance = new LibraryGuide
                {
                    objective = "Luyện bốn kỹ năng theo cấp " + lesson.level + " · " + activeSituation.Topic,
                    grammar = guidance.grammar,
                    terms = guidance.terms,
                    steps = new[] { guidance.steps[0], speaking.prompt, guidance.steps[2], writing.prompt },
                };
            }
            ui.ShowLibraryGuide(lesson.level, guidance, returnTo);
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
                    LibraryProduction speaking = PersonalTask(false) ?? lesson.speaking;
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
                    if (question.options[choice] != question.answer)
                        new SkillReview(profile.Age, lesson.level, skill).Mistake(string.IsNullOrEmpty(lesson.id));
                    bool hasNotes = question.optionNotes?.Length == question.options.Length;
                    Action retry = () => ShowQuestion(skill, question, transcript);
                    Action explain = hasNotes ? () => ShowQuestionExplanation(question, choice, retry) : null;
                    if (question.options[choice] == question.answer)
                    {
                        lesson.Mark(skill);
                        if (explain != null) explain();
                        else ui.ShowPracticeFeedback("Đúng", question.explanation, "Về bài học", returnFromSkill, null, null);
                    }
                    else
                    {
                        ui.ShowPracticeFeedback("Chưa đúng", question.hint, "Thử lại", retry, "Về bài học",
                            returnFromSkill, explain);
                    }
                }, returnFromSkill, readAloud: listening ? null : () => OpenReadingMicrophone(lesson.level, lesson.passage,
                    () => ShowQuestion(skill, question, transcript)),
                guide: () => ShowGuide(() => ShowQuestion(skill, question, transcript)));
        }

        private void ShowQuestionExplanation(PracticeQuestion question, int selected, Action retry)
        {
            bool correct = question.options[selected] == question.answer;
            string body = ChoiceExplanation(question, selected);
            ui.ShowLibraryExplanation(correct ? "Đúng · Giải thích" : "Giải thích từng lựa chọn", body,
                "Về bài học", returnFromSkill, correct ? null : "Thử lại", correct ? null : retry);
        }

        private static string ChoiceExplanation(PracticeQuestion question, int selected)
        {
            if (question.optionNotes?.Length != question.options.Length)
                return question.answer + "\n" + question.explanation;
            return $"Bạn chọn · {question.options[selected]}\n\n" + string.Join("\n\n",
                question.options.Select((option, index) =>
                    (option == question.answer ? "Đáp án · " : "") + option + "\n" + question.optionNotes[index]));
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
                    lesson.Mark(PracticeSkill.Speaking, ProductionSituation);
                    returnFromSkill();
                });
            }, () => ShowModel(PracticeSkill.Speaking, speaking.model), returnFromSkill,
                () => ShowGuide(() => ShowSpeaking(speaking)));
        }

        private LearningSituation ProductionSituation => string.IsNullOrEmpty(lesson.id) ? activeSituation : null;

        private LibraryProduction PersonalTask(bool writing) => ProductionSituation != null
            ? ProductionSituation.Task(profile.Level, writing) : null;

        private void ShowWriting(int index)
        {
            LibraryProduction writing = PersonalTask(true) ?? lesson.writing;
            var level = Enum.Parse<EnglishLevel>(lesson.level);
            WritingTask task = WritingTask.For(level, index, writing);
            string draft = lesson.LoadDraft(ProductionSituation, index);
            void Save() => lesson.SaveDraft(draft, ProductionSituation, index);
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
                    lesson.Mark(PracticeSkill.Writing, ProductionSituation);
                    returnFromSkill();
                });
            }, Save, back, () =>
            {
                Save();
                ShowGuide(() => ShowWriting(index));
            }, string.IsNullOrEmpty(lesson.id));
        }

        private void ShowModel(PracticeSkill skill, string model)
        {
            back = returnFromSkill;
            ui.ShowLibraryModel(model, () =>
            {
                lesson.Mark(skill, ProductionSituation);
                returnFromSkill();
            }, returnFromSkill);
        }
    }

    [Serializable]
    internal sealed class LibraryLessonBank
    {
        private static readonly string[] Levels = { "A1", "A2", "B1", "B2", "C1", "C2" };
        public LibraryLesson[] lessons;
        public LibraryLesson[] continuations;

        internal static LibraryLessonBank Load()
        {
            TextAsset asset = Resources.Load<TextAsset>("LibraryLessons");
            try
            {
                var bank = asset == null ? null : JsonUtility.FromJson<LibraryLessonBank>(asset.text);
                if (IsValid(bank?.lessons, item => string.IsNullOrEmpty(item.id)) &&
                    IsValid(bank?.continuations, item => item.id == "practice"))
                    return bank;
            }
            catch (ArgumentException)
            {
                // Present the same unavailable state for malformed and missing data.
            }

            Debug.LogWarning("Library lessons are missing or invalid.");
            return null;
        }

        private static bool IsValid(LibraryLesson[] items, Predicate<LibraryLesson> validId) =>
            items != null && items.Length == Levels.Length &&
            items.All(item => item != null && validId(item) && item.IsValid()) &&
            items.Select(item => item.level).SequenceEqual(Levels);
    }

    [Serializable]
    internal sealed class LibraryLesson
    {
        public string level;
        public string id;
        public string topic;
        public string passage;
        public PracticeQuestion listening;
        public PracticeQuestion reading;
        public LibraryProduction speaking;
        public LibraryProduction writing;
        public LibraryGuide guide;

        private string SaveKey => "EnglishAdventure.Library.v1." + level + (string.IsNullOrEmpty(id) ? "" : "." + id);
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
            MiraLessonData.HasText(speaking.prompt, speaking.model, writing.prompt, writing.model) &&
            guide != null && guide.IsValid();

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
    internal sealed class LibraryGuide
    {
        public string objective;
        public string[] steps;
        public string grammar;
        public LibraryTerm[] terms;

        internal bool IsValid() => MiraLessonData.HasText(objective, grammar) &&
            steps != null && steps.Length == 4 && MiraLessonData.HasText(steps) &&
            terms != null && terms.Length >= 2 && terms.All(term => term != null && term.IsValid());
    }

    [Serializable]
    internal sealed class LibraryTerm
    {
        public string term;
        public string pronunciation;
        public string category;
        public string meaning;
        public string usage;
        public string example;
        public string translation;

        internal bool IsValid() => MiraLessonData.HasText(term, pronunciation, category, meaning, usage, example, translation);
    }

    [Serializable]
    internal sealed class LibraryProduction
    {
        public string prompt;
        public string model;
    }
}
