using System;
using System.Linq;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    [Serializable]
    internal sealed class GuidedCourseContent
    {
        public GuidedLesson[] lessons;

        internal static GuidedCourseContent Load()
        {
            var asset = Resources.Load<TextAsset>("GuidedCourse");
            if (asset == null) return null;
            try
            {
                var content = JsonUtility.FromJson<GuidedCourseContent>(asset.text);
                return content?.lessons != null && content.lessons.Length == 18 &&
                    content.lessons.All(item => item != null && item.IsValid()) &&
                    content.lessons.Select(item => (item.age, item.level)).Distinct().Count() == 18 ? content : null;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        internal GuidedLesson Find(DrillSet set) => Array.Find(lessons, item => item.age == set.age && item.level == set.level);
    }

    [Serializable]
    internal sealed class GuidedLesson
    {
        public string age, level, objective, phrase, usage, example, translation, contrast;
        public GuidedTask speaking, writing;

        internal bool IsValid() => Enum.TryParse(level, out EnglishLevel band) && band.ToString() == level &&
            (age == nameof(AgeBand.Child) || age == nameof(AgeBand.Teen) || age == nameof(AgeBand.Adult)) &&
            MiraLessonData.HasText(objective, phrase, usage, example, translation, contrast) &&
            speaking?.IsValid() == true && writing?.IsValid() == true;
    }

    [Serializable]
    internal sealed class GuidedTask
    {
        public string prompt, checklist, model, translation;
        internal bool IsValid() => MiraLessonData.HasText(prompt, checklist, model, translation);
    }
}
