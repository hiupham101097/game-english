using System;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal sealed class DailyReview
    {
        private static readonly int[] Intervals = { 1, 3, 7, 7 };
        private readonly string key;
        private readonly ReviewLesson lesson;
        internal readonly string Level;

        private DailyReview(string level, AgeBand age, ReviewLesson lesson)
        {
            Level = level;
            this.lesson = lesson;
            key = $"EnglishAdventure.DailyReview.v1.{age}.{level}";
        }

        internal static DailyReview For(string level, AgeBand age)
        {
            if (level != "A1" && level != "A2") return null;
            var lessons = Resources.Load<TextAsset>("DailyReview");
            if (lessons == null) return null;
            try
            {
                var bank = JsonUtility.FromJson<ReviewBank>(lessons.text);
                if (bank?.lessons == null) return null;
                string group = age == AgeBand.PreferNotToSay ? nameof(AgeBand.Teen) : age.ToString();
                var selected = Array.Find(bank.lessons, entry => entry != null && entry.age == group && entry.level == level);
                return selected?.cards?.Length >= 2 && selected.forest != null ? new DailyReview(level, age, selected) : null;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        internal string Topic => lesson.topic;
        internal ReviewCard Forest => lesson.forest;
        internal ForestTrailSide Destination => lesson.bridge ? ForestTrailSide.WoodenBridge : ForestTrailSide.StoneArch;
        private static int Today => (DateTime.Today - new DateTime(2020, 1, 1)).Days;
        internal bool Due => IsDue(Load());
        internal bool ForestReady
        {
            get
            {
                var state = Load();
                return state.stage > 0 && !state.forest;
            }
        }

        private static bool IsDue(ReviewState state) => state.day > 0 && state.day <= Today;

        internal string Status
        {
            get
            {
                var state = Load();
                if (state.day == 0) return "Làm phần Điền từ trong Ôn nhanh. Nếu sai, game sẽ hẹn một câu khác cùng mục tiêu.";
                if (IsDue(state)) return "Bài đã đến hạn. Hãy thử tự nhớ trước khi xem đáp án.";
                int days = state.day - Today;
                return $"Câu ôn tiếp theo sau {days} ngày." + (ForestReady ? " Bạn có thể vận dụng ở Rừng ngay." : "");
            }
        }

        internal void ScheduleMistake()
        {
            var state = Load();
            if (IsDue(state) || (state.stage == 0 && state.day > 0)) return;
            state.stage = 0;
            state.day = Today + Intervals[0];
            Save(state);
        }

        internal void Question(FoundationUi ui, Action home)
        {
            var state = Load();
            if (!IsDue(state)) { home(); return; }
            ReviewCard card = lesson.cards[state.variant % lesson.cards.Length];
            ui.ShowDailyReviewCard("Ôn hôm nay · " + Level, card, home, choice =>
            {
                bool correct = choice == card.correct;
                state.stage = correct ? Math.Min(state.stage + 1, Intervals.Length - 1) : 0;
                state.variant = (state.variant + 1) % lesson.cards.Length;
                state.day = Today + (correct ? Intervals[state.stage] : Intervals[0]);
                Save(state);
                ui.ShowLibraryExplanation(correct ? "Đúng · Ôn hôm nay" : "Ôn lại vào ngày mai",
                    card.Feedback(choice) + "\n\n" + Status, "Về lịch ôn", home, null, null);
            });
        }

        internal void CompleteForest()
        {
            var state = Load();
            state.forest = true;
            Save(state);
        }

        private ReviewState Load()
        {
            string raw = LearnerPrefs.GetString(key);
            if (string.IsNullOrEmpty(raw)) return new ReviewState();
            try
            {
                var state = JsonUtility.FromJson<ReviewState>(raw);
                return state != null && state.variant >= 0 && state.stage >= 0 && state.stage < Intervals.Length
                    ? state : new ReviewState();
            }
            catch (ArgumentException)
            {
                return new ReviewState();
            }
        }

        private void Save(ReviewState state)
        {
            LearnerPrefs.SetString(key, JsonUtility.ToJson(state));
            LearnerPrefs.Save();
        }

        [Serializable]
        private sealed class ReviewState
        {
            public int day;
            public int stage;
            public int variant;
            public bool forest;
        }
    }

    [Serializable]
    internal sealed class ReviewBank { public ReviewLesson[] lessons; }

    [Serializable]
    internal sealed class ReviewLesson
    {
        public string age, level, topic;
        public ReviewCard[] cards;
        public ReviewCard forest;
        public bool bridge;
    }

    [Serializable]
    internal sealed class ReviewCard
    {
        public string prompt, model, meaning, note;
        public string[] options;
        public int correct;

        internal string Feedback(int choice) => $"Bạn chọn · {options[choice]}\nMẫu · {model}\nNghĩa · {meaning}\n\n{note}";
    }
}
