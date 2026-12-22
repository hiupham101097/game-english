using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    [Serializable]
    internal sealed class StudioLearningContent
    {
        private const string FileName = "StudioLearning.json";
        private const long MaxFileBytes = 4 * 1024 * 1024;
        public int schemaVersion;
        public StudioReading[] questions;
        public StudioPlan[] plans;
        public StudioActivity[] activities;

        internal static StudioLearningContent Load()
        {
            string directory = Application.persistentDataPath;
            if (string.IsNullOrEmpty(directory)) return null;
            try
            {
                using var file = new FileStream(Path.Combine(directory, FileName), FileMode.Open,
                    FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                if (file.Length > MaxFileBytes) throw new ArgumentException("File too large.");
                using var reader = new StreamReader(file);
                var content = JsonUtility.FromJson<StudioLearningContent>(reader.ReadToEnd());
                if (content?.schemaVersion == 1 && content.questions?.Length <= 250 && content.plans?.Length <= 250)
                    return content;
                Debug.LogWarning("Studio learning content uses an invalid format.");
            }
            catch (FileNotFoundException) { }
            catch (DirectoryNotFoundException) { }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException)
            {
                Debug.LogWarning("Studio learning content could not be read: " + error.GetType().Name);
            }
            return null;
        }

        internal StudioReading[] ReadingFor(PlacementProfile profile) => questions
            .Where(item => item != null && item.Match(profile) && item.Valid)
            .ToArray();

        internal StudioPlan PlanFor(PlacementProfile profile) => plans
            .Where(item => item != null && item.Match(profile) && item.Valid)
            .OrderByDescending(item => item.Priority)
            .FirstOrDefault();

        internal static bool Fits(string text, int limit) => !string.IsNullOrWhiteSpace(text) && text.Length <= limit;
    }

    [Serializable]
    internal abstract class StudioLearningEntry
    {
        public string title;
        public string level;
        public string age;
        public string goal;

        // If the number of exact matches ties, prioritize age over the goal.
        internal int Priority => (age == "Any" ? 0 : 2) + (goal == "Any" ? 0 : 1);
        internal bool Match(PlacementProfile profile) => level == profile.Level.ToString() &&
            (age == "Any" || age == profile.Age.ToString()) &&
            (goal == "Any" || goal == profile.Goal.ToString()) &&
            StudioLearningContent.Fits(title, 52);
    }

    [Serializable]
    internal sealed class StudioReading : StudioLearningEntry
    {
        public string passage;
        public string prompt;
        public string[] options;
        public string answer;
        public string hint;
        public string explanation;

        internal bool Valid => StudioLearningContent.Fits(passage, 320) && StudioLearningContent.Fits(prompt, 100) &&
            StudioLearningContent.Fits(hint, 220) && StudioLearningContent.Fits(explanation, 220) &&
            options?.Length == 3 && options.All(option => StudioLearningContent.Fits(option, 60)) &&
            options.Distinct(StringComparer.OrdinalIgnoreCase).Count() == 3 && options.Contains(answer);

        internal PracticeQuestion ToQuestion() => new PracticeQuestion
        {
            prompt = prompt, options = options, answer = answer, hint = hint, explanation = explanation,
        };
    }

    [Serializable]
    internal sealed class StudioPlan : StudioLearningEntry
    {
        public StudioPlanStep[] steps;
        internal bool Valid => steps?.Length >= 1 && steps.Length <= 8 && steps.All(step => step != null && step.Valid);
    }

    [Serializable]
    internal sealed class StudioPlanStep
    {
        public string skill;
        public string instruction;

        internal PracticeSkill Skill => Enum.Parse<PracticeSkill>(skill);
        internal bool Valid => (skill == "Listening" || skill == "Speaking" || skill == "Reading" || skill == "Writing") &&
            StudioLearningContent.Fits(instruction, 140);

        internal string SkillName => Skill switch
        {
            PracticeSkill.Listening => "Nghe",
            PracticeSkill.Speaking => "Nói",
            PracticeSkill.Reading => "Đọc",
            _ => "Viết",
        };
    }
}
