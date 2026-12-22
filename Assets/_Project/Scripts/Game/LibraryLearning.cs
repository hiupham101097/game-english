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
        private readonly StudioActivity[] activities;
        private readonly DrillBank drills;
        private readonly DrillBank courses;
        private readonly GuidedCourseContent guided;
        private readonly AgeReviewBank ageReviews = AgeReviewBank.Load();
        private LibraryLesson lesson;
        private LearningSituation activeSituation;
        private Action back;
        private Action returnFromSkill;
        private bool usedHelp, heardAudio;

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
            activities = studio?.activities?.Where(a=>a != null && a.Match(profile) && a.Valid).ToArray() ?? Array.Empty<StudioActivity>();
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
                extraReading.Length == 0 ? null : () => ShowExtraReading(0, ShowLevels),
                activities.Length == 0 ? null : () => PickActivity(activities,0,ShowLevels));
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
                    var activity = new LibraryDrills(ui, practice, ShowSkills, daily, profile.Age);
                    back = activity.Back;
                    activity.Show();
                }, course == null ? null : () =>
                {
                    var activity = new LibraryCourse(ui, course, profile.Age, ShowSkills, guided?.Find(course));
                    back = activity.Back;
                    activity.ShowMenu();
                }, () => ShowSchedule(level, daily, course), ShowHistory);
        }

        private void ShowHistory()
        {
            back = ShowSkills;
            var records = Enumerable.Range(0, 4).Select(i =>
                SkillHistory.Load(profile.Age, lesson.level, (PracticeSkill)i)).ToArray();
            int priority = Enumerable.Range(0, 4)
                .OrderBy(i => records[i].Due > 0 && records[i].Due <= SkillHistory.Today ? 0 :
                    records[i].attempts == 0 ? 1 : 2)
                .ThenBy(i => records[i].attempts == 0 ? 0 : (float)records[i].passed / records[i].attempts)
                .ThenBy(i => records[i].attempts).First();
            ui.ShowHistory(lesson.level, records, priority, skill => OpenSkill(skill, ShowHistory), ShowSkills);
        }

        private void ReviewProduction(PracticeSkill skill, SpokenResult result)
        {
            lesson.NoteReview(skill, ProductionSituation, result);
            if (result == null || !result.Assessed || string.IsNullOrWhiteSpace(result.Transcript)) return;
            SkillHistory.Record(profile.Age, lesson.level, skill, result.Accepted, !usedHelp);
            usedHelp = true;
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
            int focus = LearnerPrefs.GetInt($"EnglishAdventure.Library.Course.v1.{profile.Age}.{lesson.level}.focus", -1);
            var target = course == null ? null : guided?.Find(course);
            bool hasGoal = target != null && focus >= 0 && focus < LibraryCourse.SkillNames.Length;
            var due = reviews.FirstOrDefault(item => item.Due && focus == (item.Skill == PracticeSkill.Listening ? 0 : 1))
                ?? reviews.FirstOrDefault(item => item.Due);
            string reason = reviews.Length == 0 ? "Nếu chọn sai ở bài Nghe hoặc Đọc, bạn sẽ có bài ôn vào hôm sau." :
                "Trong lúc chờ, bạn có thể luyện thêm theo chặng.";
            string label = null;
            Action start = null;
            DrillSet practice = drills?.For(lesson.level, profile.Age);
            var nextAnswer = new[] { 3, 4, OpenAnswerReview.TranslateToEnglish }
                .Where(mode => (mode == OpenAnswerReview.TranslateToEnglish ? course : practice) != null)
                .Select(mode => OpenAnswerReview.Load(profile.Age, lesson.level, mode))
                .Where(entry => entry.day > 0).OrderBy(entry => entry.day).FirstOrDefault();
            if (nextAnswer != null)
            {
                schedule = reviews.Length == 0 ? nextAnswer.Status : schedule + "  ·  " + nextAnswer.Status;
                if (reviews.Length == 0) reason = "Khi đến hạn, hãy thử viết lại mà chưa xem gợi ý.";
            }
            if (nextAnswer != null && nextAnswer.Due && (due == null || nextAnswer.day < due.Day))
            {
                reason = "Thử lại câu lần trước bạn cần sửa. Làm đúng không dùng gợi ý sẽ giãn lần ôn tiếp theo.";
                label = "Ôn " + char.ToLowerInvariant(nextAnswer.Label[0]) + nextAnswer.Label.Substring(1);
                start = () =>
                {
                    back = Home;
                    nextAnswer.Practice(ui, nextAnswer.Mode == OpenAnswerReview.TranslateToEnglish ? course : practice, Home);
                };
            }
            else if (due != null)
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
                        SkillHistory.Record(profile.Age, source.level, review.Skill, correct, independent);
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
                    var matching = activities.Where(a => a.skill == step.skill).ToArray();
                    if (matching.Length > 0) PickActivity(matching,0,returnToStep);
                    else if (step.Skill == PracticeSkill.Reading && extraReading.Length > 0)
                        ShowExtraReading(0, returnToStep);
                    else
                        OpenPlanSkill(step.Skill, returnToStep);
                },
                index > 0 ? () => ShowPlanStep(index - 1) : null,
                index + 1 < plan.steps.Length ? () => ShowPlanStep(index + 1) : null);
        }

        private void PickActivity(StudioActivity[] items, int page, Action exit)
        {
            back = exit;
            ui.StudioPicker(items,page, i=>OpenActivity(items[i],()=>PickActivity(items,page,exit)),
                n=>PickActivity(items,n,exit),exit);
        }

        private void OpenActivity(StudioActivity item, Action exit)
        {
            bool helped=false, heard=false;
            var skill=Enum.Parse<PracticeSkill>(item.skill);
            void Record(SpokenResult result)
            {
                if (result==null || !result.Assessed || string.IsNullOrWhiteSpace(result.Transcript)) return;
                SkillHistory.Record(profile.Age,item.level,skill,result.Accepted,!helped);
                helped=true;
            }
            void Listen(bool reveal)
            {
                back=exit;
                helped |= reveal;
                var question=new PracticeQuestion {audio="studio:"+item.audio,transcript=item.transcript,
                    prompt=item.prompt,options=item.options,answer=item.answer,explanation=item.explanation};
                ui.ShowLibraryQuestion(item.level,question,null,reveal,()=>Listen(!reveal),choice=>{
                    bool correct=item.options[choice]==item.answer;
                    SkillHistory.Record(profile.Age,item.level,skill,correct,!helped && heard);
                    helped=true;
                    ui.ShowPracticeFeedback(correct?"Đúng":"Chưa đúng",correct ? item.answer+"\n"+item.explanation : AnswerFeedback.Choice(question,choice),
                        "Nghe lại",()=>Listen(false),"Quay lại",exit);
                },exit,"Quay lại",played:()=>heard=true);
            }
            if(item.Listening){Listen(false);return;}
            void Guide(Action resume,bool example)
            {
                helped |= example;
                back=resume;
                ui.StudioGuide(example ? "Bài mẫu" : "Tiêu chí bắt buộc",example ? item.model :
                    string.Join("\n",item.criteria.Select((c,i)=>$"{i+1}. {c}")),resume);
            }
            void Speak()
            {
                back=exit;
                ui.ShowLibrarySpeaking(item.level,item.prompt,()=>{
                    back=Speak;
                    ui.ShowMicrophone(item.level,item.prompt,false,Speak,exit,criteria:item.criteria,reviewed:Record);
                },()=>Guide(Speak,true),exit,()=>Guide(Speak,false),true);
            }
            if(skill==PracticeSkill.Speaking){Speak();return;}
            string key="EnglishAdventure.Studio.Draft."+item.id;
            string draft=LearnerPrefs.GetString(key);
            var task=new WritingTask("Bài bổ sung",item.prompt,$"{item.criteria.Length} ý bắt buộc",item.model,item.min,item.max);
            void Save(){LearnerPrefs.SetString(key,draft);LearnerPrefs.Save();}
            void Write()
            {
                back=()=>{Save();exit();};
                ui.ShowLibraryWriting(item.level,task,0,draft,value=>draft=value,_=>Write(),
                    ()=>{Save();Guide(Write,true);},Save,back,()=>Guide(Write,false),false,Record,item.criteria);
            }
            Write();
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
                    ui.ShowPracticeFeedback("Chưa đúng", AnswerFeedback.Choice(question,choice), "Thử lại",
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
            usedHelp = heardAudio = false;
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
            usedHelp |= transcript;
            ui.ShowLibraryQuestion(lesson.level, question, listening ? null : lesson.passage, transcript,
                listening ? () => ShowQuestion(skill, question, !transcript) : null, choice =>
                {
                    SkillHistory.Record(profile.Age, lesson.level, skill, question.options[choice] == question.answer,
                        !usedHelp && (!listening || heardAudio));
                    usedHelp = true;
                    if (question.options[choice] != question.answer)
                        new SkillReview(profile.Age, lesson.level, skill).Mistake(string.IsNullOrEmpty(lesson.id));
                    bool hasNotes = question.optionNotes?.Length == question.options.Length;
                    Action retry = () => ShowQuestion(skill, question, transcript);
                    Action explain = hasNotes ? () => ShowQuestionExplanation(question, choice, retry) : null;
                    if (question.options[choice] == question.answer)
                    {
                        lesson.MarkCorrectChoice(skill);
                        if (explain != null) explain();
                        else ui.ShowPracticeFeedback("Đúng", question.explanation, "Về bài học", returnFromSkill, null, null);
                    }
                    else
                    {
                        ui.ShowPracticeFeedback("Chưa đúng", AnswerFeedback.Choice(question,choice), "Thử lại", retry, "Về bài học",
                            returnFromSkill, explain);
                    }
                }, returnFromSkill, readAloud: listening ? null : () => OpenReadingMicrophone(lesson.level, lesson.passage,
                    () => ShowQuestion(skill, question, transcript)),
                guide: () => { usedHelp = true; ShowGuide(() => ShowQuestion(skill, question, transcript)); },
                played: () => heardAudio = true);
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
                return question.options[selected] == question.answer ? question.answer + "\n" + question.explanation : AnswerFeedback.Choice(question,selected);
            return (question.options[selected]==question.answer ? "Bạn chọn · " : "Bạn chọn sai · ") + question.options[selected] + "\n\n" + string.Join("\n\n",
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
                ui.ShowMicrophone(lesson.level, speaking.prompt, false, back, returnFromSkill,
                    reviewed: result => ReviewProduction(PracticeSkill.Speaking, result));
            }, () =>
            {
                usedHelp = true;
                lesson.NoteModel(PracticeSkill.Speaking, ProductionSituation);
                back = () => ShowSpeaking(speaking);
                ui.ShowLibraryModel(speaking.model, back, returnFromSkill);
            }, returnFromSkill,
                () => { usedHelp = true; ShowGuide(() => ShowSpeaking(speaking)); });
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
                usedHelp = true;
                lesson.NoteModel(PracticeSkill.Writing, ProductionSituation);
                ui.ShowWritingExample(task, back, returnFromSkill);
            }, Save, back, () =>
            {
                Save();
                usedHelp = true;
                ShowGuide(() => ShowWriting(index));
            }, string.IsNullOrEmpty(lesson.id),
                result => ReviewProduction(PracticeSkill.Writing, result));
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
        // Legacy Nói/Viết flags also covered model views. Keep them as history only.
        // Each group of four bits uses the PracticeSkill order, scoped to the lesson.
        private const int Viewed = 4, Submitted = 8, Reviewed = 12, Passed = 16;
        private static int PassBit(PracticeSkill skill) =>
            1 << ((int)skill + (skill is PracticeSkill.Speaking or PracticeSkill.Writing ? Passed : 0));
        private static readonly int AllPassed = PassBit(PracticeSkill.Listening) | PassBit(PracticeSkill.Reading) |
            PassBit(PracticeSkill.Speaking) | PassBit(PracticeSkill.Writing);
        internal bool Complete => (LearnerPrefs.GetInt(SaveKey) & AllPassed) == AllPassed;

        internal string Status(PracticeSkill skill, LearningSituation situation, out bool passed)
        {
            int flags = LearnerPrefs.GetInt(ProgressKey(skill, situation));
            int bit = 1 << (int)skill;
            passed = (flags & PassBit(skill)) != 0;
            if (passed) return "Đã đạt";
            if ((flags & (bit << Reviewed)) != 0) return "Cần sửa";
            if ((flags & (bit << Submitted)) != 0) return "Chưa chấm";
            if ((flags & (bit << Viewed)) != 0) return "Đã xem mẫu";
            return (flags & bit) != 0 ? "Lịch sử cũ" : "";
        }

        internal void NoteModel(PracticeSkill skill, LearningSituation situation) =>
            AddEvidence(ProgressKey(skill, situation), 1 << (Viewed + (int)skill));

        internal void NoteReview(PracticeSkill skill, LearningSituation situation, SpokenResult result)
        {
            if (result == null || string.IsNullOrWhiteSpace(result.Transcript)) return;
            int shift = result.Accepted ? Passed : result.Assessed ? Reviewed : Submitted;
            AddEvidence(ProgressKey(skill, situation), 1 << (shift + (int)skill));
        }

        internal bool IsValid() =>
            MiraLessonData.HasText(level, topic, passage) &&
            listening != null && listening.IsValid() && MiraLessonData.HasText(listening.audio, listening.transcript) &&
            reading != null && reading.IsValid() && speaking != null && writing != null &&
            MiraLessonData.HasText(speaking.prompt, speaking.model, writing.prompt, writing.model) &&
            guide != null && guide.IsValid();

        internal void MarkCorrectChoice(PracticeSkill skill)
        {
            if (skill is PracticeSkill.Listening or PracticeSkill.Reading)
                AddEvidence(SaveKey, PassBit(skill));
        }

        private static void AddEvidence(string key, int flags)
        {
            LearnerPrefs.SetInt(key, LearnerPrefs.GetInt(key) | flags);
            LearnerPrefs.Save();
        }

        private string ProductionKey(LearningSituation situation) =>
            situation == null ? SaveKey : SaveKey + ".situation." + situation.Id;

        private string ProgressKey(PracticeSkill skill, LearningSituation situation) =>
            skill == PracticeSkill.Speaking || skill == PracticeSkill.Writing ? ProductionKey(situation) : SaveKey;

        private string DraftKey(LearningSituation situation, int index) => ProductionKey(situation) +
            (index == 0 ? ".draft" : $".writing.v1.{index}.draft");

        internal string LoadDraft(LearningSituation situation, int index) => LearnerPrefs.GetString(DraftKey(situation, index));

        internal void SaveDraft(string draft, LearningSituation situation, int index)
        {
            string key = DraftKey(situation, index);
            if (LearnerPrefs.GetString(key) == draft)
                return;
            LearnerPrefs.SetString(key, draft);
            LearnerPrefs.Save();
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
