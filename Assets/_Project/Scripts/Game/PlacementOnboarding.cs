using System;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal sealed class PlacementOnboarding
    {
        private static readonly string[] Ages = { "Dưới 13 tuổi", "13–17 tuổi", "Từ 18 tuổi", "Không muốn trả lời" };
        private static readonly string[] Goals = { "Giao tiếp hằng ngày", "Học ở trường", "Du lịch", "Công việc" };
        private static readonly string[] ChildGoals = { Goals[0], Goals[1], Goals[2] };
        private static readonly string[] Levels = { "A1", "A2", "B1", "B2", "C1", "C2", "Pre-A1", "Làm bài đánh giá" };

        private readonly FoundationUi ui;
        private readonly Action openMenu;
        private readonly Action profiles;
        private readonly Action returnToMenu;
        private readonly PlacementMark[] marks = new PlacementMark[4];
        private readonly string[] notes = new string[4];
        private Action screenBack;
        private int age = -1;
        private int goal = -1;
        private int step;
        private int form;
        private int section;
        private EnglishLevel band;
        private EnglishLevel? passedBeforeBand;
        private bool preferBasics;
        private string draft = "";

        public PlacementOnboarding(FoundationUi ui, Action openMenu, Action returnToMenu, Action profiles)
        {
            this.ui = ui;
            this.profiles = profiles;
            this.openMenu = openMenu;
            this.returnToMenu = returnToMenu;
        }

        public void Render()
        {
            screenBack = BackSetup;
            switch (step)
            {
                case 0:
                    ui.ShowPlacementChoices("Độ tuổi", "Bạn thuộc nhóm tuổi nào?", Ages, age, Choose, returnToMenu);
                    if (returnToMenu == null) ui.AddProfileButton(profiles, true);
                    break;
                case 1:
                    ui.ShowPlacementChoices("Mục tiêu", "Bạn muốn dùng tiếng Anh để làm gì?",
                        age == (int)AgeBand.Child ? ChildGoals : Goals, goal, Choose, Back);
                    break;
                default:
                    ui.ShowPlacementChoices("Đánh giá đầu vào", "Chọn cấp để thử đủ 4 kỹ năng.", Levels, -1, Begin, Back);
                    break;
            }
        }

        private void Begin(int choice)
        {
            // The selected level determines the first test, never the saved result.
            passedBeforeBand = null;
            preferBasics = Levels[choice] == "Pre-A1";
            EnglishLevel start = Enum.TryParse(Levels[choice], out EnglishLevel selected) ? selected : EnglishLevel.A1;
            BeginBand(start);
        }

        private void BeginBand(EnglishLevel level)
        {
            band = level;
            form = PlacementLevelChecks.TakeForm((AgeBand)age, level);
            section = 0;
            draft = "";
            Array.Clear(marks, 0, marks.Length);
            Array.Clear(notes, 0, notes.Length);
            RenderSection();
        }

        private void RenderSection()
        {
            screenBack = BackSection;
            PlacementForm test = PlacementLevelChecks.GetForAge((AgeBand)age, band, form);
            if (test == null)
            {
                ui.ShowPracticeFeedback("Chưa mở được đề đánh giá", "Hãy quay lại để mở lại bài đánh giá.",
                    "Quay lại", Render, null, null);
                return;
            }
            switch ((PlacementSection)section)
            {
                case PlacementSection.Listening:
                    ui.ShowPlacementReceptive(band + " · Nghe (1/4)", test.ListeningPrompt,
                        test.ListeningOptions, choice => SubmitChoice(choice, test.ListeningAnswer, test.ListeningOptions,
                            test.AudioScript, "Lời thoại"), BackSection,
                        PlacementLevelChecks.AudioForAge((AgeBand)age, band, form));
                    break;
                case PlacementSection.Speaking:
                    ui.ShowMicrophone(band.ToString(), test.SpeakingPrompt, false, BackSection,
                        assessment: SubmitReview, skipAssessment: Skip, criteria: PlacementRubrics.Find(test.SpeakingPrompt));
                    break;
                case PlacementSection.Reading:
                    ui.ShowPlacementReceptive(band + " · Đọc (3/4)", test.ReadingPrompt,
                        test.ReadingOptions, choice => SubmitChoice(choice, test.ReadingAnswer, test.ReadingOptions,
                            test.ReadingPrompt, "Đoạn đọc"), BackSection);
                    break;
                case PlacementSection.Writing:
                    ui.ShowPlacementWriting(band.ToString(), test.Writing, draft, value => draft = value,
                        SubmitReview, Skip, BackSection, PlacementRubrics.Find(test.Writing.Prompt));
                    break;
            }
        }

        private static PlacementMark Mark(SpokenResult result) => result.Accepted ? PlacementMark.MeetsTask :
            result.Assessed ? PlacementMark.NeedsPractice : PlacementMark.NotAssessed;

        private void Skip()
        {
            notes[section] = null;
            Submit(PlacementMark.NotAssessed);
        }

        private void SubmitChoice(int selected, int correct, string[] options, string source, string title)
        {
            if (selected < 0)
            {
                Skip();
                return;
            }
            notes[section] = selected == correct ? $"Bạn chọn: {options[selected]}\nĐáp án: {options[correct]}\n\n{title}\n{source}" :
                $"Bạn chọn sai · {options[selected]}\nĐáp án: {options[correct]}\n\n{title} dùng để đối chiếu\n{source}";
            Submit(selected == correct ? PlacementMark.MeetsTask : PlacementMark.NeedsPractice);
        }

        private void SubmitReview(SpokenResult result)
        {
            notes[section] = result.Summary + (string.IsNullOrWhiteSpace(result.Transcript)
                ? "" : "\n\n" + (section == (int)PlacementSection.Speaking ? "Lời nhận dạng" : "Bài của bạn") + "\n" + result.Transcript);
            Submit(Mark(result));
        }

        private void Submit(PlacementMark mark)
        {
            marks[section++] = mark;
            if (section < marks.Length)
            {
                RenderSection();
                return;
            }
            bool meetsBand = PlacementLevelChecks.MeetsBand(marks);
            // A failed C2 attempt alone is not evidence of C1. Only carry a band passed in this run.
            EnglishLevel recommended = meetsBand ? band : passedBeforeBand ?? EnglishLevel.A1;
            bool needsLowerTest = !meetsBand && !passedBeforeBand.HasValue && band > EnglishLevel.A1;
            int reading = marks[(int)PlacementSection.Reading] == PlacementMark.MeetsTask ? 2 : 0;
            int writing = marks[(int)PlacementSection.Writing] == PlacementMark.MeetsTask ? 2 : 0;
            int speaking = marks[(int)PlacementSection.Speaking] == PlacementMark.MeetsTask ? 2 : 0;
            bool basics = band == EnglishLevel.A1 && (preferBasics ||
                marks[(int)PlacementSection.Listening] == PlacementMark.NeedsPractice &&
                marks[(int)PlacementSection.Reading] == PlacementMark.NeedsPractice);
            var profile = new PlacementProfile((AgeBand)age, (LearningGoal)goal, speaking, writing, reading,
                recommended, true, band, (PlacementMark[])marks.Clone(), basics);
            Action nextCheck = null;
            if (meetsBand && band < EnglishLevel.C2)
                nextCheck = () =>
                {
                    passedBeforeBand = band;
                    preferBasics = false;
                    BeginBand(band + 1);
                };
            ShowResult(profile, nextCheck, needsLowerTest);
        }

        private void BackSection()
        {
            if (section == 0) Render();
            else
            {
                section--;
                RenderSection();
            }
        }

        private void ShowResult(PlacementProfile profile, Action nextCheck, bool needsLowerTest)
        {
            screenBack = BackToWriting;
            Action editWriting = profile.Marks != null &&
                profile.Marks[(int)PlacementSection.Writing] != PlacementMark.MeetsTask ? BackToWriting : null;
            Action review = Array.Exists(notes, note => !string.IsNullOrEmpty(note)) && profile.Marks != null
                ? () => ui.ShowPlacementReview(profile.TestedBand, notes, () => ShowResult(profile, nextCheck, needsLowerTest),
                    action => screenBack = action, editWriting)
                : null;
            if (needsLowerTest)
            {
                ui.ShowPlacementResult(profile, null, Back, () => BeginBand(band - 1), review,
                    () => BeginBand(EnglishLevel.A1));
                return;
            }
            ui.ShowPlacementResult(profile, () =>
            {
                PlacementSave.Store(profile);
                openMenu();
            }, Back, nextCheck, review);
        }

        private void BackToWriting()
        {
            // Return to the draft even when the previous submission met the band.
            section = (int)PlacementSection.Writing;
            RenderSection();
        }

        public void Back() => screenBack?.Invoke();

        private void BackSetup()
        {
            if (step == 0) returnToMenu?.Invoke();
            else
            {
                step--;
                Render();
            }
        }

        private void Choose(int option)
        {
            if (step == 0)
            {
                age = option;
                if (age == (int)AgeBand.Child && goal == (int)LearningGoal.Work) goal = -1;
            }
            else goal = option;
            step++;
            Render();
        }
    }

    internal static class PlacementSave
    {
        private const string Key = "EnglishAdventure.Placement.v1";

        public static PlacementProfile Load() => LoadFor(LearnerPrefs.Active);

        internal static PlacementProfile LoadFor(int slot)
        {
            string raw = LearnerPrefs.ReadSlot(Key, slot);
            const string basicsSuffix = ":pre-a1";
            bool basics = raw.EndsWith(basicsSuffix, StringComparison.Ordinal);
            if (basics) raw = raw.Substring(0, raw.Length - basicsSuffix.Length);
            string[] fields = raw.Split(':');
            if ((fields.Length != 5 && fields.Length != 7 && fields.Length != 9) ||
                !int.TryParse(fields[0], out int age) || age < 0 || age > (int)AgeBand.PreferNotToSay ||
                !int.TryParse(fields[1], out int goal) || goal < 0 || goal > (int)LearningGoal.Work ||
                !ReadSkill(fields[2], out int vocabulary) || !ReadSkill(fields[3], out int grammar) ||
                !ReadSkill(fields[4], out int reading))
                return null;

            if (fields.Length == 5)
                return basics ? null : new PlacementProfile((AgeBand)age, (LearningGoal)goal, vocabulary, grammar, reading);
            if (!int.TryParse(fields[5], out int level) || level < 0 || level > (int)EnglishLevel.C2 ||
                (fields[6] != "0" && fields[6] != "1") || (basics && level != (int)EnglishLevel.A1))
                return null;
            PlacementMark[] marks = null;
            EnglishLevel band = (EnglishLevel)level;
            if (fields.Length == 9)
            {
                if (!int.TryParse(fields[7], out int tested) || tested < 0 || tested > (int)EnglishLevel.C2 ||
                    fields[8].Length != 4) return null;
                band = (EnglishLevel)tested;
                marks = new PlacementMark[4];
                for (int i = 0; i < marks.Length; i++)
                {
                    int mark = fields[8][i] - '0';
                    if (mark < (int)PlacementMark.NotAssessed || mark > (int)PlacementMark.MeetsTask) return null;
                    marks[i] = (PlacementMark)mark;
                }
            }
            return new PlacementProfile((AgeBand)age, (LearningGoal)goal, vocabulary, grammar, reading,
                (EnglishLevel)level, fields[6] == "1", band, marks, basics);
        }

        public static void Store(PlacementProfile profile)
        {
            string data = FormattableString.Invariant(
                $"{(int)profile.Age}:{(int)profile.Goal}:{profile.Vocabulary}:{profile.Grammar}:{profile.Reading}:{(int)profile.Level}:{(profile.FromCheck ? 1 : 0)}");
            if (profile.Marks != null)
            {
                data += ":" + (int)profile.TestedBand + ":";
                foreach (PlacementMark mark in profile.Marks) data += (int)mark;
            }
            LearnerPrefs.SetString(Key, profile.StartWithBasics ? data + ":pre-a1" : data);
            LearnerPrefs.Save();
        }

        private static bool ReadSkill(string field, out int score) =>
            int.TryParse(field, out score) && score >= 0 && score <= 2;
    }
}
