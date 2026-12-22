using System;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal sealed class MiraBreakfast
    {
        private readonly FoundationUi ui;
        private readonly MiraBreakfastUnit unit;
        private readonly Action openMira, leave;
        private readonly string key;
        private int index;
        private int correctChecks;
        private bool review;
        private string draft = "";

        internal MiraBreakfast(FoundationUi ui, MiraBreakfastUnit unit, Action openMira, Action leave)
        {
            this.ui = ui;
            this.unit = unit;
            this.openMira = openMira;
            this.leave = leave;
            key = "EnglishAdventure.Unit." + unit.id + "." + unit.version;
            string[] saved = LearnerPrefs.GetString(key).Split(':');
            if (saved.Length == 2)
            {
                if (int.TryParse(saved[0], out int step)) index = Mathf.Clamp(step, 0, unit.activities.Length);
                if (int.TryParse(saved[1], out int correct)) correctChecks = Mathf.Clamp(correct, 0, CheckCount);
            }
        }

        internal bool Finished => index >= unit.ReviewIndex;
        internal bool Started => index > 0;
        private int CheckCount => Array.FindAll(unit.activities, activity => activity.stage == "check").Length;

        internal void Start()
        {
            ui.BeginPlacement();
            Render();
        }

        private void SaveNext()
        {
            index++;
            draft = "";
            LearnerPrefs.SetString(key, FormattableString.Invariant($"{index}:{correctChecks}"));
            LearnerPrefs.Save();
            Render();
        }

        private void Render()
        {
            if (!review && Finished)
            {
                ShowResult();
                return;
            }

            MiraBreakfastActivity task = unit.activities[review ? unit.ReviewIndex : index];
            ui.ShowBreakfastActivity(task, draft, value => draft = value, answer => Submit(task, answer),
                () => ui.ShowMicrophone("A1", task.transcript, true, Render,
                    () => ShowFeedback(task, true, SaveNext)), leave);
        }

        private void Submit(MiraBreakfastActivity task, string answer)
        {
            if (task.mode == "card") { SaveNext(); return; }
            if (task.mode == "repeat") { ShowFeedback(task, true, SaveNext); return; }
            bool correct = task.Accepts(answer);
            if (task.stage == "check")
            {
                if (correct) correctChecks++;
                SaveNext();
                return;
            }

            if (review)
            {
                if (correct)
                {
                    ui.ShowBreakfastFeedback("Ôn đúng rồi", task.explanation, "Về kết quả", () =>
                    {
                        review = false;
                        if (index == unit.ReviewIndex) SaveNext();
                        else ShowResult();
                    }, leave);
                }
                else ui.ShowBreakfastFeedback("Thử lại", PracticeHint(task, answer), "Quay lại bài", Render, leave);
                return;
            }

            ShowFeedback(task, correct, correct ? SaveNext : Render, answer);
        }

        private string PracticeHint(MiraBreakfastActivity task, string answer)
        {
            var corrections = GrammarCoaching.Find(answer);
            return corrections.Count > 0 ? corrections[0].Explain() : task.hint;
        }

        private void ShowFeedback(MiraBreakfastActivity task, bool correct, Action next, string answer = "") =>
            ui.ShowBreakfastFeedback(correct ? "Đã luyện" : "Thử lại",
                correct ? task.explanation : PracticeHint(task, answer),
                correct ? "Tiếp tục" : "Quay lại bài", next, leave);

        private void ShowResult()
        {
            ui.ShowBreakfastResult(correctChecks, CheckCount, index >= unit.activities.Length, () =>
            {
                review = true;
                draft = "";
                Render();
            }, () =>
            {
                review = false;
                openMira();
            }, leave, () => ui.ShowBreakfastFeedback("Đáp án bài kiểm tra",
                string.Join("\n\n", Array.ConvertAll(Array.FindAll(unit.activities, task => task.stage == "check"), task => task.explanation)),
                "Về kết quả", ShowResult, leave));
        }
    }
}
