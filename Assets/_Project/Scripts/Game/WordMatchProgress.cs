using System;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    [Serializable]
    internal sealed class WordMatchProgress
    {
        private const string SaveKey = "EnglishAdventure.Mira.WordMatch.v1";
        public int solved;
        public int[] attempts;

        public WordMatchProgress(int cardCount) => attempts = new int[cardCount];

        public bool HasStarted => solved > 0 || attempts[0] > 0;
        public bool Finished => solved == attempts.Length;

        public int FirstTryCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < solved; i++)
                    if (attempts[i] == 1) count++;
                return count;
            }
        }

        public bool RecordChoice(int cardIndex, WordMatchCard card, int choice)
        {
            if (Finished || cardIndex != solved)
                throw new InvalidOperationException("Only the current word can be answered.");

            if (choice < 0 || choice >= card.Options.Length)
                throw new ArgumentOutOfRangeException(nameof(choice));

            if (attempts[cardIndex] < int.MaxValue)
                attempts[cardIndex]++;
            if (choice != card.CorrectOption)
                return false;

            solved++;
            return true;
        }

        public void Save()
        {
            LearnerPrefs.SetString(SaveKey, JsonUtility.ToJson(this));
            LearnerPrefs.Save();
        }

        public static WordMatchProgress Load(int cardCount)
        {
            string saved = LearnerPrefs.GetString(SaveKey);
            if (saved.Length > 0)
            {
                try
                {
                    var progress = JsonUtility.FromJson<WordMatchProgress>(saved);
                    if (progress != null && progress.IsValid(cardCount))
                        return progress;
                }
                catch (ArgumentException)
                {
                    // An invalid save starts the matching round again.
                }
            }
            return new WordMatchProgress(cardCount);
        }

        private bool IsValid(int cardCount)
        {
            if (solved < 0 || solved > cardCount || attempts?.Length != cardCount)
                return false;

            for (int i = 0; i < attempts.Length; i++)
            {
                if (attempts[i] < 0 || (i < solved && attempts[i] == 0) || (i > solved && attempts[i] != 0))
                    return false;
            }

            return true;
        }
    }

}
