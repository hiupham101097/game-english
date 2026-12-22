using System;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    // A skill review measures first attempts on a different text, never CEFR mastery.
    internal sealed class SkillReview
    {
        [Serializable]
        private sealed class State
        {
            public int day, streak;
            // Zero preserves the next library question in saves made before age-specific reviews.
            public int rotation;
            public bool continuation, assisted;
        }

        private readonly string key;
        private readonly State state;
        internal readonly PracticeSkill Skill;
        private static int Today => (DateTime.Today - new DateTime(2020, 1, 1)).Days;
        internal int Day => state.day;
        internal bool Due => Day > 0 && Day <= Today;
        internal bool AgeTurn => state.rotation == 1;
        internal bool Continuation => state.continuation;
        internal string Name => Skill == PracticeSkill.Listening ? "Nghe" : "Đọc";
        internal string Reason => state.assisted ? "Hãy nghe trước khi chọn và thử ẩn lời thoại." :
            state.streak == 0 ? "Lần trước bạn chọn sai. Thử một bài khác." :
            "Lần ôn trước bạn làm đúng. Thử lại sau một khoảng nghỉ.";

        internal SkillReview(AgeBand age, string level, PracticeSkill skill)
        {
            Skill = skill;
            key = $"EnglishAdventure.SkillReview.v1.{age}.{level}.{skill}";
            string raw = LearnerPrefs.GetString(key);
            if (!string.IsNullOrEmpty(raw))
            {
                try { state = JsonUtility.FromJson<State>(raw); }
                catch (ArgumentException) { }
            }
            if (state == null || state.day < 1 || state.day > Today + 7 || state.streak < 0 || state.streak > 2)
                state = new State();
        }

        internal string Schedule => Day == 0 ? "" : Name + (Due ? " đến hạn" : $" sau {Day - Today} ngày");

        internal void Mistake(bool nextContinuation, bool fromAgeReview = false)
        {
            if (fromAgeReview) state.rotation = 2;
            else if (state.rotation != 2) state.rotation = 1;
            state.assisted = false;
            state.continuation = nextContinuation;
            state.streak = 0;
            if (!Due) state.day = Today + 1;
            Save();
        }

        internal void Answer(bool correct, bool independent, bool usedAgeQuestion)
        {
            if (!Due) return;
            if (usedAgeQuestion) state.rotation = 2;
            else
            {
                state.continuation = !state.continuation;
                state.rotation = state.rotation == 2 ? 3 : 1;
            }
            state.assisted = correct && !independent;
            if (!correct) state.streak = 0;
            else if (independent) state.streak = Math.Min(2, state.streak + 1);
            state.day = Today + (!correct || !independent ? 1 : state.streak == 1 ? 3 : 7);
            Save();
        }

        private void Save()
        {
            LearnerPrefs.SetString(key, JsonUtility.ToJson(state));
            LearnerPrefs.Save();
        }
    }
}
