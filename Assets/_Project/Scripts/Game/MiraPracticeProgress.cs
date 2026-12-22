using System;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    [Serializable]
    internal sealed class MiraPracticeProgress
    {
        private const string SaveKey = "EnglishAdventure.Mira.Introduction.v2";
        private const string LegacyKey = "EnglishAdventure.Mira.Introduction.v1";
        private const int AllSkills = 15;
        private const int SkillCount = 4;

        public int completed;
        public int[] attempts = new int[SkillCount];

        public bool Finished => completed == AllSkills;
        public bool HasStarted => completed != 0 || Array.Exists(attempts, count => count > 0);

        public bool IsComplete(PracticeSkill skill) => (completed & (1 << (int)skill)) != 0;

        public void RecordAnswer(PracticeSkill skill, bool correct)
        {
            int index = (int)skill;
            if (attempts[index] < int.MaxValue)
                attempts[index]++;
            if (correct)
                Complete(skill);
        }

        public void Complete(PracticeSkill skill) => completed |= 1 << (int)skill;

        public void Save()
        {
            LearnerPrefs.SetString(SaveKey, JsonUtility.ToJson(this));
            LearnerPrefs.Save();
        }

        public static MiraPracticeProgress Load()
        {
            string json = LearnerPrefs.GetString(SaveKey);
            if (json.Length > 0)
            {
                try
                {
                    var progress = JsonUtility.FromJson<MiraPracticeProgress>(json);
                    if (progress != null && IsValidMask(progress.completed) &&
                        progress.attempts?.Length == SkillCount &&
                        progress.attempts[(int)PracticeSkill.Speaking] == 0 &&
                        Array.TrueForAll(progress.attempts, count => count >= 0))
                        return progress;
                }
                catch (ArgumentException)
                {
                    // Recover the completion mask from the previous save format when possible.
                }
            }

            int legacy = LearnerPrefs.GetInt(LegacyKey);
            return new MiraPracticeProgress { completed = IsValidMask(legacy) ? legacy : 0 };
        }

        private static bool IsValidMask(int mask) => mask >= 0 && mask <= AllSkills;
    }
}
