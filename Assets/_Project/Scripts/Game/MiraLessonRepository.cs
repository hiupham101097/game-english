using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal interface IMiraLessonRepository
    {
        MiraLessonData Load();
    }

    internal sealed class OfflineMiraLessonRepository : IMiraLessonRepository
    {
        public MiraLessonData Load()
        {
            TextAsset source = Resources.Load<TextAsset>("MiraDailyLife");
            if (source == null)
            {
                Debug.LogWarning("The offline Mira lesson is missing.");
                return null;
            }

            try
            {
                var lesson = JsonUtility.FromJson<MiraLessonData>(source.text);
                if (lesson != null && lesson.Prepare())
                    return lesson;
            }
            catch (ArgumentException)
            {
                // Invalid JSON uses the same unavailable state as an invalid lesson.
            }

            Debug.LogWarning("The offline Mira lesson has invalid content.");
            return null;
        }
    }

    [Serializable]
    internal sealed class MiraLessonData
    {
        public string topic;
        public VocabularyEntry[] vocabulary;
        public PracticeQuestion listening;
        public SpeakingPractice speaking;
        public PracticeQuestion reading;
        public WritingPractice writing;
        public WordMatchQuestion[] wordMatch;

        public WordMatchCard[] WordMatchCards { get; private set; }

        public bool Prepare()
        {
            if (string.IsNullOrWhiteSpace(topic) || vocabulary == null || vocabulary.Length < 8 || vocabulary.Length > 12 ||
                wordMatch == null || wordMatch.Length < 3 || wordMatch.Length > 5 ||
                listening == null || !listening.IsValid() || !HasText(listening.audio, listening.transcript) ||
                reading == null || !reading.IsValid() ||
                speaking == null || !HasText(speaking.prompt, speaking.model, speaking.audio, speaking.feedback) ||
                writing == null || !writing.IsValid())
                return false;

            var vocabularyById = new Dictionary<string, VocabularyEntry>(StringComparer.Ordinal);
            foreach (VocabularyEntry entry in vocabulary)
            {
                if (entry == null || !HasText(entry.id, entry.term, entry.meaning, entry.example, entry.translation) ||
                    !vocabularyById.TryAdd(entry.id, entry))
                    return false;
            }

            var cards = new WordMatchCard[wordMatch.Length];
            var matchedIds = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < cards.Length; i++)
            {
                WordMatchQuestion question = wordMatch[i];
                if (question == null || !HasText(question.vocabularyId, question.hint) ||
                    !matchedIds.Add(question.vocabularyId) ||
                    !vocabularyById.TryGetValue(question.vocabularyId, out VocabularyEntry entry) ||
                    !HasAnswer(question.options, entry.meaning))
                    return false;

                cards[i] = new WordMatchCard(entry, question);
            }

            WordMatchCards = cards;
            return true;
        }

        internal static bool HasText(params string[] values) =>
            values.All(value => !string.IsNullOrWhiteSpace(value));

        internal static bool HasAnswer(string[] options, string answer) =>
            options?.Length == 3 && HasText(options) && options.Distinct(StringComparer.Ordinal).Count() == 3 &&
            options.Contains(answer, StringComparer.Ordinal);
    }

    [Serializable]
    internal sealed class VocabularyEntry
    {
        public string id;
        public string term;
        public string meaning;
        public string example;
        public string translation;
    }

    [Serializable]
    internal sealed class PracticeQuestion
    {
        public string prompt;
        public string[] options;
        public string answer;
        public string hint;
        public string explanation;
        public string[] optionNotes;
        public string audio;
        public string transcript;

        public bool IsValid() => MiraLessonData.HasText(prompt, hint, explanation) && MiraLessonData.HasAnswer(options, answer);
    }

    [Serializable]
    internal sealed class SpeakingPractice
    {
        public string prompt;
        public string model;
        public string audio;
        public string feedback;
    }

    [Serializable]
    internal sealed class WritingPractice
    {
        public string prompt;
        public string[] words;
        public string answer;
        public string hint;
        public string explanation;

        public bool IsValid() =>
            MiraLessonData.HasText(prompt, answer, hint, explanation) && words?.Length == 5 &&
            MiraLessonData.HasText(words) &&
            words.OrderBy(word => word, StringComparer.Ordinal)
                .SequenceEqual(answer.Split(' ').OrderBy(word => word, StringComparer.Ordinal));
    }

    [Serializable]
    internal sealed class WordMatchQuestion
    {
        public string vocabularyId;
        public string[] options;
        public string hint;
    }

    internal sealed class WordMatchCard
    {
        public readonly VocabularyEntry Entry;
        public readonly string[] Options;
        public readonly int CorrectOption;
        public readonly string Hint;

        public WordMatchCard(VocabularyEntry entry, WordMatchQuestion question)
        {
            Entry = entry;
            Options = question.options;
            CorrectOption = Array.IndexOf(Options, entry.meaning);
            Hint = question.hint;
        }
    }
}
