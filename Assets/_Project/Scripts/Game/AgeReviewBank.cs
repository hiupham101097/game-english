using System;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    [Serializable]
    internal sealed class AgeReviewBank
    {
        public AgeReviewLesson[] lessons;

        internal static AgeReviewBank Load()
        {
            var asset = Resources.Load<TextAsset>("AgeReview");
            if (asset == null) return null;
            try { return JsonUtility.FromJson<AgeReviewBank>(asset.text); }
            catch (ArgumentException) { return null; }
        }

        internal AgeReviewLesson Find(AgeBand age, string level, PracticeSkill skill)
        {
            if (lessons == null) return null;
            string group = age == AgeBand.PreferNotToSay ? nameof(AgeBand.Teen) : age.ToString();
            var lesson = Array.Find(lessons, item => item != null && item.age == group && item.level == level);
            if (lesson == null) return null;
            bool listen = skill == PracticeSkill.Listening;
            var question = listen ? lesson.listening : lesson.reading;
            if (question == null || !MiraLessonData.HasText(question.prompt) ||
                !MiraLessonData.HasAnswer(question.options, question.answer) ||
                question.optionNotes?.Length != 3 || !MiraLessonData.HasText(question.optionNotes)) return null;
            if (listen)
                return MiraLessonData.HasText(question.audio, question.transcript) &&
                    Resources.Load<AudioClip>("LearningAudio/" + question.audio) != null ? lesson : null;
            return string.IsNullOrWhiteSpace(lesson.passage) ? null : lesson;
        }
    }

    [Serializable]
    internal sealed class AgeReviewLesson
    {
        public string age, level, passage;
        public PracticeQuestion listening, reading;
    }
}
