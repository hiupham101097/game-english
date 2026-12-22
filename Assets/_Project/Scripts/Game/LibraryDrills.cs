using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal sealed class LibraryDrills
    {
        internal static readonly string[] Modes = { "Chọn câu", "Xếp câu", "Điền từ", "Tự dịch", "Viết lại câu" };
        private readonly FoundationUi ui;
        private readonly Action exit;
        private readonly DrillSet set;
        private readonly DailyReview daily;
        private readonly AgeBand age;
        private readonly List<int> review = new List<int>();
        private readonly List<int> tiles = new List<int>();
        private int[] steps = AllSteps();
        private int position;
        private string draft = "";
        private bool hint;
        private const int AnswerLength = 240;

        internal LibraryDrills(FoundationUi ui, DrillSet set, Action exit, DailyReview daily, AgeBand age)
        {
            this.ui = ui;
            this.set = set;
            this.exit = exit;
            this.daily = daily;
            this.age = age;
        }

        internal void Back() => exit();

        internal void Show()
        {
            int mode = steps[position];
            DrillItem item = set.items[mode];
            ui.ShowLibraryDrill(set, item, mode, position + 1, steps.Length, hint, draft, tiles, index =>
            {
                if (mode == 0) Submit(item.choices[index]);
                else
                {
                    tiles.Add(index);
                    Show();
                }
            }, () =>
            {
                if (tiles.Count > 0) tiles.RemoveAt(tiles.Count - 1);
                Show();
            }, value => draft = value, () => Submit(mode == 1
                ? string.Join(" ", tiles.Select(index => item.tiles[index])) : draft), () =>
            {
                hint = !hint;
                Show();
            }, exit, AnswerLength);
        }

        private void Submit(string response)
        {
            if (string.IsNullOrWhiteSpace(response)) return;
            int mode = steps[position];
            DrillItem item = set.items[mode];
            bool matches = item.Matches(response);
            if (mode >= 3 && !matches && item.KnownError(response))
                OpenAnswerReview.Schedule(age, set.level, mode);
            if (mode == 2 && !matches) daily?.ScheduleMistake();
            if (matches) review.Remove(mode);
            else if (!review.Contains(mode)) review.Add(mode);
            ui.ShowLibraryDrillResult(item, mode, response.Trim(), matches, Show, Advance, exit);
        }

        private void Advance()
        {
            if (++position < steps.Length)
            {
                ResetInput();
                Show();
                return;
            }
            ui.ShowLibraryDrillSummary(review.Count, review.Count == 0 ? null : () => Start(review.ToArray()),
                () => Start(AllSteps()), exit);
        }

        private static int[] AllSteps() => Enumerable.Range(0, Modes.Length).ToArray();

        private void Start(int[] selected)
        {
            steps = selected;
            position = 0;
            ResetInput();
            Show();
        }

        private void ResetInput()
        {
            draft = "";
            hint = false;
            tiles.Clear();
        }
    }

    // One item per age, level and direction. No draft or recording is stored here.
    [Serializable]
    internal sealed class OpenAnswerReview
    {
        public int day, streak;
        [NonSerialized] private string key;
        [NonSerialized] internal int Mode;
        internal const int TranslateToEnglish = (int)CourseMode.Translate;
        private static int Today => (DateTime.Today - new DateTime(2020, 1, 1)).Days;
        internal bool Due => day > 0 && day <= Today;
        internal string Label => Mode == 3 ? "Dịch Anh–Việt" : Mode == 4 ? "Viết lại câu" : "Dịch Việt–Anh";
        internal string Status => Label + (Due ? " đến hạn" : $" sau {day - Today} ngày");

        internal static OpenAnswerReview Load(AgeBand age, string level, int mode)
        {
            string key = $"EnglishAdventure.OpenReview.v1.{age}.{level}.{mode}";
            OpenAnswerReview review = null;
            if (LearnerPrefs.HasKey(key))
            {
                try { review = JsonUtility.FromJson<OpenAnswerReview>(LearnerPrefs.GetString(key)); }
                catch (ArgumentException) { }
            }
            if (review == null || review.day < 1 || review.day > Today + 7 || review.streak < 0 || review.streak > 2)
                review = new OpenAnswerReview();
            review.key = key;
            review.Mode = mode;
            return review;
        }

        internal static void Schedule(AgeBand age, string level, int mode)
        {
            var review = Load(age, level, mode);
            review.streak = 0;
            if (!review.Due) review.day = Today + 1;
            review.Save();
        }

        private void Save()
        {
            LearnerPrefs.SetString(key, JsonUtility.ToJson(this));
            LearnerPrefs.Save();
        }

        internal void Practice(FoundationUi ui, DrillSet set, Action home)
        {
            var item = set.items[Mode];
            bool hint = false, assisted = false;
            string draft = "";
            void Show() => ui.ShowLibraryDrill(set, item, Mode == 3 ? 3 : 4, 1, 1, hint, draft,
                null, null, null, value => draft = value, Submit,
                () => { hint = !hint; assisted = true; Show(); }, home, 240, Label);
            void Submit()
            {
                if (string.IsNullOrWhiteSpace(draft)) return;
                bool match = item.Matches(draft);
                bool error = !match && item.KnownError(draft);
                if (Due && (match || error))
                {
                    streak = match && !assisted ? Math.Min(2, streak + 1) : 0;
                    day = Today + (streak == 0 ? 1 : streak == 1 ? 3 : 7);
                    Save();
                }
                assisted = true;
                ui.ShowLibraryExplanation(match ? "Đúng" : error ? "Chỗ cần sửa" : "Đối chiếu với mẫu",
                    item.ExplainOpenAnswer(draft, match) + "\n\n" + Status,
                    "Về lịch ôn", home, "Làm lại", Show);
            }
            Show();
        }
    }

    [Serializable]
    internal sealed class DrillBank
    {
        public DrillSet[] sets;

        internal static DrillBank Load(string resource = "LibraryDrills", bool course = false)
        {
            var asset = Resources.Load<TextAsset>(resource);
            if (asset == null) return null;
            try
            {
                var bank = JsonUtility.FromJson<DrillBank>(asset.text);
                return bank?.sets != null && bank.sets.Length == 18 && bank.sets.All(item => item != null && item.IsValid(course)) &&
                    bank.sets.Select(item => (item.level, item.age)).Distinct().Count() == 18 ? bank : null;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        internal DrillSet For(string level, AgeBand age)
        {
            string group = age == AgeBand.PreferNotToSay ? nameof(AgeBand.Teen) : age.ToString();
            return sets.FirstOrDefault(item => item.level == level && item.age == group);
        }
    }

    [Serializable]
    internal sealed class DrillSet
    {
        public string level;
        public string age;
        public string scene;
        public string image;
        public DrillItem[] items;

        internal bool IsValid(bool course) => Enum.TryParse(level, out EnglishLevel band) && band.ToString() == level &&
            (age == nameof(AgeBand.Child) || age == nameof(AgeBand.Teen) || age == nameof(AgeBand.Adult)) &&
            MiraLessonData.HasText(scene, image) && items != null &&
            items.Length == (course ? LibraryCourse.Modes.Length : LibraryDrills.Modes.Length) &&
            items.Select((item, index) => item != null && (course ? item.IsCourseValid((CourseMode)index) : item.IsValid(index)))
                .All(valid => valid);
    }

    [Serializable]
    internal sealed class AnswerContrast
    {
        public string example, original, replacement, reason;
    }

    [Serializable]
    internal sealed class DrillItem
    {
        public string illustration;
        public string prompt;
        public string hint;
        public string[] accepted;
        public string model;
        public string meaning;
        public string note;
        public string[] choices;
        public string[] choiceNotes;
        public string[] tiles;
        public string[] matches;
        public string audio;
        public string passage;
        public AnswerContrast contrast;

        internal bool IsValid(int mode) => MiraLessonData.HasText(prompt, hint, model, meaning, note) &&
            accepted != null && accepted.Length > 0 && MiraLessonData.HasText(accepted) &&
            (mode != 0 || (choices?.Length == 3 && choiceNotes?.Length == 3 && MiraLessonData.HasText(choices) &&
                MiraLessonData.HasText(choiceNotes) && choices.Count(Matches) == 1)) &&
            (mode != 1 || (tiles?.Length == 4 && MiraLessonData.HasText(tiles)));

        internal bool Matches(string response)
        {
            string value = AnswerKey(response);
            return accepted.Any(answer => AnswerKey(answer) == value);
        }

        // Keep dictation, cloze, tile and multiple-choice scoring strict.
        private string AnswerKey(string text)
        {
            string key = Normalize(text);
            if (string.IsNullOrEmpty(contrast?.example)) return key;
            return Regex.Replace(key, @"\b(?:i'm|i've|i'll|we'll|can't|couldn't|don't|it's)\b", m => m.Value switch
            {
                "i'm" => "i am", "i've" => "i have", "i'll" => "i will", "we'll" => "we will",
                "can't" => "cannot", "couldn't" => "could not", "don't" => "do not", "it's" => "it is",
                _ => m.Value,
            });
        }

        internal bool KnownError(string response) => !string.IsNullOrEmpty(contrast?.example) &&
            AnswerKey(response) == AnswerKey(contrast.example);

        internal string ExplainOpenAnswer(string response, bool acceptedAnswer)
        {
            string feedback = "";
            if (!acceptedAnswer)
            {
                feedback = KnownError(response)
                    ? $"“{contrast.original}” → “{contrast.replacement}”\n{contrast.reason}\n\n"
                    : "Chưa xác định được cách diễn đạt này. Hãy kiểm tra nghĩa và cấu trúc với các ví dụ dưới đây.\n\n";
            }
            string alternative = accepted.FirstOrDefault(a => AnswerKey(a) != AnswerKey(accepted[0]) &&
                AnswerKey(a) != AnswerKey(response));
            string explanation = note.Split('\n')[0];
            if (alternative != null) explanation += "\n\nCách diễn đạt khác · " + alternative;
            return $"Bạn trả lời · {response.Trim()}\n\n{feedback}Mẫu · {model}\nNghĩa · {meaning}\n\n{explanation}";
        }

        internal bool IsCourseValid(CourseMode mode)
        {
            if (!IsValid(LibraryCourse.UsesChoices(mode) ? 0 : -1)) return false;
            return mode switch
            {
                CourseMode.Match => UniqueSet(tiles) && UniqueSet(matches),
                CourseMode.Read => MiraLessonData.HasText(passage),
                CourseMode.Listen => MiraLessonData.HasText(audio, passage),
                CourseMode.Dictation or CourseMode.Repeat => MiraLessonData.HasText(audio),
                _ => true,
            };
        }

        private static bool UniqueSet(string[] values) => values?.Length == 3 && MiraLessonData.HasText(values) &&
            values.Select(Normalize).Distinct().Count() == 3;

        private static string Normalize(string value) => Regex.Replace(
            value.Normalize(NormalizationForm.FormC).ToLowerInvariant().Replace('’', '\''),
            @"[^\p{L}\p{M}\p{N}']+", " ").Trim();
    }
}
