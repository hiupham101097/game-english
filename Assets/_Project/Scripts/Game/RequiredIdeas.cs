using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal sealed class RequiredIdeas
    {
        private readonly string[] requirements;
        private readonly Idea[] ideas;

        private RequiredIdeas(string[] requirements, Idea[] ideas)
        {
            this.requirements = requirements;
            this.ideas = ideas;
        }

        internal string Verdict => ideas.Any(item => item.status == "missing" || item.status == "conflict") ? "issue" :
            ideas.All(item => item.status == "met") ? "ok" : "unclear";

        internal bool TryRepairFairnessSwap(out int testIndex)
        {
            testIndex = Array.IndexOf(requirements, "Propose a test for fairness");
            int objectionIndex = Array.IndexOf(requirements, "Address an objection");
            if (testIndex < 0 || objectionIndex < 0 ||
                ideas[objectionIndex].status != "unclear" ||
                string.IsNullOrEmpty(ideas[testIndex].misplacedObjection))
                return false;

            ideas[objectionIndex] = new Idea { status = "met", quote = ideas[testIndex].misplacedObjection };
            ideas[testIndex] = Unclear();
            return true;
        }

        internal void ApplyFairnessRecheck(int index, string output, string response)
        {
            var check = Parse(output, response, new[] { requirements[index] });
            Idea answer = check.ideas[0];
            if (answer.status == "met") ideas[index] = answer;
        }

        internal bool TryFindFairnessTest(int index, string response)
        {
            foreach (Match sentence in Regex.Matches(response, @"[^.!?\r\n]+[.!?]?"))
            {
                string quote = sentence.Value.Trim();
                if (quote.Length > 240 || !SupportsFairnessTest(quote)) continue;
                ideas[index] = new Idea { status = "met", quote = quote };
                return true;
            }
            return false;
        }

        internal const string FairnessRecheckInstruction =
            "Check only whether the response proposes a concrete way to test how fair the policy is. " +
            "Accept a proposed comparison, measurement, or survey with a clear observable outcome. " +
            "Give met with a short verbatim quotation that includes the method and what is measured. " +
            "For no test or uncertainty, give unclear and an empty quote. Ignore objections and replies. Return JSON only.";

        internal string Explain()
        {
            var lines = new List<string> { "Các ý bắt buộc" };
            for (int i = 0; i < requirements.Length; i++)
            {
                Idea idea = ideas[i];
                string status = idea.status switch
                {
                    "met" => "Đạt",
                    "missing" => "Thiếu ý",
                    "conflict" => "Sai ý",
                    _ => "Chưa đủ căn cứ",
                };
                lines.Add($"{i + 1}. {status} — {requirements[i]}");
                if (idea.quote.Length > 0)
                    lines.Add("“" + idea.quote + "”");
                if (idea.status == "missing")
                    lines.Add("Cần bổ sung thông tin đáp ứng yêu cầu này.");
                else if (idea.status == "conflict")
                    lines.Add("Đoạn trích mâu thuẫn với yêu cầu này.");
                if (idea.status == "missing" || idea.status == "unclear")
                {
                    string hint = requirements[i] switch
                    {
                        "Address an objection" or "Address a counterargument" =>
                            "Nêu một ý kiến phản đối cụ thể, rồi giải thích vì sao bạn không đồng ý hoặc cách bạn xử lý lo ngại đó.",
                        "Propose a test for fairness" =>
                            "Nêu bạn sẽ đo điều gì và so sánh giữa các nhóm hoặc thời điểm nào. Nếu dùng khảo sát, nêu sẽ hỏi ai và hỏi về điều gì.",
                        "Explain a cost or drawback" =>
                            "Chỉ ra một chi phí hoặc hạn chế cụ thể và nói rõ ai hay hoạt động nào chịu ảnh hưởng.",
                        "Say when you will return it" =>
                            "Nêu thời điểm trả đồ, chẳng hạn sau giờ học. Ngày bạn muốn mượn chưa cho biết khi nào bạn trả.",
                        _ => null,
                    };
                    if (hint != null) lines.Add(hint);
                }
            }
            return string.Join("\n", lines);
        }

        internal const string Instruction =
            "Check the learner response against the numbered English criteria. Grade each separately. " +
            "Use met only if a short, exact quotation from the response directly proves that criterion. " +
            "A topic word alone is not proof. Never quote words that are only in the task. Accept equivalent phrasing. " +
            "For addressing an objection, the quote must show both a plausible objection and the learner's answer to it. " +
            "A suggestion or a test alone does not answer an objection. " +
            "Use conflict with a verbatim quote for explicit contradiction. Use missing with an empty quote if the idea is absent. " +
            "Use unclear with an empty quote when the language is too fragmented. Return each criterion number once. JSON only. " +
            "Example: criteria 1 Give a place, 2 Give a time; response 'We can meet by the fountain.' " +
            "Answer {\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"by the fountain\"},{\"id\":2,\"status\":\"missing\",\"quote\":\"\"}]}.";

        internal static readonly string Grammar = @"root ::= ""{"" ws ""\""items\"""" ws "":"" ws ""["" ws REQUIRED_ROWS ws ""]"" ws ""}"" ws
judgment ::= status ws "","" ws ""\""quote\"""" ws "":"" ws str
status ::= ""\""met\"""" | ""\""missing\"""" | ""\""conflict\"""" | ""\""unclear\""""
str ::= ""\"""" char{0,100} ""\""""
char ::= [^\""\\\x00-\x1F] | ""\\"" [\""\\/bfnrt]
ws ::= "" ""?";

        internal static string GrammarFor(int criterionCount)
        {
            string rows = string.Join(" ws \",\" ws ", Enumerable.Range(1, criterionCount).Select(number =>
                $"\"{{\" ws \"\\\"id\\\"\" ws \":\" ws \"{number}\" ws \",\" ws \"\\\"status\\\"\" ws \":\" ws judgment ws \"}}\""));
            return Grammar.Replace("REQUIRED_ROWS", rows);
        }

        internal static RequiredIdeas Parse(string output, string response, string[] criteria)
        {
            IdeaList review = null;
            int start = output.IndexOf('{');
            int end = output.LastIndexOf('}');
            if (start >= 0 && end > start)
            {
                try { review = JsonUtility.FromJson<IdeaList>(output.Substring(start, end - start + 1)); }
                catch (ArgumentException) { }
            }

            var items = new Idea[criteria.Length];
            var repeated = new HashSet<int>();
            foreach (Idea item in review?.items ?? Array.Empty<Idea>())
            {
                if (item == null || item.id < 1 || item.id > criteria.Length) continue;
                int index = item.id - 1;
                if (items[index] != null) repeated.Add(index);
                items[index] = Check(item, response, criteria[index]);
            }
            for (int i = 0; i < items.Length; i++)
                if (items[i] == null || repeated.Contains(i)) items[i] = Unclear();
            return new RequiredIdeas(criteria, items);
        }

        private static Idea Check(Idea item, string response, string requirement)
        {
            string quote = item.quote?.Trim() ?? "";
            switch (item.status)
            {
                case "met":
                case "conflict":
                    if (quote.Length == 0 || quote.Length > 240 || !quote.Any(char.IsLetterOrDigit))
                        return Unclear();
                    int start = FindWholeQuote(response, quote);
                    if (start < 0)
                    {
                        start = FindWholeQuote(response, quote, StringComparison.OrdinalIgnoreCase);
                        if (start >= 0) quote = response.Substring(start, quote.Length);
                    }
                    if (start < 0) return Unclear();
                    if (item.status == "met" && RejectsBeginnerEvidence(requirement, ContainingSentence(response, start)))
                        return Unclear();
                    if (item.status == "met" && requirement == "Propose a test for fairness")
                    {
                        if (SupportsCounterargument(quote))
                            return new Idea { status = "unclear", quote = "", misplacedObjection = quote };
                        string sentence = ContainingSentence(response, start);
                        if (!SupportsFairnessTest(sentence)) return Unclear();
                        quote = sentence;
                    }
                    if (item.status == "met" &&
                        (requirement == "Address an objection" || requirement == "Address a counterargument") &&
                        !SupportsCounterargument(quote))
                        return Unclear();
                    if (item.status == "met" && requirement.StartsWith("Ask ", StringComparison.OrdinalIgnoreCase) &&
                        !ContainsQuestion(quote))
                    {
                        string sentence = ContainingSentence(response, start);
                        if (!ContainsQuestion(sentence))
                            return ContainsQuestion(response) ? Unclear() : new Idea { status = "missing", quote = "" };
                        quote = sentence;
                    }
                    if (item.status == "met" && requirement == "Say when you will return it" && !ContainsReturnTime(quote))
                        return ContainsReturnTime(response) ? Unclear() : new Idea { status = "missing", quote = "" };
                    if (item.status == "met" && requirement == "Explain a cost or drawback" &&
                        !Regex.IsMatch(quote, @"\b(?:but|however|risk\w*|cost\w*|loss|lose|less|fewer|strain\w*|burden|expense|staffing|shortage|limit\w*|drawback|downside|overcrowd\w*)\b",
                            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
                        return Unclear();
                    if (item.status == "met" && requirement == "State the day you can meet")
                    {
                        MatchCollection days = Regex.Matches(quote,
                            @"\b(?:monday|tuesday|wednesday|thursday|friday|saturday|sunday|today|tomorrow)\b",
                            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                        if (days.Count == 0) return Unclear();
                        string[] clauses = days.Cast<Match>().Select(day => MeetingClause(response, start + day.Index)).ToArray();
                        if (clauses.All(clause => Regex.IsMatch(clause,
                            @"\b(?:(?:can['’]t|cannot|can not|won['’]t|will not)\s+(?:meet|make it|come|play|be free|be available|on)|(?:unavailable|not free|not available))\b",
                            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)))
                            return new Idea { status = "conflict", quote = clauses[0] };
                    }
                    item.quote = quote;
                    return item;
                case "missing":
                    if (quote.Length > 0) return Unclear();
                    item.quote = "";
                    return item;
                default:
                    return Unclear();
            }
        }

        private static bool RejectsBeginnerEvidence(string requirement, string sentence)
        {
            const RegexOptions options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
            return requirement switch
            {
                "Name an activity before lunch" => Regex.IsMatch(sentence,
                    @"\b(?:after lunch|in the evening|at night)\b", options) &&
                    !Regex.IsMatch(sentence, @"\b(?:before lunch|in the morning|a\.?m\.?)\b", options),
                "Name two distinct items in one room" => Regex.IsMatch(sentence,
                    @"^(?:there (?:is|was)\s+)?(?:a|an|one|the|my)\s+(?:\w+\s+){0,3}\w+\s+(?:is|stands|sits|lies|was)\s+(?:on|under|by|beside|near|next to|in)\b", options) &&
                    !Regex.IsMatch(sentence, @"[,;]|\b(?:and|also|another|two)\b", options),
                "Invite the friend to play a game" => Regex.IsMatch(sentence,
                    @"^(?:i|we)\s+(?:played|used to play|had played|won|lost)\b", options) && !ContainsQuestion(sentence),
                _ => false,
            };
        }

        private static bool ContainsQuestion(string text) => Regex.IsMatch(text,
            @"\?|\b(?:please (?:tell|let|send)|let (?:me|us) know|(?:can|could|would|will) you|(?:when|where|which|what time) (?:can|could|will|is|are|does|do)|(?:like to|want to|need to) know|i wonder)\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static bool SupportsCounterargument(string quote)
        {
            const RegexOptions options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
            Match objection = Regex.Match(quote,
                @"\b(?:(?:some|others|critics|opponents|supporters|people|they)\s+(?:(?:may|might|could|would)\s+)?(?:say|argue|object|claim|worry|point out)|(?:one|an|a|the)\s+(?:possible\s+)?(?:objection|counterargument|concern))\b",
                options);
            return objection.Success && Regex.IsMatch(quote.Substring(objection.Index + objection.Length),
                @"\b(?:but|however|yet|nevertheless|still|in response|even so|that overlooks|that assumes|my reply)\b[\s,:;]+\w",
                options);
        }

        private static bool SupportsFairnessTest(string quote)
        {
            const RegexOptions options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
            if (SupportsCounterargument(quote) || Regex.IsMatch(quote,
                @"\b(?:never|cannot|not|won['’]t|can['’]t|wouldn['’]t|shouldn['’]t|instead\s+of|rather\s+than)\b", options) ||
                quote.EndsWith("?", StringComparison.Ordinal))
                return false;
            Match proposal = Regex.Match(quote,
                @"\A(?:[-•]\s*|\d+[.)]\s*)?(?:(?:i|we|the (?:panel|council|school|team))\s+(?:would|will|should|could|can|plan to|propose to|suggest we)\s+|(?:i|we)['’](?:d|ll)\s+|(?:let us|let['’]s)\s+|(?:a fair test would be to|to test this,)\s+)?(?=compare\b|survey\b)",
                options);
            if (!proposal.Success) return false;
            string measurement = quote.Substring(proposal.Length);
            return Regex.IsMatch(measurement,
                @"\bcompare\b[^.!?]*\b(?:rates?|counts?|percentages?|proportions?|how many)\b[^.!?]*\b(?:across|between|before and after|versus)\b",
                options) || Regex.IsMatch(measurement,
                @"\bsurvey\s+(?:the\s+)?(?:applicants|participants|residents|workers|students)\b[^.!?]*\b(?:about|on)\s+(?:whether|when|how|what)\b",
                options);
        }

        private static bool ContainsReturnTime(string text) => Regex.IsMatch(text,
            @"\b(?:until\s+\w+|for (?:one|two|three|a few|a couple of) (?:hours?|days?)|(?:return|back|drop (?:it|the \w+) off)[^.!?\r\n]{0,55}\b(?:today|tomorrow|monday|tuesday|wednesday|thursday|friday|saturday|sunday|soon|tonight|(?:after|before|by|at|on|this|next|when|in)\s+\w+))\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static string ContainingSentence(string response, int start)
        {
            foreach (Match match in Regex.Matches(response, @"[^.!?\r\n]+[.!?]?"))
                if (start >= match.Index && start < match.Index + match.Length)
                    return match.Length <= 240 ? match.Value.Trim() : "";
            return "";
        }

        private static string MeetingClause(string response, int start)
        {
            foreach (Match match in Regex.Matches(response, @"[^.!?\r\n]+"))
            {
                if (start < match.Index || start >= match.Index + match.Length) continue;
                int offset = start - match.Index;
                MatchCollection conjunctions = Regex.Matches(match.Value, @"\b(?:but|however)\b", RegexOptions.IgnoreCase);
                int left = 0, right = match.Length;
                foreach (Match conjunction in conjunctions)
                {
                    if (conjunction.Index < offset) left = conjunction.Index + conjunction.Length;
                    else { right = conjunction.Index; break; }
                }
                return match.Value.Substring(left, right - left).Trim();
            }
            return "";
        }

        private static int FindWholeQuote(string response, string quote, StringComparison comparison = StringComparison.Ordinal)
        {
            int start = response.IndexOf(quote, comparison);
            while (start >= 0)
            {
                int end = start + quote.Length;
                if ((start == 0 || !char.IsLetterOrDigit(quote[0]) || !char.IsLetterOrDigit(response[start - 1])) &&
                    (end == response.Length || !char.IsLetterOrDigit(quote[quote.Length - 1]) || !char.IsLetterOrDigit(response[end])))
                    return start;
                start = response.IndexOf(quote, start + 1, comparison);
            }
            return -1;
        }

        private static Idea Unclear() => new Idea { status = "unclear", quote = "" };

        [Serializable] private sealed class IdeaList { public Idea[] items; }
        [Serializable] private sealed class Idea
        {
            public int id;
            public string status, quote;
            [NonSerialized] public string misplacedObjection;
        }

        [Serializable] internal sealed class Request
        {
            public string task, response;
            public string[] criteria;

            internal Request(string task, string response, string[] criteria)
            {
                this.task = task;
                this.response = response;
                this.criteria = criteria.Select((criterion, index) => $"{index + 1}. {criterion}").ToArray();
            }
        }
    }

    internal static class PlacementRubrics
    {
        private static readonly Lazy<Dictionary<string, string[]>> Tasks = new Lazy<Dictionary<string, string[]>>(Load);

        internal static string[] Find(string prompt) =>
            Tasks.Value.TryGetValue(prompt, out string[] criteria) ? criteria : Array.Empty<string>();

        private static Dictionary<string, string[]> Load()
        {
            var tasks = new Dictionary<string, string[]>(StringComparer.Ordinal);
            TextAsset asset = Resources.Load<TextAsset>("PlacementRubrics");
            if (asset == null) return tasks;
            Catalog catalog = JsonUtility.FromJson<Catalog>(asset.text);
            if (catalog?.version != 1 || catalog.tasks == null) return tasks;
            foreach (TaskRubric task in catalog.tasks)
            {
                if (task != null && MiraLessonData.HasText(task.prompt) &&
                    task.criteria != null && task.criteria.Length >= 2 && task.criteria.Length <= 5 &&
                    MiraLessonData.HasText(task.criteria))
                    tasks.TryAdd(task.prompt, task.criteria);
            }
            return tasks;
        }

        [Serializable] private sealed class Catalog { public int version; public TaskRubric[] tasks; }
        [Serializable] private sealed class TaskRubric { public string prompt; public string[] criteria; }
    }
}
