using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    [Serializable]
    internal sealed class MiraBreakfastUnit
    {
        public string id, title, reviewStatus;
        public int version;
        public MiraBreakfastActivity[] activities;

        internal int ReviewIndex => Array.FindIndex(activities, activity => activity.stage == "review");

        internal static MiraBreakfastUnit Load()
        {
            TextAsset asset = Resources.Load<TextAsset>("MiraBreakfast");
            if (asset == null) return null;
            try
            {
                var unit = JsonUtility.FromJson<MiraBreakfastUnit>(asset.text);
                return unit != null && unit.IsValid() ? unit : null;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        private bool IsValid()
        {
            if (!MiraLessonData.HasText(id, title, reviewStatus) || version < 1 || activities == null || activities.Length < 5)
                return false;

            var ids = new HashSet<string>(StringComparer.Ordinal);
            string[] stages = { "learn", "practice", "apply", "check", "review" };
            int previousStage = -1;
            foreach (MiraBreakfastActivity activity in activities)
            {
                if (activity == null || !activity.IsValid() || !ids.Add(activity.id)) return false;
                int phase = Array.IndexOf(stages, activity.stage);
                if (phase < 0 || phase < previousStage || phase > previousStage + 1) return false;
                previousStage = phase;
            }
            return previousStage == stages.Length - 1 && ReviewIndex == activities.Length - 1;
        }
    }

    [Serializable]
    internal sealed class MiraBreakfastActivity
    {
        public string id, stage, mode, level, objectiveId, objective, prompt, audio, transcript, hint, explanation;
        public string[] options, answers;

        internal bool IsValid()
        {
            if (!MiraLessonData.HasText(id, objectiveId, objective, prompt) || (level != "Pre-A1" && level != "A1"))
                return false;
            if (!string.IsNullOrWhiteSpace(audio) &&
                (!MiraLessonData.HasText(transcript) || Resources.Load<AudioClip>("LearningAudio/" + audio) == null))
                return false;
            if (stage == "check" && mode != "choice" && mode != "text")
                return false;
            return mode switch
            {
                "card" => stage == "learn",
                "repeat" => MiraLessonData.HasText(audio, transcript, explanation),
                "choice" => answers?.Length == 1 && MiraLessonData.HasAnswer(options, answers[0]) &&
                    MiraLessonData.HasText(explanation),
                "text" => answers?.Length > 0 && MiraLessonData.HasText(answers) && MiraLessonData.HasText(explanation),
                _ => false,
            };
        }

        internal bool Accepts(string answer) =>
            answers.Any(expected => Normalize(expected) == Normalize(answer));

        private static string Normalize(string value) =>
            Regex.Replace((value ?? "").Trim().TrimEnd('.', '!', '?'), @"[\s,]+", " ").Trim().ToLowerInvariant();
    }
}
