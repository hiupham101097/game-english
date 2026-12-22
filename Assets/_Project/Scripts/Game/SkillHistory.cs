using System;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    [Serializable]
    internal sealed class SkillHistory
    {
        public int attempts, passed, assisted, start, stage, retry, lastReview;
        // First unassisted result on the exact day. Zero also covers older saves.
        public int day1, day7, day30;
        private static readonly int[] Days = { 1, 7, 30 };
        internal static int Today => (DateTime.Today - new DateTime(2020, 1, 1)).Days;
        internal int Due => retry > 0 ? retry : start > 0 && stage < Days.Length ? start + Days[stage] : 0;

        internal void Apply(int today, bool correct, bool independent)
        {
            if (!independent) { assisted++; return; }
            if (start > 0)
            {
                int result = correct ? 1 : -1;
                switch (today - start)
                {
                    case 1: if (day1 == 0) day1 = result; break;
                    case 7: if (day7 == 0) day7 = result; break;
                    case 30: if (day30 == 0) day30 = result; break;
                }
            }
            attempts++;
            if (correct) passed++;
            bool due = Due > 0 && Due <= today;
            if (!correct)
            {
                retry = today + 1;
                return;
            }
            if (start == 0)
            {
                start = today;
                retry = 0;
            }
            else if (due && lastReview != today)
            {
                retry = 0;
                lastReview = today;
                if (stage < Days.Length && today >= start + Days[stage]) stage++;
            }
        }

        internal string Summary()
        {
            string score = attempts > 0 ? $"Tự làm đúng {passed}/{attempts}" : "Chưa tự làm";
            if (assisted > 0) score += $"  ·  Có hỗ trợ {assisted}";
            string next = Due == 0 ? (stage == Days.Length ? "Đã ôn đủ 3 mốc" : "") :
                Due <= Today ? "Đến hạn ôn" : "Ôn " + new DateTime(2020, 1, 1).AddDays(Due).ToString("dd/MM");
            return score + (next.Length > 0 ? "  ·  " + next : "");
        }

        private static string Key(AgeBand age, string level, PracticeSkill skill) =>
            $"EnglishAdventure.History.v1.{age}.{level}.{skill}";

        internal static SkillHistory Load(AgeBand age, string level, PracticeSkill skill)
        {
            string raw = LearnerPrefs.GetString(Key(age, level, skill));
            if (!string.IsNullOrEmpty(raw))
            {
                try
                {
                    var value = JsonUtility.FromJson<SkillHistory>(raw);
                    if (value != null && value.stage >= 0 && value.stage <= Days.Length &&
                        value.start >= 0 && value.start <= Today + 365 && value.retry >= 0 && value.retry <= Today + 365 &&
                        value.passed >= 0 && value.passed <= value.attempts && value.assisted >= 0) return value;
                }
                catch (ArgumentException) { }
            }
            return new SkillHistory();
        }

        internal static void Record(AgeBand age, string level, PracticeSkill skill, bool correct, bool independent)
        {
            var item = Load(age, level, skill);
            item.Apply(Today, correct, independent);
            LearnerPrefs.SetString(Key(age, level, skill), JsonUtility.ToJson(item));
            LearnerPrefs.Save();
        }
    }
}
