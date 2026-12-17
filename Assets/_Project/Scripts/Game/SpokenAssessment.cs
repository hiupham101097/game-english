using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace EnglishAdventure.Presentation
{
    internal sealed class SpokenResult
    {
        internal readonly string Heading;
        internal readonly string Summary;
        internal readonly string Transcript;
        internal readonly bool Accepted;
        internal readonly bool Assessed;

        internal SpokenResult(string heading, string summary, string transcript, bool accepted = false, bool assessed = false)
        {
            Heading = heading;
            Summary = summary;
            Transcript = transcript;
            Accepted = accepted;
            Assessed = assessed || accepted;
        }

        internal static SpokenResult Unclear(string transcript = "") => new SpokenResult("Chưa nghe rõ",
            "Nghe lại bản ghi và thử đọc chậm, gần micro hơn.", transcript);
    }

    internal static class SpokenAssessment
    {
        private static readonly string[] SmallNumbers =
        {
            "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten",
            "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen",
        };
        private static readonly string[] Tens = { "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };
        private static readonly Dictionary<string, string> Contractions = new Dictionary<string, string>
        {
            ["i'm"] = "i am", ["you're"] = "you are", ["we're"] = "we are", ["they're"] = "they are",
            ["it's"] = "it is", ["he's"] = "he is", ["she's"] = "she is", ["that's"] = "that is",
            ["there's"] = "there is", ["what's"] = "what is", ["i've"] = "i have", ["you've"] = "you have",
            ["we've"] = "we have", ["they've"] = "they have", ["can't"] = "can not", ["cannot"] = "can not",
            ["won't"] = "will not", ["don't"] = "do not", ["doesn't"] = "does not", ["didn't"] = "did not",
            ["isn't"] = "is not", ["aren't"] = "are not", ["wasn't"] = "was not", ["weren't"] = "were not",
            ["couldn't"] = "could not", ["shouldn't"] = "should not", ["wouldn't"] = "would not",
            ["haven't"] = "have not", ["hasn't"] = "has not", ["hadn't"] = "had not",
            ["i'll"] = "i will", ["you'll"] = "you will", ["he'll"] = "he will", ["she'll"] = "she will",
            ["we'll"] = "we will", ["they'll"] = "they will", ["let's"] = "let us",
        };
        private static readonly Regex Vocabulary = new Regex(@"[a-z]+(?:'[a-z]+)?|[0-9]+(?::[0-9]{2})?", RegexOptions.CultureInvariant);

        internal static SpokenResult CompareReading(string target, string transcript)
        {
            string[] expected = Words(target);
            string[] spoken = Words(transcript);
            if (expected.Length == 0 || spoken.Length == 0)
                return SpokenResult.Unclear(transcript);

            var distances = new int[expected.Length + 1, spoken.Length + 1];
            for (int i = 0; i <= expected.Length; ++i) distances[i, 0] = i;
            for (int j = 0; j <= spoken.Length; ++j) distances[0, j] = j;
            for (int i = 1; i <= expected.Length; ++i)
            for (int j = 1; j <= spoken.Length; ++j)
            {
                int substitution = distances[i - 1, j - 1] + (expected[i - 1] == spoken[j - 1] ? 0 : 1);
                distances[i, j] = Math.Min(substitution, Math.Min(distances[i - 1, j] + 1, distances[i, j - 1] + 1));
            }

            int difference = distances[expected.Length, spoken.Length];
            if (difference == 0)
                return new SpokenResult("Đọc đúng từ", "Lời nhận dạng khớp với câu mẫu theo đúng thứ tự.", transcript, true);

            var corrections = new List<string>();
            int row = expected.Length;
            int column = spoken.Length;
            while (row > 0 || column > 0)
            {
                if (row > 0 && column > 0 && expected[row - 1] == spoken[column - 1])
                {
                    --row;
                    --column;
                }
                else if (row > 0 && column > 0 && distances[row, column] == distances[row - 1, column - 1] + 1)
                    corrections.Add($"Nghe thành “{spoken[--column]}”. Câu mẫu dùng “{expected[--row]}”.");
                else if (row > 0 && distances[row, column] == distances[row - 1, column] + 1)
                    corrections.Add($"Chưa nghe thấy “{expected[--row]}”.");
                else
                    corrections.Add($"Nghe thêm “{spoken[--column]}”.");
            }
            corrections.Reverse();
            string details = string.Join("\n", corrections.Take(6));
            if (difference > 6) details += $"\nCòn {difference - 6} chỗ khác. Đọc lại từng cụm ngắn.";
            return new SpokenResult("Đối chiếu với câu mẫu", details, transcript);
        }

        internal static string[] Words(string text)
        {
            string spokenClock = ExpandClockForReview(text ?? "");
            string simplified = string.Concat(spokenClock.Replace('’', '\'').Normalize(NormalizationForm.FormD)
                .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark))
                .ToLowerInvariant();
            var words = new List<string>();
            foreach (Match match in Vocabulary.Matches(simplified))
            {
                string token = match.Value;
                if (token == "o'clock") continue;
                string[] time = token.Split(':');
                if (time.Length == 2 && int.TryParse(time[0], out int hour) && int.TryParse(time[1], out int minutes))
                {
                    words.Add(Number(hour));
                    if (minutes is > 0 and < 10) words.Add("oh");
                    if (minutes > 0) words.Add(Number(minutes));
                }
                else if (int.TryParse(token, out int number) && number < 1000)
                    words.AddRange(Number(number).Split(' '));
                else if (Contractions.TryGetValue(token, out string expanded))
                    words.AddRange(expanded.Split(' '));
                else
                    words.Add(token);
            }
            return words.ToArray();
        }

        internal static string ExpandClockForReview(string transcript) =>
            Regex.Replace(transcript, @"\b(at|around|by|before|after|until|from)\s+([0-2]?[0-9])[.:]([0-5][0-9])\b",
                match =>
                {
                    int hours = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
                    int minutes = int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
                    if (hours > 23) return match.Value;
                    string tail = minutes == 0 ? " o'clock" : (minutes < 10 ? " oh " : " ") + Number(minutes);
                    return match.Groups[1].Value + " " + Number(hours) + tail;
                }, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static string Number(int value)
        {
            if (value < 20) return SmallNumbers[value];
            if (value < 100) return Tens[value / 10] + (value % 10 == 0 ? "" : " " + SmallNumbers[value % 10]);
            if (value < 1000) return SmallNumbers[value / 100] + " hundred" + (value % 100 == 0 ? "" : " " + Number(value % 100));
            return value.ToString(CultureInfo.InvariantCulture);
        }
    }
}
