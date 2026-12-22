using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace EnglishAdventure.Presentation
{
    internal static class AnswerFeedback
    {
        private static string Red(string s) => "<color=#A21E2B><b>" + s + "</b></color>";
        private static string Green(string s) => "<color=#115B41><b>" + s + "</b></color>";

        internal static string Choice(PracticeQuestion q, int choice)
        {
            string reason = q.optionNotes?.Length == q.options.Length ? q.optionNotes[choice] : q.hint;
            return $"Bạn chọn sai · {q.options[choice]}\n{reason}\n\nĐáp án · {q.answer}\n{q.explanation}";
        }

        internal static string Compare(string actual, string model, string note)
        {
            string[] typed = actual.Trim().Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
            string[] expected = model.Trim().Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
            int at=0;
            while(at<typed.Length && at<expected.Length && string.Equals(typed[at],expected[at],StringComparison.OrdinalIgnoreCase)) at++;
            string part = at<typed.Length && at<expected.Length ?
                $"Vị trí {at+1} · “{typed[at]}” → “{expected[at]}”" :
                at<expected.Length ? $"Còn thiếu · {string.Join(" ",expected.Skip(at))}" :
                at<typed.Length ? $"Phần thừa · {string.Join(" ",typed.Skip(at))}" : "";
            return $"Bạn trả lời · {actual}\n{part}\nMẫu · {model}\n{note}";
        }

        // The only markup rendered here is inserted after escaping learner and CMS text.
        internal static string Format(string raw)
        {
            string[] lines = (raw ?? "").Replace("<","‹").Replace(">","›").Split('\n');
            // For a known writing error, locate just the differing words in the submitted line.
            var change=Regex.Match(string.Join("\n",lines),@"(?m)^“([^”\n]+)” → “([^”\n]+)”");
            if(change.Success && lines[0].StartsWith("Bạn trả lời · "))
            {
                string original=change.Groups[1].Value;
                string replacement=change.Groups[2].Value;
                int offset=lines[0].IndexOf(original,StringComparison.OrdinalIgnoreCase);
                if(offset>=0)
                {
                    var words=original.Split(' ');
                    var target=replacement.Split(' ');
                    int first=0,end=words.Length,last=target.Length;
                    while(first<end && first<last && words[first]==target[first])first++;
                    while(end>first && last>first && words[end-1]==target[last-1]){end--;last--;}
                    if(end>first)
                    {
                        int pos=offset+words.Take(first).Sum(w=>w.Length+1);
                        int length=string.Join(" ",words.Skip(first).Take(end-first)).Length;
                        lines[0]=lines[0].Substring(0,pos)+Red(lines[0].Substring(pos,length))+lines[0].Substring(pos+length);
                    }
                }
            }
            for(int i=0;i<lines.Length;i++)
            {
                string line=lines[i];
                if (line.StartsWith("Bạn chọn sai · ") || line.StartsWith("Phần thừa · ") || line.StartsWith("Còn thiếu · "))
                {
                    int start=line.IndexOf('·')+2;
                    lines[i]=line.Substring(0,start)+Red(line.Substring(start));
                }
                else if (line.StartsWith("Đáp án · ") || line.StartsWith("Lời đáp phù hợp · "))
                    lines[i]=Green(line);
                else if (Regex.IsMatch(line,@"^\d+\. (?:Sai ý|Thiếu ý) — "))
                {
                    lines[i]=Red(line);
                    if (line.Contains("Sai ý") && i+1<lines.Length && lines[i+1].StartsWith("“"))
                        lines[i+1]=Red(lines[i+1]);
                }
                else if (line.StartsWith("Chỗ cần sửa: ") || line.StartsWith("Nghe thành ") ||
                         line.StartsWith("Nghe thêm ") || line.StartsWith("Chưa nghe thấy ") ||
                         line.StartsWith("Gợi ý: “") || line.Contains("” → “"))
                {
                    int index=0;
                    lines[i]=Regex.Replace(line,"“([^”]+)”",m=>line.StartsWith("Gợi ý: ") || index++>0 ? Green(m.Value) : Red(m.Value));
                }
            }
            return string.Join("\n",lines);
        }
    }
}
