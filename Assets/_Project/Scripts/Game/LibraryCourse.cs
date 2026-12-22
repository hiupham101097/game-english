using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal enum CourseMode { Match, Read, Dialogue, Edit, Listen, Dictation, Translate, Repeat, GuidedSpeak, GuidedWrite }

    internal sealed class LibraryCourse
    {
        internal static readonly string[] Modes = { "Ghép nghĩa", "Đọc tìm ý", "Đáp lời hội thoại", "Sửa câu",
            "Nghe chọn ý", "Nghe chép chính tả", "Dịch Việt–Anh", "Nghe và nói lại" };
        internal static readonly string[] Tracks = { "Từ vựng và đọc", "Nghe và nói", "Hội thoại và viết", "Luyện tổng hợp" };
        private static readonly CourseMode[][] TrackSteps =
        {
            new[] { CourseMode.Match, CourseMode.Read },
            new[] { CourseMode.Listen, CourseMode.Dictation, CourseMode.Repeat },
            new[] { CourseMode.Dialogue, CourseMode.Edit, CourseMode.Translate },
            new[] { CourseMode.Match, CourseMode.Listen, CourseMode.Dialogue, CourseMode.Read,
                CourseMode.Dictation, CourseMode.Edit, CourseMode.Repeat, CourseMode.Translate },
        };

        private const int Mask = (1 << 8) - 1;
        private const int PendingShift = 8;
        private static readonly CourseMode[] GuidedSteps = { CourseMode.Listen, CourseMode.Read, CourseMode.GuidedSpeak, CourseMode.GuidedWrite };
        internal static readonly string[] SkillNames = { "Nghe", "Đọc", "Nói", "Viết" };
        private readonly FoundationUi ui;
        private readonly DrillSet set;
        private readonly Action exit;
        private readonly string progressKey;
        private readonly AgeBand age;
        private bool answered;
        private readonly GuidedLesson guidedLesson;
        private readonly HashSet<int> paired = new HashSet<int>();
        private Action back;
        private CourseMode[] steps;
        private int position;
        private int selected = -1;
        private int pairOffset;
        private bool hint;
        private bool matchMistake;
        private string pairFeedback = "";
        private string draft = "";
        private bool guided;
        private int guidedCorrect, guidedSubmitted;

        internal LibraryCourse(FoundationUi ui, DrillSet set, AgeBand age, Action exit, GuidedLesson guidedLesson)
        {
            this.ui = ui;
            this.age = age;
            this.set = set;
            this.exit = exit;
            this.guidedLesson = guidedLesson;
            progressKey = $"EnglishAdventure.Library.Course.v1.{age}.{set.level}";
        }

        private CourseMode Mode => steps[position];
        private DrillItem Item => set.items[(int)Mode];
        private int Completed => LearnerPrefs.GetInt(progressKey) & Mask;
        private int Pending => (LearnerPrefs.GetInt(progressKey) >> PendingShift) & Mask;

        internal static bool UsesChoices(CourseMode mode) => mode == CourseMode.Read || mode == CourseMode.Dialogue ||
            mode == CourseMode.Edit || mode == CourseMode.Listen;

        internal void Back() => back?.Invoke();

        internal void ShowMenu()
        {
            back = exit;
            ui.ShowLibraryCourseMenu(set.level, Count(Completed), Modes.Length, Count(Pending),
                index => Start(TrackSteps[index]), ReviewPending, exit,
                guidedLesson == null ? null : ShowGuidedIntro);
        }

        internal void ShowGuidedIntro()
        {
            back = ShowMenu;
            int focus = LearnerPrefs.GetInt(progressKey + ".focus", -1);
            bool validFocus = focus >= 0 && focus < GuidedSteps.Length;
            ui.ShowGuidedIntro(set, guidedLesson, validFocus ? SkillNames[focus] : null,
                () => Start(GuidedSteps, true), validFocus ? () => Start(new[] { GuidedSteps[focus] }, true) : null, ShowMenu);
        }

        internal void PracticeFocus(int index) => Start(new[] { GuidedSteps[index] }, true);

        private void ReviewPending()
        {
            int due = Pending;
            CourseMode[] review = TrackSteps[3].Where(mode => (due & Bit(mode)) != 0).ToArray();
            if (review.Length > 0) Start(review);
        }

        private void Start(CourseMode[] selectedSteps, bool guided = false)
        {
            this.guided = guided;
            guidedCorrect = guidedSubmitted = 0;
            steps = selectedSteps;
            position = 0;
            ResetInput();
            ShowStep();
        }

        private void ShowStep()
        {
            back = ShowMenu;
            string activity = guided ? SkillNames[GuidedSkill] : Modes[(int)Mode];
            string title = $"{set.level} · {activity} · {position + 1}/{steps.Length}";
            if (Mode == CourseMode.GuidedSpeak || Mode == CourseMode.GuidedWrite)
            {
                bool speaking = Mode == CourseMode.GuidedSpeak;
                GuidedTask task = speaking ? guidedLesson.speaking : guidedLesson.writing;
                ui.ShowGuidedTask(title, task, speaking, draft, value => draft = value,
                    speaking ? OpenGuidedMicrophone : () => ReviewGuidedResponse(task, draft), Advance, ShowMenu);
                return;
            }
            ui.ShowLibraryCourseStep(title, Item, Mode, hint, draft, paired, selected, pairOffset, pairFeedback, index =>
            {
                if (Mode == CourseMode.Match)
                {
                    selected = index;
                    pairFeedback = "";
                    ShowStep();
                }
                else Submit(Item.choices[index]);
            }, PairWith, value => draft = value, () => Submit(draft), () =>
            {
                hint = !hint;
                ShowStep();
            }, OpenMicrophone, Skip, ShowMenu);
        }

        private void PairWith(int index)
        {
            if (selected < 0 || paired.Contains(index)) return;
            if (selected != index)
            {
                pairFeedback = $"“{Item.tiles[selected]}” không khớp với “{Item.matches[index]}”. Thử nghĩa khác.";
                matchMistake = true;
                Record(false);
                ShowStep();
                return;
            }
            paired.Add(index);
            pairFeedback = $"Đúng · {Item.tiles[index]} = {Item.matches[index]}";
            selected = -1;
            if (paired.Count != Item.tiles.Length)
            {
                ShowStep();
                return;
            }
            Record(!matchMistake);
            ShowResult("Đã ghép đủ cặp", string.Join("\n", Item.tiles.Select((text, i) => $"{text} · {Item.matches[i]}"))
                + "\n\n" + Item.note, MatchAgain);
        }

        private void MatchAgain()
        {
            ResetInput();
            ShowStep();
        }

        private void Submit(string answer)
        {
            if (string.IsNullOrWhiteSpace(answer)) return;
            bool correct = Item.Matches(answer);
            if (!answered && !correct && (Mode == CourseMode.Listen || Mode == CourseMode.Read))
                new SkillReview(age, set.level, Mode == CourseMode.Listen ? PracticeSkill.Listening : PracticeSkill.Reading)
                    .Mistake(true);
            answered = true;
            bool openTranslation = Mode == CourseMode.Translate;
            bool unverified = openTranslation && !correct && !Item.KnownError(answer);
            if (openTranslation && !correct && !unverified)
                OpenAnswerReview.Schedule(age, set.level, OpenAnswerReview.TranslateToEnglish);
            // A different translation is worth reviewing, but cannot revoke a previous success.
            if (!unverified || (Completed & Bit(Mode)) == 0) Record(correct);
            if (guided) SetGuidedCorrect(correct);
            string title = correct ? "Đúng" : Mode == CourseMode.Translate ? "Đối chiếu bản dịch" : "Thử lại câu này";
            string body = $"Bạn trả lời · {answer.Trim()}\nMẫu · {Item.model}\nNghĩa · {Item.meaning}\n\n{Item.note}";
            if (!correct && !openTranslation)
                body = (UsesChoices(Mode) ? $"Bạn chọn sai · {answer.Trim()}\nĐáp án · {Item.model}" :
                    AnswerFeedback.Compare(answer,Item.model,"")) + $"\nNghĩa · {Item.meaning}\n\n{Item.note}";
            if (UsesChoices(Mode))
                body += "\n\n" + string.Join("\n", Item.choices.Select((choice, i) => $"{choice}\n{Item.choiceNotes[i]}"));
            if (Mode == CourseMode.Listen) body += "\n\nLời nghe · " + Item.passage;
            if (openTranslation)
            {
                if (!correct && !unverified) title = "Chỗ cần sửa";
                body = Item.ExplainOpenAnswer(answer, correct);
            }
            ShowResult(title, body, ShowStep);
        }

        private void OpenGuidedMicrophone()
        {
            back = ShowStep;
            GuidedTask task = guidedLesson.speaking;
            ui.ShowMicrophone(set.level, task.prompt, false, ShowStep, skipAssessment: Advance,
                heading: set.level + " · Nói theo tình huống",
                recorded: result => ReviewGuidedResponse(task, result.Transcript));
        }

        internal static bool HasGuidedResponse(string response) =>
            !string.IsNullOrWhiteSpace(response) && response.Any(c => c is >= 'a' and <= 'z' or >= 'A' and <= 'Z');

        private void ReviewGuidedResponse(GuidedTask task, string response)
        {
            if (!HasGuidedResponse(response))
            {
                ShowResult("Chưa có câu trả lời", "Hãy thử lại bằng một câu tiếng Anh.", ShowStep);
                return;
            }
            guidedSubmitted |= 1 << GuidedSkill;
            string label = Mode == CourseMode.GuidedSpeak ? "Lời nhận dạng" : "Bài của bạn";
            ShowResult("Tự đối chiếu " + SkillNames[GuidedSkill].ToLowerInvariant(),
                $"{label} · {response.Trim()}\n\nTự kiểm · {task.checklist}\n\nMẫu · {task.model}\nNghĩa · {task.translation}", ShowStep);
        }

        private void SetGuidedCorrect(bool present)
        {
            int bit = 1 << GuidedSkill;
            guidedCorrect = present ? guidedCorrect | bit : guidedCorrect & ~bit;
        }

        private int GuidedSkill => Array.IndexOf(GuidedSteps, Mode);

        private void OpenMicrophone()
        {
            back = ShowStep;
            ui.ShowMicrophone(set.level, Item.model, true, ShowStep, assessment: result =>
            {
                Record(result.Accepted);
                ShowResult(result.Heading, $"{result.Summary}\n\nLời nhận dạng · {result.Transcript}\n" +
                    $"Câu mẫu · {Item.model}\nNghĩa · {Item.meaning}\n{Item.note}", OpenMicrophone);
            }, skipAssessment: Skip, heading: set.level + " · Nói lại câu mẫu");
        }

        private void Skip()
        {
            Record(false);
            if (guided) SetGuidedCorrect(false);
            Advance();
        }

        private void ShowResult(string title, string body, Action retry)
        {
            back = ShowStep;
            ui.ShowLibraryExplanation(title, body, position + 1 < steps.Length ? "Câu tiếp" : "Tổng kết", Advance,
                "Luyện lại", retry, ShowMenu, "Về các chặng");
        }

        private void Advance()
        {
            if (++position < steps.Length)
            {
                ResetInput();
                ShowStep();
                return;
            }
            back = ShowMenu;
            if (guided)
            {
                int practiced = steps.Aggregate(0, (mask, mode) => mask | (1 << Array.IndexOf(GuidedSteps, mode)));
                ui.ShowGuidedSummary(guidedCorrect, guidedSubmitted, practiced, skill =>
                {
                    LearnerPrefs.SetInt(progressKey + ".focus", skill);
                    LearnerPrefs.Save();
                    ShowGuidedIntro();
                }, ShowMenu);
                return;
            }
            ui.ShowLibraryCourseSummary(steps.Length, Count(Pending), ShowMenu, ReviewPending);
        }

        private void Record(bool passed)
        {
            int bit = Bit(Mode);
            int completed = passed ? Completed | bit : Completed & ~bit;
            int pending = passed ? Pending & ~bit : Pending | bit;
            LearnerPrefs.SetInt(progressKey, completed | (pending << PendingShift));
            LearnerPrefs.Save();
        }

        private void ResetInput()
        {
            answered = false;
            hint = false;
            draft = "";
            paired.Clear();
            pairOffset = UnityEngine.Random.Range(1, 3);
            selected = -1;
            pairFeedback = "";
            matchMistake = false;
        }

        private static int Bit(CourseMode mode) => 1 << (int)mode;
        private static int Count(int mask) => Enumerable.Range(0, Modes.Length).Count(index => (mask & (1 << index)) != 0);
    }
}
