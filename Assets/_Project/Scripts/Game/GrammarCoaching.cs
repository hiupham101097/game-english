using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace EnglishAdventure.Presentation
{
    internal static class GrammarCoaching
    {
        internal sealed class Correction
        {
            internal readonly string Original, Suggested, Rule;

            internal Correction(string original, string suggested, string rule)
            {
                Original = original;
                Suggested = suggested;
                Rule = rule;
            }

            internal string Explain(string translation = "")
            {
                string lesson = Rule switch
                {
                    "present_simple" => "Hiện tại đơn\nCấu trúc: I/you/we/they + V; he/she/it + V-s/es. Với be dùng am/is/are; với have dùng have/has.\n" +
                        "Cách dùng: nói về thói quen, sự thật hoặc trạng thái hiện tại. Ví dụ: She goes to school every day. (Cô ấy đi học mỗi ngày.)",
                    "past_simple" => "Quá khứ đơn\nCấu trúc: S + V-ed hoặc động từ cột 2; phủ định dùng S + did not + V nguyên mẫu.\n" +
                        "Cách dùng: kể việc đã kết thúc tại một thời điểm trong quá khứ. Ví dụ: I went home yesterday. (Hôm qua tôi đã về nhà.)",
                    "present_continuous" => "Hiện tại tiếp diễn\nCấu trúc: S + am/is/are + V-ing.\n" +
                        "Cách dùng: nói về việc đang diễn ra hoặc tình huống tạm thời. Ví dụ: She is reading now. (Cô ấy đang đọc.)",
                    "present_perfect" => "Hiện tại hoàn thành\nCấu trúc: S + have/has + quá khứ phân từ (V3).\n" +
                        "Cách dùng: kinh nghiệm hoặc việc đã xảy ra có liên hệ với hiện tại. Ví dụ: I have lost my key. (Tôi làm mất chìa khóa và hiện chưa có chìa.)",
                    "future_will" => "Tương lai với will\nCấu trúc: S + will + V nguyên mẫu.\n" +
                        "Cách dùng: quyết định tại lúc nói, lời hứa hoặc dự đoán. Ví dụ: I will call you tomorrow. (Ngày mai tôi sẽ gọi bạn.)",
                    "future_plan" => "Dự định với be going to\nCấu trúc: S + am/is/are + going to + V nguyên mẫu.\n" +
                        "Cách dùng: nói về dự định đã có hoặc dự đoán dựa trên dấu hiệu hiện tại. Ví dụ: We are going to visit the museum. (Chúng tôi định đi thăm bảo tàng.)",
                    "modal" => "Động từ khuyết thiếu\nCấu trúc: S + can/could/should/must + V nguyên mẫu.\n" +
                        "Cách dùng: can diễn tả khả năng hoặc xin phép, should đưa lời khuyên, must diễn tả sự bắt buộc. Ví dụ: She can swim. (Cô ấy biết bơi.)",
                    "article" => "Mạo từ\nCấu trúc: a/an + danh từ đếm được số ít khi nói chung hoặc nhắc lần đầu; the khi người nghe biết đối tượng nào.\n" +
                        "Cách dùng: chọn a/an theo âm đầu của từ đứng sau. Ví dụ: an apple (một quả táo), a university (một trường đại học).",
                    "word_order" => "Trật tự từ\nCấu trúc: câu kể cơ bản dùng S + V, sau đó thêm tân ngữ hoặc bổ ngữ nếu cần.\n" +
                        "Cách dùng: với câu hỏi thông tin, thường đặt từ hỏi rồi trợ động từ và chủ ngữ: Where do you live? (Bạn sống ở đâu?)",
                    _ => "Đọc lại câu với cụm được gợi ý. Thay cụm đó nếu câu sửa giữ đúng ý bạn muốn diễn đạt.",
                };
                string subject=Original.Split(' ')[0];
                string reason = Rule switch
                {
                    "present_simple" => $"Trong cụm này, động từ phải hòa hợp với chủ ngữ “{subject}”. Dạng phù hợp là “{Suggested}”.",
                    "past_simple" => "Sự việc đã kết thúc nên động từ phải chia ở quá khứ đơn.",
                    "article" when Suggested.StartsWith("an ",StringComparison.OrdinalIgnoreCase) => "Từ sau mạo từ bắt đầu bằng âm nguyên âm nên dùng an thay cho a.",
                    "article" when Suggested.StartsWith("a ",StringComparison.OrdinalIgnoreCase) => "Từ sau mạo từ bắt đầu bằng âm phụ âm nên dùng a thay cho an.",
                    "modal" or "future_will" => "Sau động từ khuyết thiếu, dùng động từ nguyên mẫu, không thêm -s hoặc chia quá khứ.",
                    "present_continuous" => "Khi diễn tả việc đang diễn ra, cần chia be theo chủ ngữ rồi dùng động từ đuôi -ing.",
                    "present_perfect" => "Sau have hoặc has trong thì hiện tại hoàn thành, dùng quá khứ phân từ.",
                    _ => "",
                };
                return $"Chỗ cần sửa: “{Original}”\nGợi ý: “{Suggested}”\n" + (reason.Length>0 ? reason+"\n\n" : "") + lesson +
                    (string.IsNullOrWhiteSpace(translation) ? "" : "\nNghĩa gợi ý: " + translation);
            }
        }

        private const string Subject = @"(?<subject>I|he|she|it|we|you|they)";
        private static readonly Regex PresentAgreement = new Regex(@"(?:\A|[.!?]\s+)" + Subject + @"\s+" +
            @"(?<verb>am|is|are|does|do|has|have|goes|go|likes|like|wants|want|needs|need|plays|play)\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex PastMarker = new Regex(@"(?:\A|[.!?]\s+)(?:Yesterday|Last (?:night|week|month|year)),?\s+" +
            Subject + @"\s+(?<verb>go|goes|see|sees|eat|eats|come|comes|take|takes|play|plays|visit|visits)\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex AfterModal = new Regex(@"\b" + Subject + @"\s+(?<modal>will|can|could|should|must)\s+" +
            @"(?<verb>went|goes|saw|sees|ate|eats|came|comes|took|takes|played|plays|visited|visits|is|am|are|has|had)\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        // Check common words with unambiguous initial sounds. Leave acronyms and dialect-dependent forms to review.
        private static readonly Regex Article = new Regex(@"\b(?:a\s+(?<vowel>apple|egg|orange|umbrella|idea|island|artist|elephant|animal)|" +
            @"an\s+(?<consonant>book|car|dog|pencil|bag|game|bike|student|university))\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        internal static List<Correction> Find(string transcript)
        {
            var corrections = new List<Correction>();
            foreach (Match past in PastMarker.Matches(transcript))
            {
                string subject = past.Groups["subject"].Value;
                string verb = past.Groups["verb"].Value;
                string inflected = verb.ToLowerInvariant() switch
                {
                    "go" or "goes" => "went",
                    "see" or "sees" => "saw",
                    "eat" or "eats" => "ate",
                    "come" or "comes" => "came",
                    "take" or "takes" => "took",
                    "play" or "plays" => "played",
                    _ => "visited",
                };
                corrections.Add(new Correction(subject + " " + verb, subject + " " + inflected, "past_simple"));
            }

            foreach (Match modal in AfterModal.Matches(transcript))
            {
                string prefix = modal.Groups["modal"].Value;
                string baseVerb = modal.Groups["verb"].Value.ToLowerInvariant() switch
                {
                    "went" or "goes" => "go",
                    "saw" or "sees" => "see",
                    "ate" or "eats" => "eat",
                    "came" or "comes" => "come",
                    "took" or "takes" => "take",
                    "played" or "plays" => "play",
                    "visited" or "visits" => "visit",
                    "is" or "am" or "are" => "be",
                    _ => "have",
                };
                string subject = modal.Groups["subject"].Value;
                corrections.Add(new Correction(modal.Value, subject + " " + prefix + " " + baseVerb,
                    prefix.Equals("will", StringComparison.OrdinalIgnoreCase) ? "future_will" : "modal"));
            }

            foreach (Match match in PresentAgreement.Matches(transcript))
            {
                string subject = match.Groups["subject"].Value;
                string verb = match.Groups["verb"].Value.ToLowerInvariant();
                string normalized = subject.ToLowerInvariant();
                bool third = normalized is "he" or "she" or "it";
                string expected = verb switch
                {
                    "am" or "is" or "are" => normalized == "i" ? "am" : third ? "is" : "are",
                    "does" or "do" => third ? "does" : "do",
                    "has" or "have" => third ? "has" : "have",
                    "goes" or "go" => third ? "goes" : "go",
                    _ => verb.TrimEnd('s') + (third ? "s" : ""),
                };
                if (verb != expected)
                    corrections.Add(new Correction(subject + " " + match.Groups["verb"].Value, subject + " " + expected, "present_simple"));
            }
            foreach (Match match in Article.Matches(transcript))
            {
                bool startsWithVowel = match.Groups["vowel"].Success;
                string word = match.Groups[startsWithVowel ? "vowel" : "consonant"].Value;
                string article = startsWithVowel ? "an" : "a";
                if (char.IsUpper(match.Value[0])) article = char.ToUpperInvariant(article[0]) + article.Substring(1);
                corrections.Add(new Correction(match.Value, article + " " + word, "article"));
            }
            return corrections;
        }

        internal static string MatchRule(string suggested, string rule)
        {
            string form = " " + string.Join(" ", SpokenAssessment.Words(suggested)) + " ";
            return rule switch
            {
                "future_will" when form.Contains(" will ") => rule,
                "future_plan" when form.Contains(" going to ") => rule,
                "present_continuous" when Regex.IsMatch(form, @"\b(?:am|is|are) \w+ing\b") => rule,
                "present_perfect" when Regex.IsMatch(form, @"\b(?:have|has) \w+\b") => rule,
                "past_simple" when Regex.IsMatch(form, @"\b(?:did|went|saw|ate|came|took|\w+ed)\b") => rule,
                "present_simple" when Regex.IsMatch(form, @"\b(?:am|is|are|do|does|has|have|\w+s)\b") => rule,
                "modal" when Regex.IsMatch(form, @"\b(?:can|could|should|must)\b") => rule,
                "article" when Regex.IsMatch(form, @"\b(?:a|an|the)\b") => rule,
                "word_order" => rule,
                _ => "",
            };
        }
    }
}
