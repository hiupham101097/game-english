using System;

namespace EnglishAdventure.Presentation
{
    [Serializable]
    internal sealed class WordMatchProgress
    {
        public int solved;
        public int[] attempts = new int[WordMatchContent.Cards.Length];

        public bool Finished => solved == WordMatchContent.Cards.Length;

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

        public bool RecordChoice(int cardIndex, int choice)
        {
            if (Finished || cardIndex != solved)
                throw new InvalidOperationException("Only the current word can be answered.");

            WordMatchCard card = WordMatchContent.Cards[cardIndex];
            if (choice < 0 || choice >= card.Options.Length)
                throw new ArgumentOutOfRangeException(nameof(choice));

            attempts[cardIndex]++;
            if (choice != card.CorrectOption)
                return false;

            solved++;
            return true;
        }

        public bool IsValid()
        {
            if (solved < 0 || solved > WordMatchContent.Cards.Length ||
                attempts == null || attempts.Length != WordMatchContent.Cards.Length)
                return false;

            for (int i = 0; i < attempts.Length; i++)
            {
                if (attempts[i] < 0 || (i < solved && attempts[i] == 0) || (i > solved && attempts[i] != 0))
                    return false;
            }

            return true;
        }
    }

    internal sealed class WordMatchCard
    {
        public readonly string Word;
        public readonly string[] Options;
        public readonly int CorrectOption;
        public readonly string Example;
        public readonly string Hint;

        public WordMatchCard(string word, int correctOption, string example, string hint, params string[] options)
        {
            Word = word;
            Options = options;
            CorrectOption = correctOption;
            Example = example;
            Hint = hint;
        }
    }

    internal static class WordMatchContent
    {
        public static readonly WordMatchCard[] Cards =
        {
            new WordMatchCard("library", 1, "I read at the library. · Tôi đọc sách ở thư viện.",
                "Ở đây, bạn có thể mượn sách về đọc.",
                "Lớp học", "Thư viện", "Hiệu sách"),
            new WordMatchCard("book", 0, "I have a book. · Tôi có một quyển sách.",
                "Bạn lật các trang của vật này để đọc.",
                "Quyển sách", "Cây bút", "Chiếc túi"),
            new WordMatchCard("school", 2, "I go to school. · Tôi đi học.",
                "Học sinh đến đây để học cùng thầy cô.",
                "Bưu điện", "Nhà ga", "Trường học"),
        };
    }
}
