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
                if (!string.IsNullOrEmpty(idea.feedback))
                {
                    lines.Add(idea.feedback);
                    continue;
                }
                if (idea.status == "conflict")
                    lines.Add("Đoạn trên diễn đạt ý trái với yêu cầu “" + requirements[i] + "”.");
                if (idea.status == "missing" || idea.status == "unclear")
                {
                    string hint = requirements[i] switch
                    {
                        "Address an objection" or "Address a counterargument" =>
                            "Nêu một ý kiến phản đối cụ thể, rồi giải thích vì sao bạn không đồng ý hoặc cách bạn xử lý lo ngại đó.",
                        "Propose a test for fairness" =>
                            "Nêu bạn sẽ đo điều gì và so sánh giữa các nhóm hoặc thời điểm nào. Nếu dùng khảo sát, nêu sẽ hỏi ai và hỏi về điều gì.",
                        "Choose which activity to do first" => "Nêu hoạt động muốn làm trước. Có thể dùng First hoặc Start with.",
                        "Explain why that activity should come first" => "Giải thích lý do chọn thứ tự này. Có thể nối hai vế bằng because.",
                        "Explain why you cannot attend" => "Nêu lý do vắng mặt. Câu hỏi về buổi họp sau chưa giải thích lý do.",
                        "Ask when the next meeting is" => "Hãy hỏi thời điểm buổi họp kế tiếp. Ví dụ “When is the next meeting?” nghĩa là “Buổi họp tiếp theo diễn ra khi nào?”",
                        "Say where you do it" => "Nêu nơi diễn ra hoạt động. Dùng “at” cho địa điểm hoặc “in” cho một không gian.",
                        "Name one thing to bring" => "Nêu rõ một vật cần mang theo sau động từ “bring”, chẳng hạn “Bring a pencil.”",
                        "Name the new room" => "Ghi tên hoặc số phòng mới để người đọc biết chính xác nơi cần đến.",
                        "Give the reason" => "Giải thích nguyên nhân thay đổi bằng “because” và một mệnh đề.",
                        "Give the reason for the move" => "Nêu nguyên nhân đổi địa điểm, chẳng hạn thời tiết xấu. Có thể dùng because + mệnh đề.",
                        "Name the new location" => "Cho biết tên nơi tổ chức mới. Chỉ nói indoors chưa cho biết phải đến đâu.",
                        "Give one instruction to visitors" => "Nêu một việc khách cần làm, chẳng hạn dùng Please + động từ nguyên mẫu.",
                        "Recommend what to investigate next" => "Đề xuất nội dung cần kiểm tra tiếp theo và nêu rõ dữ liệu cần xem.",
                        "Propose less distorted reporting" => "Đề xuất cách trình bày kết quả để tránh gây hiểu sai.",
                        "Explain a cost or drawback" =>
                            "Chỉ ra một chi phí hoặc hạn chế cụ thể và nói rõ ai hay hoạt động nào chịu ảnh hưởng.",
                        "State the day you can meet" =>
                            "Nêu ngày bạn có thể gặp. Ví dụ “I’m free this Saturday.” nghĩa là “Mình rảnh thứ Bảy này.”",
                        "Invite the friend to play a game" =>
                            "Dùng “Would you like to play…?” để mời bạn chơi. Kể về một ván đã chơi chưa phải lời mời.",
                        "Name an activity before lunch" =>
                            "Nêu việc bạn làm trước bữa trưa. “Before lunch” là trước bữa trưa, còn “after lunch” là sau bữa trưa.",
                        "Name two distinct items in one room" =>
                            "Nêu rõ hai đồ vật khác nhau trong cùng một phòng. Dùng “and” để nối tên hai đồ vật.",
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
            VerifyEvidence(response, criteria, items);
            bool validRows = repeated.Count == 0 && review?.items?.Length > 0 &&
                review.items.All(row => row != null && row.id >= 1 && row.id <= criteria.Length &&
                    (row.status == "met" || row.status == "missing" || row.status == "conflict"));
            if (validRows && review.items.Length == criteria.Length)
                ReviewShortAnswer(response, criteria, items);
            for (int i = 0; i < items.Length; i++)
            {
                if (repeated.Contains(i) || review?.items?.Any(row => row?.id == i + 1) != true)
                    items[i] = Unclear();
                else if (items[i].status == "met")
                    items[i].quote = FocusQuote(response, criteria[i], items[i].quote);
            }
            if (validRows) AlignFacts(response, criteria, items, review.items);
            return new RequiredIdeas(criteria, items);
        }

        // When a model omits a row, only rebuild explicit facts from a recognised task.
        // Keep absent rows unresolved if the text does not contain positive evidence.
        private static void AlignFacts(string response, string[] criteria, Idea[] items, Idea[] rows)
        {
            if (response.Length > 640 || string.IsNullOrWhiteSpace(response)) return;
            var sentences = Regex.Matches(response, @"[^.!?\r\n]+[.!?]?").Cast<Match>()
                .Select(m => m.Value.Trim()).Where(s => s.Length > 0).ToArray();
            if (sentences.Length == 0 || sentences.Any(s => s.Length > 240)) return;
            bool Has(string criterion) => Array.IndexOf(criteria, criterion) >= 0;
            bool Matches(string s, string pattern) => Regex.IsMatch(s, pattern, English);
            string Find(string pattern) => sentences.FirstOrDefault(s => Matches(s, pattern));
            void Set(string key, string quote)
            {
                int i = Array.IndexOf(criteria, key);
                if (i >= 0 && !string.IsNullOrWhiteSpace(quote) && items[i].status != "conflict")
                    items[i] = new Idea { status = "met", quote = quote };
            }
            void Missing(string key, string reason)
            {
                int i = Array.IndexOf(criteria, key);
                if (i >= 0 && items[i].status != "conflict" && rows.Any(row => row.id == i+1))
                    items[i] = new Idea { status = "missing", quote = "", feedback = reason };
            }

            if (Has("Distinguish comparability from completeness"))
                Set("Distinguish comparability from completeness", Find(@"\b(?:compar\w*|rank\w*)\b.+\b(?:but|yet|without|while)\b.+\b(?:hid\w*|miss\w*|omit\w*|capture\w*|captur\w*|overlook\w*|conceal\w*|ignore\w*)\b"));
            if (Has("Ask where you can collect the picture") && Has("Describe the picture left in the classroom"))
            {
                string request = Find(@"\b(?:where (?:can|could|should|do|shall|may) I|tell me where|where to)\b.*\b(?:collect|pick up|get|find|retrieve)\b");
                Set("Ask where you can collect the picture", request);
                if (request == null && !ContainsQuestion(response) &&
                    !Matches(response, @"\b(?:where|location|place|collect|pick|find|retrieve|get|tell|return|send|please)\b") &&
                    Matches(response, @"\b(?:picture|drawing|painting|sketch)\b"))
                    Missing("Ask where you can collect the picture", "Bạn đã mô tả bức tranh. Thêm câu hỏi nơi nhận lại tranh, chẳng hạn “Where can I pick it up?”");
            }
            if (Has("Describe one weakness of the public place") && Has("Identify who would benefit from visiting"))
            {
                string audience = Find(@"^(?:(?:I|we) (?:would )?recommend (?:it|this place) (?:for|to)|it is (?:ideal|perfect|great) for) \w");
                Set("Identify who would benefit from visiting", audience);
                if (audience != null && sentences.Length == 2 &&
                    Matches(sentences[0], @"\b(?:has|offers|features)\b.*\b(?:well[- ]\w+|bright|clean|excellent|quiet|helpful|spacious|comfortable)\b") &&
                    !Matches(response, @"\b(?:but|yet|though|however|despite|only|too|poor\w*|lack\w*|few|little|no|not|crowded|expensive|small|dark|noisy|dirty|limited|un\w+|without|bad\w*|difficult|costly|hard|slow|weak\w*|broken)\b"))
                    Missing("Describe one weakness of the public place", "Bạn đã nêu điểm tốt và đối tượng phù hợp. Cần thêm một hạn chế cụ thể của địa điểm và ảnh hưởng của nó đến khách.");
            }
            if (Has("Say where performers check in") && Has("Tell performers one thing to bring"))
            {
                Set("Say where performers check in", Find(@"^(?:please )?check in (?:at|by|near|in) \w"));
                Set("Tell performers one thing to bring", Find(@"(?:^(?:please )?|\band )bring (?!no\b|nothing\b)\w"));
            }
            if (Has("Announce the room change") && Has("Name the new room"))
            {
                var destination = Regex.Match(response,
                    @"\b(?:move[sd]? to|moving to|take place in|held in|meet in|now in|relocated to)\s+(?<room>(?:room|lab|classroom|studio)\s+[a-z]?\d+[a-z]?)\b", English);
                string notice = destination.Success ? ContainingSentence(response, destination.Index) : "";
                if (notice.Length > 0 && !Matches(notice, @"\b(?:not|never|won['’]t|instead of|rather than)\b|\?"))
                {
                    Set("Name the new room", destination.Groups["room"].Value);
                    Set("Announce the room change", notice);
                    var reason = Find(@"\b(?:because|due to|as a result of|since|owing to)\s+\w");
                    Set("Give the reason", reason);
                    if (reason == null && sentences.All(s => Matches(s,
                        @"^(?:[\w ]+ (?:will move to|will take place in|is moving to|will be held in) (?:room|lab|classroom|studio) [a-z]?\d+[a-z]?|(?:please )?bring [\w ]{1,32})[.!]?$")))
                        Missing("Give the reason", "Bạn đã nêu phòng mới và đồ cần mang. Thêm “because” rồi giải thích vì sao phải đổi phòng.");
                }
                Set("Name one thing to bring", Find(@"^(?:please )?(?:bring|pack|carry|take along) (?!nothing\b|no\b)\w"));
            }

            if (Has("Name a hobby") && Has("Say where you do it"))
            {
                const string time = @"\b(?:(?:before|after) (?:school|class|work|lunch|dinner)|(?:on |every )?(?:weekend|monday|tuesday|wednesday|thursday|friday|saturday|sunday)s?|(?:in the |every )(?:morning|afternoon|evening)|at (?:night|\d+(?::\d+)?))\b";
                const string place = @"\b(?:at|in|inside|outside|near|by|on)\s+(?:(?:my|our|the|a|an) )?(?:[\w-]+ ){0,2}(?:home|gym|park|pool|school|hall|club|court|library|studio|field|garden|room|beach|centre|center)\b";
                string when = Find(time);
                string where = Find(place);
                if (when != null && !Matches(when, @"\b(?:never|not|don['’]t)\b"))
                    Set("Say when you do it", when);
                if (where != null && !Matches(where, @"\b(?:never|not|don['’]t)\b"))
                    Set("Say where you do it", where);
                else if (where == null && sentences.Length == 1 && when != null &&
                    Matches(Regex.Replace(when, time, "", English).Trim(' ', '.', '!'),
                        @"^I (?:play [\w-]+|swim|run|dance|draw|paint|sing|read|skate)$"))
                    Missing("Say where you do it", "Bạn đã nói thời gian bằng cụm “" + Regex.Match(when, time, English).Value + "”. Hãy nêu thêm nơi bạn thực hiện hoạt động, chẳng hạn “at the gym” hoặc “in the park” nếu phù hợp.");
            }

            if (Has("Explain a benefit of free classes") && Has("Recommend a policy and explain why"))
            {
                string policy = Find(@"^(?:I|we) (?:would|recommend|suggest|propose|support|should)\b.+\b(?:because|so|since|to (?:help|keep|reach|make|reduce|limit|allow|support|encourage|avoid|increase))\b.+");
                string expense = Find(@"\b(?:would|could|may|might|will) (?:need|require|have to hire) (?:another|more|extra|additional)\s+\w");
                if (policy != null && !Matches(policy, @"\b(?:not|never|cannot|shouldn['’]t)\b")) Set("Recommend a policy and explain why", policy);
                if (expense != null) Set("Explain a cost or drawback", expense);
                string benefit = Find(@"\b(?:free (?:classes|courses|sessions|lessons)|free tuition)\s+(?:(?:would|could|can|will) )?(?:let|allow|welcome|help|enable|encourage|attract)\b.+");
                if (benefit != null) Set("Explain a benefit of free classes", benefit);
                if (sentences.Length == 2 && policy != null && expense != null && policy != expense &&
                    Matches(policy, @"\b(?:stay within|balance|protect|limit|control|keep within)\b.*\b(?:budget|expenses|costs)\b") &&
                    !Matches(response, @"\b(?:access|afford\w*|join|help|enable|benefit\w*|welcome|inclusion|participat\w*|learn\w*|low.income|allow|reach|save\w*)\b"))
                    Missing("Explain a benefit of free classes", "Bạn đã nêu nhu cầu nhân sự và cách giữ ngân sách. Hãy nói thêm ai được lợi từ việc miễn phí và họ có thể làm gì nhờ đó.");
                if (sentences.Length == 2 && policy != null && benefit != null && benefit != policy && expense == null &&
                    Matches(policy, @"\b(?:to reach|so (?:that )?they can join|to help)\b") &&
                    !Matches(response, @"\b(?:but|yet|although|however|cost\w*|lose|loss|fee\w*|revenue|staff\w*|budget|risk\w*|less|fewer|limit\w*|need\w*|require\w*|pay|fund\w*|shortage|strain|overcrowd\w*|expense\w*|burden)\b"))
                    Missing("Explain a cost or drawback", "Bạn đã nêu lợi ích và đề xuất miễn phí. Cần nói thêm một bất lợi, chẳng hạn khoản học phí bị mất sẽ ảnh hưởng đến trung tâm thế nào.");
            }

            bool access = Has("Distinguish formal eligibility from practical access");
            bool attendance = Has("Propose a fairer comparison");
            if ((access || attendance) && Has("Address an objection"))
            {
                const string objection = "Address an objection";
                const string test = "Propose a test for fairness";
                string reply = sentences.FirstOrDefault(SupportsCounterargument);
                if (reply == null)
                {
                    for (int i = 1; i < sentences.Length; i++)
                    {
                        string pair = sentences[i-1] + " " + sentences[i];
                        if (pair.Length <= 240 && response.Contains(pair) && SupportsCounterargument(pair))
                        {
                            reply = pair;
                            break;
                        }
                    }
                }
                if (reply != null) Set(objection, reply);
                string measure = sentences.FirstOrDefault(SupportsFairnessTest);
                if (access)
                {
                    string distinction = Find(@"\b(?:everyone|identical|same|equal|formal|open)\b.+\b(?:but|yet|whereas|although)\b.+\b(?:time|access|resources|computer|childcare|transport|barriers?|struggle)\b");
                    if (distinction == null && sentences.Length >= 2 &&
                        Matches(sentences[0], @"\bformal\b.+\b(?:apply|eligible|form|application|everyone)\b") &&
                        Matches(sentences[1], @"\b(?:practical|real|actual)\b.+\b(?:time|transport|internet|childcare|resources|money)\b"))
                    {
                        string pair = sentences[0] + " " + sentences[1];
                        if (pair.Length <= 240 && response.Contains(pair)) distinction = pair;
                    }
                    Set("Distinguish formal eligibility from practical access", distinction);
                    if (measure == null)
                        measure = Find(@"^(?:I|we) (?:would|could|will|should) (?:offer|provide|introduce|trial|pilot) [\w -]{3,60} and compare (?:the )?(?:submission|completion|application|success|participation) rates?[.!]?$");
                    Set(test, measure);
                    if (measure == null && reply != null && sentences.Length == 2 && distinction != null &&
                        !Matches(response, @"\b(?:compar\w*|test\w*|survey\w*|check\w*|rate\w*|monitor\w*|assess\w*|measur\w*|record\w*|count\w*|review\w*|trial\w*|pilot\w*|ask\w*|track\w*|evaluat\w*|data|how many|whether)\b"))
                        Missing(test, "Bạn đã phản hồi ý kiến đối lập. Hãy thêm cách kiểm tra công bằng, chẳng hạn so sánh tỉ lệ hoàn tất hồ sơ giữa hai nhóm có thời gian rảnh khác nhau.");
                    if (reply == null && distinction != null && measure != null && sentences.Length == 2 &&
                        !Matches(response, @"\b(?:claim\w*|argu\w*|say|object\w*|concern\w*|worry|critic\w*|reply|oppos\w*|insist\w*|supporters|admittedly|granted)\b"))
                        Missing(objection, "Bạn đã phân biệt quyền nộp hồ sơ với khả năng thực hiện và đề xuất phép đo. Hãy nêu một phản đối cụ thể rồi trả lời phản đối đó.");
                }
                string comparison = Find(@"^(?:I|we) (?:would|will|should) (?:divide|report|express|compare|calculate)\b.+\b(?:places|capacity|share|percentage|rate|ratio|proportion|size)\b");
                if (attendance) Set("Propose a fairer comparison", comparison);
                if (attendance && reply == null && comparison != null &&
                    !Matches(response, @"\b(?:but|yet|despite|although|however|nevertheless|even so|reply|respond\w*|instead|still|address\w*|answer\w*|overlook\w*|because)\b"))
                {
                    bool stated = Matches(response, @"\b(?:argue|claim|object|say|worry|insist)\b");
                    Missing(objection, stated ?
                        "Bạn đã nêu ý kiến phản đối nhưng chưa giải đáp lo ngại đó. Hãy giải thích vì sao cách so sánh bạn đề xuất vẫn phù hợp." :
                        "Nêu một ý kiến phản đối cách so sánh của bạn rồi giải thích cách khắc phục. Chỉ đưa công thức tính chưa trả lời ý kiến đối lập.");
                }
            }
        }

        // Use the exact learner sentence when the model clips its end or joins unrelated rows.
        private static string FocusQuote(string response, string key, string quote)
        {
            string cue = key switch
            {
                "Give one instruction to visitors" => @"^(?:please )?(?:bring|wear|use|enter|arrive|register|follow|show|take)\b",
                "Ask when the next meeting is" => @"\b(?:when|what time|what day|date)\b",
                "Explain why that activity should come first" => @"\b(?:because|since|so that)\b",
                "Explain the effect of adding bicycle parking" => @"\b(?:parking|racks?)\b",
                "Explain the effect of repairing the path" => @"\b(?:repair\w*|fix\w*|path)\b",
                "Explain how limited awareness could bias the trial result" => @"\b(?:bias\w*|over\w*|under\w*|represent\w*)\b",
                "Distinguish formal eligibility from practical access" => @"\b(?:but|yet|whereas|although)\b",
                _ => null
            };
            if (cue == null || quote.Length < 48) return quote;
            int start = FindWholeQuote(response, quote);
            if (start < 0) return quote;
            foreach (Match m in Regex.Matches(response, @"[^.!?\r\n]+[.!?]?"))
            {
                if (m.Index >= start + quote.Length || m.Index + m.Length <= start) continue;
                string sentence = m.Value.Trim();
                if (sentence.Length > 240 || !Regex.IsMatch(sentence, cue, English)) continue;
                if (key.StartsWith("Explain the effect of ", StringComparison.Ordinal))
                {
                    var clauses = Regex.Split(sentence, @",\s+(?:while|whereas)\s+", English);
                    var clause = clauses.FirstOrDefault(c => Regex.IsMatch(c, cue, English) &&
                        Regex.IsMatch(c, @"\b(?:would|could|will|can|might)\b", English));
                    if (clause != null) return clause;
                }
                return sentence;
            }
            return quote;
        }

        // A missing model row or a duplicate is a technical failure, never learner error.
        // Re-read only short, complete answers. Do not treat a clipped sentence as an omission.
        private static void ReviewShortAnswer(string response, string[] criteria, Idea[] items)
        {
            if (criteria.Length < 2 || response.Length > 480 || string.IsNullOrWhiteSpace(response)) return;
            var parts = Regex.Matches(response, @"[^.!?\r\n]+[.!?]?").Cast<Match>()
                .Select(m => m.Value.Trim()).Where(s => s.Length > 0).ToArray();
            if (parts.Length == 0 || parts.Any(s => s.Length > 240)) return;

            bool Has(string pattern) => Regex.IsMatch(response, pattern, English);
            bool Only(string pattern) => parts.All(s => Regex.IsMatch(s, pattern, English));
            for (int i = 0; i < items.Length; i++)
            {
                Idea item = items[i];
                string key = criteria[i];
                if (item.status == "conflict") continue;
                void Omitted(string why)
                {
                    items[i] = new Idea { status = "missing", quote = "", feedback = why };
                }
                void Cite(string pattern)
                {
                    var sentence = parts.FirstOrDefault(s => Regex.IsMatch(s, pattern, English) &&
                        !Regex.IsMatch(s, @"\b(?:never|not|cannot|don['’]t|shouldn['’]t)\b|\?", English));
                    if (sentence != null) items[i] = new Idea { status = "met", quote = sentence };
                }
                switch (key)
                {
                    case "Give one instruction to visitors":
                        Cite(@"^(?:please )?(?:bring|wear|use|enter|arrive|register|follow|show|take|carry|leave|keep)\s+\w");
                        break;
                    case "Acknowledge the impact of the lift outage":
                        Cite(@"\b(?:sorry|apologi[sz]\w*|regret|understand)\b.+\b(?:lift|elevator)\b.+\b(?:kept|prevented|stopped|unable|missed|left|blocked|delayed|stranded)\b");
                        break;
                    case "Offer a remedy":
                        Cite(@"\b(?:we|i)\s+(?:will|can|would like to|are happy to)\s+(?:offer (?:you )?(?:a |an )?)?(?:refund\w*|reimburse\w*|compensate|replacement tickets?|free entry|vouchers?|reschedule)\b");
                        break;
                    case "State when you usually eat it":
                        if (Only(@"^(?:I (?:like|love|enjoy) [\w -]{1,32}|(?:they are|it is) \w+)[.!]?$") &&
                            !Has(@"\b(?:at|before|after|for|during|every|on|in|when|breakfast|lunch|dinner|snack|morning|night|evening)\b"))
                            Omitted("Bạn đã kể món mình thích. Hãy nói thêm thường ăn lúc nào, chẳng hạn “I usually eat it after school.”");
                        break;
                    case "Describe what you did next":
                        // The delay explains the problem. Cite the learner's subsequent action.
                        Cite(@"^(?:(?:then|afterwards|after that|instead|so)[, ]+)?(?:I|we)\s+\w+[^.!?]*\binstead\b|^(?:then|afterwards|after that|instead|so)[, ]+(?:I|we)\s+\w+");
                        if (Only(@"^.{1,50}\b(?:was|got|were) (?:cancelled|canceled|delayed|postponed)(?: because of [\w ]+)?[.!]?$") &&
                            !Has(@"\b(?:then|instead|so|after|decided|and)\b"))
                            Omitted("Bạn đã nói kế hoạch thay đổi. Hãy kể hành động sau đó bằng “I … instead” hoặc “Then we …” ở thì quá khứ.");
                        break;
                    case "Name two distinct items in one room":
                        if (parts.Length <= 2 && Regex.IsMatch(parts[0], @"^(?:a|an|the|my) (?:\w+ ){0,2}\w+ (?:stands|sits|lies|is) (?:beside|under|by|near|next to) the (?:window|door|wall)(?: in (?:my|the) room)?[.!]?$", English) &&
                            (parts.Length == 1 || Regex.IsMatch(parts[1], @"^(?:it is \w+|I like its (?:\w+ )?(?:light|colour|color|size|shape))[.!]?$", English)))
                            Omitted("Bạn đã mô tả một đồ vật và dùng cửa hoặc tường làm mốc vị trí. Hãy nêu thêm một đồ vật khác trong phòng.");
                        break;
                    case "State the day you can meet":
                        if (Has(@"\bplayed\b") && Only(@"^(?:I|we) (?:played|won|lost) [\w ]+[.!]?$") &&
                            !Has(@"\b(?:can|could|meet|free|available|next|tomorrow|would|will|shall|let|and)\b"))
                            Omitted("Ngày đi cùng “played” là ngày đã chơi. Hãy nêu một ngày bạn có thể gặp sắp tới, chẳng hạn “I’m free next Friday.”");
                        break;
                    case "Name an activity before lunch":
                        if (Only(@"^(?:I (?:get|wake) up at [\w: ]{1,15}|I [\w ]+ (?:after (?:lunch|dinner|supper)|in the (?:evening|afternoon)|at night))[.!]?$") &&
                            !Has(@"\b(?:and|before|then)\b"))
                            Omitted("Việc sau bữa ăn không cho biết bạn làm gì từ lúc thức dậy đến trước bữa trưa. Hãy thêm “Before lunch, I …”.");
                        break;
                    case "Ask when the next meeting is":
                        if (!ContainsQuestion(response) && !Has(@"\b(?:when|next|date|schedule|time|details|inform|advise|confirm|wonder)\b") &&
                            Has(@"\b(?:attend|come|make it|miss)\b"))
                            Omitted("Bạn đã báo vắng. Cần hỏi thời điểm buổi tiếp theo, chẳng hạn “When is the next meeting?”");
                        break;
                    case "Explain why you cannot attend":
                        if (Only(@"^(?:I (?:cannot|can['’]t|won['’]t be able to) (?:come|attend|make it)(?: this week)?|when is the next meeting)[.?!]?$"))
                            Omitted("Lời báo vắng và câu hỏi chưa cho biết nguyên nhân. Thêm “because” rồi nêu lý do vắng mặt.");
                        break;
                    case "Choose which activity to do first":
                    case "Explain why that activity should come first":
                        if (Only(@"^(?:we|you) (?:could|can) \w+ [\w ]+ and \w+ [\w ]+[.!]?$") &&
                            !Has(@"\b(?:before|after\w*|first|then|next|begin|start|because|since|so|initially|later|early|prior\w*)\b"))
                            Omitted(key.StartsWith("Choose") ? "“And” chỉ nối hai hoạt động. Dùng “First” để nói rõ hoạt động nào làm trước." :
                                "Hãy giải thích vì sao cần làm việc đó trước, chẳng hạn vì giờ đóng cửa. Dùng “because” để nối lý do.");
                        break;
                    case "Explain how to organise the activity":
                        if (Only(@"^(?:I think )?(?:we should|let['’]s|I recommend) (?:plant(?:ing)? trees|collect(?:ing)? litter)[.!]?$"))
                            Omitted("Bạn đã chọn hoạt động. Hãy thêm cách thực hiện, chẳng hạn chia nhóm, chuẩn bị dụng cụ hoặc hẹn điểm tập trung.");
                        break;
                    case "Name the new location":
                        if (Has(@"\bindoors\b") && Only(@"(?:\b(?:move|moving|moved|held|be) indoors(?: because .+| due to .+)?[.!]?$|^(?:please )?(?:bring|wear) [\w ]+[.!]?$)") &&
                            !Has(@"\b(?:at|inside|in|to the|to our|hall|gym|centre|center|room|school|arena|library|venue)\b"))
                            Omitted("“Indoors” chỉ có nghĩa là trong nhà. Hãy ghi rõ tên nơi diễn ra sự kiện sau “at” hoặc “in”.");
                        break;
                    case "Give the reason for the move":
                        if (Only(@"^(?:(?:the |our )?[\w ]+ (?:is moving|will move|has moved) indoors to (?:the )?[\w ]{1,36}|(?:please )?(?:bring|wear) [\w ]+)[.!]?$") &&
                            !Has(@"\b(?:because|as|since|due|rain\w*|storm\w*|weather|for|avoid|safety|unsafe)\b"))
                            Omitted("Địa điểm mới và hướng dẫn cho khách chưa giải thích việc chuyển vào trong nhà. Nêu nguyên nhân sau “because” hoặc “due to”.");
                        break;
                    case "Explain the effect of adding bicycle parking":
                        if (Has(@"\b(?:repair\w*|path)\b") && !Has(@"\b(?:park\w*|rack\w*|stor\w*|stand\w*|space\w*|the other|second|both|lock\w*)\b") &&
                            Only(@"\b(?:repair\w*|path|resurfac\w*)\b"))
                            Omitted("Bạn đã nói tác dụng của việc sửa đường. Hãy giải thích thêm chỗ đỗ xe đạp sẽ thay đổi điều gì cho người đi xe.");
                        break;

                    case "Explain a cost or drawback":
                        if (Only(@"\b(?:free|tuition|class\w*|course\w*)\b") &&
                            Has(@"\b(?:help\w*|let\w*|easier|welcome|benefit\w*)\b") &&
                            !Has(@"\b(?:but|yet|despite|although|however|could|might|strain|lose|loss|risk\w*|lack\w*|limit\w*|expens\w*|cost\w*|money|revenue|fund\w*|tax\w*|pay\w*|fewer|less|hard\w*|burden\w*|staff\w*|over\w*|crowd\w*|budget\w*|short\w*|reduce\w*|need\w*|require\w*|cannot|not|without|difficulty|difficult|damage\w*)\b"))
                            Omitted("Bạn đã nêu lợi ích của lớp miễn phí. Cần phân tích thêm một bất lợi, chẳng hạn nguồn thu giảm sẽ ảnh hưởng đến việc thuê giáo viên ra sao.");
                        break;
                    case "Recommend a policy and explain why":
                        if (item.status == "unclear")
                        {
                            Cite(@"\b(?:recommend|propose|suggest|support|should)\b.+\b(?:because|as|so that|since|to make|to help)\b");
                            if (Only(@"^(?:free |making .+ free ).+\bbut\b.+[.!]?$") &&
                                !Has(@"\b(?:should|recommend|suggest|propose|prefer|favour|favor|support|let|keep|must|advise|therefore|so|ought|best)\b"))
                                Omitted("Bạn đã cân nhắc hai mặt. Kết luận bằng chính sách bạn chọn và nêu vì sao lợi ích hoặc chi phí đó quyết định lựa chọn của bạn.");
                        }
                        break;
                    case "Interpret the increase in missed appointments":
                        if (item.status == "unclear")
                        {
                            Cite(@"\b(?:absences|no[- ]?shows|missed appointments|nonattendance)\b.*\b(?:suggest\w*|indicate\w*|point\w* to|reflect\w*|imply|signal\w*|because)\b");
                            if (Only(@"\b(?:wait\w*|suggest|investigate|recommend)\b") &&
                                !Has(@"\b(?:miss\w*|fail\w*|absen\w*|attend\w*|no[- ]?show\w*|skip\w*|stay\w*|increase\w*|rise|ris\w*|more(?! efficient)|fewer|nonattendance|empty|unused)\b"))
                                Omitted("Bạn đã nhận xét thời gian chờ. Hãy giải thích riêng vì sao số lượt lỡ hẹn tăng và phân biệt giả thuyết với kết luận.");
                        }
                        break;
                    case "Recommend what to investigate next":
                    case "Propose a fairer follow-up":
                        if (Only(@"\b(?:suggest\w*|indicate\w*|reflect\w*|may|could|might|imply|mean\w*)\b") &&
                            !Has(@"\b(?:recommend\w*|should|need\w*|must|next|further|follow\w*|propos\w*|would|ought|us|we|let|try|ask\w*|compar\w*|measur\w*|research\w*|investigat\w*|analys\w*|analyz\w*|check\w*|test\w*|contact\w*|survey\w*|examin\w*|review\w*|study|interview\w*|invit\w*|recruit\w*|sampl\w*|repeat\w*|monitor\w*|track\w*|explor\w*|collect\w*|select\w*|random\w*|whether|suggest (?:that|a|\w+ing))\b"))
                            Omitted(key.StartsWith("Recommend") ? "Bạn đã diễn giải số liệu. Hãy đề xuất kiểm tra dữ liệu nào tiếp theo để xác minh nguyên nhân lỡ hẹn." :
                                "Bạn đã chỉ ra thiên lệch. Hãy đề xuất cách chọn người tham gia lần sau để cả người chưa nghe về thử nghiệm cũng có cơ hội được hỏi.");
                        break;
                    case "Address a counterargument":
                    case "Address an objection":
                        if (item.status == "unclear" && items.All(x => string.IsNullOrEmpty(x.misplacedObjection)) &&
                            parts.Any(s => Regex.IsMatch(s, @"^(?:compare|report|publish|measure|present|show)\b", English)) &&
                            !Has(@"\b(?:critic\w*|support\w*|argu\w*|claim\w*|objection\w*|concern\w*|opponent\w*|say|some|others|counter\w*|object|although|while|granted|admittedly|despite|may|might|reply|worry|insist\w*)\b"))
                            Omitted("So sánh hai mặt rồi đề xuất giải pháp chưa phải là phản biện. Nêu một lập luận đối lập cụ thể và trả lời lập luận ấy.");
                        break;
                    case "Propose less distorted reporting":
                        if (item.status == "unclear")
                        {
                            Cite(@"^(?:please |we should )?(?:report|publish|display|show|present|provide)\b.+\b(?:separately|alongside|by group|uncertainty|context|intervals|breakdown)\b");
                            if (Only(@"\b(?:score|ranking|compar\w*|simplicity|table|supporters|advocates)\b") &&
                                !Has(@"\b(?:report\w*|publish\w*|add\w*|includ\w*|releas\w*|present\w*|provid\w*|break\w*|display\w*|show\w*|alongside|separat\w*|dashboard|should|recommend\w*|instead|use|give|replace|pair\w*|supplement\w*|prefer\w*|would|could|offer\w*|list|post|need\w*|attach\w*|share\w*)\b"))
                                Omitted("Bạn đã nêu hạn chế của điểm tổng. Hãy đề xuất cách công bố kết quả, chẳng hạn tách mức đạt hiện tại khỏi mức tiến bộ.");
                        }
                        break;
                    case "Describe how the plan changed":
                        Cite(@"\b(?:cancelled|canceled|delayed|postponed|closed)\b");
                        break;
                    case "Suggest a way a beginner can practise":
                        if (Only(@"^(?:(?:learn to|try|I recommend) [\w ]{1,22}|it (?:can|could|will|helps?|saves?) [\w ]{1,36})[.!]?$") &&
                            !Has(@"\b(?:practi\w*|by|daily|every|using|with|start\w*|lesson\w*|exercise\w*|watch\w*|repeat\w*)\b"))
                            Omitted("Bạn đã giải thích lợi ích. Thêm một bài tập cụ thể mà người mới có thể tự làm và cách bắt đầu.");
                        break;
                    case "Give a way to measure the result":
                        // A pilot duration alone does not define a measurable outcome.
                        if ((item.status == "unclear" || items.Where((_, j) => criteria[j] == "Propose a pilot change")
                                .Any(pilot => pilot.status == "met" && pilot.quote.TrimEnd('.', '!', ' ') == item.quote.TrimEnd('.', '!', ' '))) &&
                            Has(@"\b(?:trial|test|pilot|try)\b") &&
                            !Has(@"\b(?:compar\w*|data|record\w*|check\w*|ask\w*|count\w*|number|measur\w*|monitor\w*|track\w*|review\w*|evaluat\w*|assess\w*|survey\w*|rate\w*|report\w*|feedback|whether|if|see|success\w*|before|after)\b"))
                            Omitted("Bạn đã đề xuất thử nghiệm. Nêu một chỉ số và cách đánh giá, chẳng hạn so sánh số lượt đi trễ trước và sau khi đổi lịch.");
                        break;
                    case "Explain a way to prevent a repeat":
                        Cite(@"\b(?:will|shall|plan to|intend to)\s+(?:check|test|inspect|service|monitor)\s+(?:the |our |all )?(?:lifts?|elevators?)\b.*\b(?:daily|regularly|weekly|each|every|before|prior to|prevent)\b");
                        if (Only(@"\b(?:apologi\w*|sorry|refund\w*|reimburse\w*|compensat\w*)\b") &&
                            !Has(@"\b(?:future|prevent(?!ed\b)\w*|check\w*|maint\w*|repair\w*|ensure\w*|inspect\w*|train\w*|update\w*|warn\w*|notify|alert\w*|inform\w*|regular\w*|daily|next|again|before|and)\b"))
                            Omitted("Hoàn tiền giải quyết thiệt hại lần này. Hãy thêm một biện pháp để lần sau khách được biết trước nếu thang máy hỏng.");
                        break;
                    case "Explain how to write the follow-up agreement":
                        if (Only(@"\b(?:can|may|could|might|allows?|enables?)\b") && Has(@"\b(?:ambigu\w*|vague|unclear)\b") &&
                            !Has(@"\b(?:should|must|need\w*|draft\w*|writ\w*|follow\w*|clari\w*|defin\w*|assign\w*|specif\w*|list|record\w*|include\w*|add|set|agree\w*|document\w*|responsib\w*|deadline\w*|detail\w*|obligation\w*|commit\w*)\b"))
                            Omitted("Bạn đã phân tích lợi ích và rủi ro của cách nói mơ hồ. Hãy nêu cách viết thỏa thuận tiếp theo để các bên hiểu giống nhau về trách nhiệm và thời hạn.");
                        break;
                }
            }
        }

        // The model can shift quotes by one row or invent a continuation. Only use evidence
        // present in the answer. Do not turn ambiguous paraphrases into an automatic failure.
        private static void VerifyEvidence(string response, string[] criteria, Idea[] items)
        {
            string[] sentences = Regex.Matches(response, @"[^.!?\r\n]+[.!?]?").Cast<Match>()
                .Select(m => m.Value.Trim()).Where(s => s.Length > 0 && s.Length <= 240).ToArray();
            const string reason = @"\b(?:because|since|due to|owing to|as a result of|on account of|caused by|so that)\b";
            const string venue = @"\b(?:hall|gym(?:nasium)?|arena|cent(?:re|er)|studio|school|stadium|auditorium|theat(?:re|er)|room|library|court|pavilion|pool|museum|clubhouse|hotel|church|cafeteria|tent|warehouse|hangar|lobby|complex)\b";
            const string instruction = @"^(?:please\s+)?(?:bring|wear|use|enter|arrive|register|check in|meet|leave|follow|take|show|keep|remember|avoid|park|carry|sign in)\b";
            for (int i = 0; i < criteria.Length; i++)
            {
                string key = criteria[i];
                var item = items[i];
                if (item.status == "conflict") continue;
                void Recover(string pattern)
                {
                    string sentence = sentences.FirstOrDefault(s => Regex.IsMatch(s,pattern,English));
                    if (sentence != null) items[i] = new Idea {status="met",quote=sentence};
                    else if (item.status=="met") items[i]=Unclear();
                }
                if (key=="Choose which activity to do first" || key=="Explain why that activity should come first")
                {
                    const string order=@"\b(?:first|before|start|begin|initially|earlier|then|afterwards|followed by|next|priorit\w*)\b";
                    const string cause=@"\b(?:because|since|as|so|reason|closes?|opens?|avoid|otherwise|to beat|to catch|to make sure)\b";
                    if(!Regex.IsMatch(response,order,English))
                        items[i]=Unclear();
                    else if(item.status=="met" && !Regex.IsMatch(item.quote,key.StartsWith("Choose")?order:cause,English))
                        items[i]=Unclear();
                }
                else if(key=="Choose a priority and justify it" && item.status=="met" &&
                        !Regex.IsMatch(item.quote,@"\b(?:first|priority|prefer|priorit\w*|because|since|rather than|more important)\b",English))
                    Recover(@"\b(?:priority|priorit\w*|first|prefer|would|should)\b.+\b(?:because|since|safer|more important|matters more)\b");
                else if(key=="Recommend what to investigate next" && item.status=="unclear")
                    Recover(@"\b(?:suggest|recommend|should|would|propose)\b[^.!?]{0,64}\b(?:investigat|check|compar|examin|survey|analys|analyz|research|audit|track)\w*\b");
                else if(key=="Propose a test for fairness" && item.status=="unclear" && string.IsNullOrEmpty(item.misplacedObjection))
                {
                    string test=sentences.FirstOrDefault(SupportsFairnessTest);
                    if(test!=null)items[i]=new Idea {status="met",quote=test};
                }
                else if (key == "Explain why you cannot attend" || key == "Give the reason for the move")
                {
                    if (item.status=="met" && !Regex.IsMatch(item.quote,reason,English) &&
                        (ContainsQuestion(item.quote) || Regex.IsMatch(item.quote,instruction+"|"+venue,English) ||
                        Regex.IsMatch(item.quote,@"\b(?:cannot|can't|won't|unable to)\s+(?:come|attend|make it)\b", English)))
                        Recover(reason);
                }
                else if (key=="Name the new location" && item.status=="unclear")
                    Recover(@"\b(?:meet|move|moved|moving|take place|held|venue|location|relocated)\b[^.!?]{0,95}"+venue);
                else if (key=="Give one instruction to visitors" && item.status=="unclear")
                    Recover(instruction);
                else if (key=="Interpret the increase in missed appointments" && item.status=="met" &&
                    !Regex.IsMatch(item.quote,@"\b(?:absen\w*|miss\w*|no[- ]?shows?|nonattendance|non-attendance|did not attend|fail\w* to attend)\b",English))
                    items[i]=Unclear();
                else if (key=="Recommend a policy and explain why" && item.status=="met" &&
                    !Regex.IsMatch(item.quote,@"\b(?:recommend|advise|propose|suggest|should|would|policy|favour|favor|support|prefer|best option)\b",English))
                    items[i]=Unclear();
                else if (key=="Address a counterargument" && item.status=="unclear")
                {
                    string sentence=sentences.FirstOrDefault(SupportsCounterargument);
                    if(sentence!=null) items[i]=new Idea {status="met",quote=sentence};
                }
            }
        }

        private static Idea Check(Idea item, string response, string requirement)
        {
            string quote = item.quote?.Trim() ?? "";
            // Reconstruct only explicit invitations and proposals from the learner's own words.
            if (item.status == "met" && requirement == "Invite the friend to play a game")
            {
                Match invite = Regex.Match(response, DirectInvitation, English);
                if (invite.Success) return new Idea { status = "met", quote = invite.Value.Trim() };
                if (Regex.IsMatch(quote, @"\b(?:not free|can['’]t meet|cannot meet|works for me)\b", English))
                    return Unclear();
            }
            if (item.status == "met" && requirement == "State the day you can meet" &&
                !Regex.IsMatch(response, DayPattern, English) &&
                Regex.IsMatch(response, @"^\s*" + PlayRequest + @"[?!.]?\s*$", English))
                return new Idea { status = "missing", quote = "" };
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
                    if (start < 0)
                    {
                        // A fabricated excerpt cannot be shown. Only a self-contained, explicit
                        // proposal in the original answer can supply substitute evidence.
                        if (item.status == "met" && requirement == "State the day you can meet")
                            return CheckMeetingDay(response, -1, "") ?? Unclear();
                        return Unclear();
                    }
                    if (item.status == "met" && RejectsBeginnerEvidence(requirement, ContainingSentence(response, start)))
                    {
                        if (requirement == "Invite the friend to play a game" && !ContainsQuestion(response) &&
                            !Regex.IsMatch(response, @"\b(?:let['’]s|join|how about|what about|fancy|invite|would you|shall we|want to|come|can we|we could|we should)\b", English))
                            return new Idea { status = "missing", quote = ContainingSentence(response, start) };
                        return Unclear();
                    }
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
                    {
                        string sentence=ContainingSentence(response,start);
                        if (sentence.Length>240 || !SupportsCounterargument(sentence)) return Unclear();
                        quote=sentence;
                    }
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
                    if (item.status == "met" && requirement == "Name the new location" &&
                        !Regex.IsMatch(quote, @"\b(?:hall|gym(?:nasium)?|arena|centre|center|studio|school|stadium|auditorium|theatre|theater|room|library|court|pavilion|pool|building|campus|venue|street|road|park|museum|fieldhouse|clubhouse|hotel|plaza|church|cafeteria|tent|warehouse|hangar|lobby|complex)\b|\b(?:at|inside|to|in)\s+(?:the\s+)?(?-i:[A-Z][\p{L}'-]+)", English))
                        return Unclear();
                    if (item.status == "met" && requirement == "Recommend what to investigate next" &&
                        !Regex.IsMatch(quote, @"\b(?:investigat|examin|review|compar|research|check|explor|ask|survey|interview|stud|analys|analyz|assess|test|look into|find out|audit|monitor|measur|collect|track)\w*\b", English))
                        return Unclear();
                    if (item.status == "met" && requirement == "Propose less distorted reporting" &&
                        !Regex.IsMatch(quote, @"\b(?:publish|show|provid|display|present|releas|report|break down|disaggregat|replac|includ|supplement|pair|add|dashboard|instead|alongside|separately)\w*\b", English))
                        return Unclear();
                    if (item.status == "met" && requirement == "Explain a cost or drawback" &&
                        !Regex.IsMatch(quote, @"\b(?:but|however|risk\w*|cost\w*|loss|lost|lose|less|fewer|strain\w*|burden|expense|staffing|shortage|limit\w*|drawback|downside|overcrowd\w*)\b",
                            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
                        return Unclear();
                    if (item.status == "met" && requirement == "State the day you can meet")
                    {
                        Idea correction = CheckMeetingDay(response, start, quote);
                        if (correction != null) return correction;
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
                    @"\b(?:after lunch|after dinner|after supper|in the afternoon|in the evening|at night)\b", options) &&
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
                @"\b(?:(?:some|others|critics|opponents|supporters|advocates|proponents|people|they)\s+(?:(?:may|might|could|would)\s+)?(?:say|argue|object|claim|worry|point out|value|maintain|contend|insist)|(?:one|an|a|the)\s+(?:possible\s+)?(?:objection|counterargument|concern))\b",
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

        private const RegexOptions English = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
        private const string PlayRequest =
            @"(?:would you like to|can you|shall we|let['’]s|(?:do you )?want to) play " +
            @"(?:(?:a |an )?(?:board game|game(?: of [a-z]+)?|cards|chess|tennis|football|dominoes|badminton|volleyball|basketball|soccer)|again)(?: with me)?";
        private const string DirectInvitation =
            @"(?:^|(?<=[.!?]))\s*(?:(?:hey|hi|hello)(?: [\p{L}'-]+)?,\s*)?" +
            PlayRequest + @"(?: (?:on |this |next )?" + DayPattern + @")?(?:[.!?]|$)";
        private const string ExplicitProposal =
            @"^(?:(?:this |next )?" + DayPattern + @" works(?: for me)?|" +
            PlayRequest + @" (?:on |this |next )?" + DayPattern + @")$";
        private const string DayPattern = @"\b(?:monday|tuesday|wednesday|thursday|friday|saturday|sunday|today|tomorrow)\b";

        // Check the context of the quoted day, including words before the model's excerpt.
        private static Idea CheckMeetingDay(string response, int start, string quote)
        {
            MatchCollection days = Regex.Matches(response, DayPattern, English);
            bool cited = false, otherCandidate = false, hasPast = false;
            string evidence = null, proposal = null;
            foreach (Match day in days)
            {
                string clause = MeetingClause(response, day.Index);
                if (clause.Length == 0) return Unclear();
                string before = response.Substring(0, day.Index);
                bool historical = Regex.IsMatch(before, @"\b(?:last|previous|past)\s*$", English) ||
                    (Regex.IsMatch(clause, @"\b(?:met|played|went|was|were|had a game|yesterday|ago)\b", English) &&
                     !Regex.IsMatch(clause, @"\b(?:tomorrow|next|can|could|shall|would|will|let['’]s|works|free to meet)\b", English));
                bool unavailable = Regex.IsMatch(before, @"\b(?:not|except)\s+(?:on\s+)?$", English) ||
                    Regex.IsMatch(clause,
                        @"\b(?:(?:can['’]t|cannot|can not|won['’]t|will not)\s+(?:meet|make it|come|play|do|be free|be available|on)|unavailable|not free|not available|(?:am|is|are|['’]m) busy)\b",
                        English);
                bool inQuote = day.Index >= start && day.Index + day.Length <= start + quote.Length;
                if (inQuote)
                {
                    cited = true;
                    if (historical || unavailable) evidence = clause;
                    hasPast |= historical;
                }
                if (!historical && !unavailable)
                {
                    otherCandidate = true;
                    if (Regex.IsMatch(clause, ExplicitProposal, English))
                        proposal = clause;
                }
            }
            if (proposal != null && (evidence != null || !cited))
                return new Idea { status = "met", quote = proposal };
            if (start >= 0 && !cited && days.Count == 1 && !otherCandidate && Regex.IsMatch(response, @"\blast\s+" + DayPattern, English))
            {
                hasPast = true;
                evidence = MeetingClause(response, days[0].Index);
            }
            if (!cited && evidence == null) return Unclear();
            if (evidence == null) return null;
            // A separate proposal may still be valid even if the cited date isn't.
            if (otherCandidate) return Unclear();
            return new Idea
            {
                status = hasPast ? "missing" : "conflict",
                quote = evidence,
                feedback = hasPast ? "Bạn kể về thời điểm đã qua. Hãy nêu ngày bạn có thể gặp, chẳng hạn “I can meet next Monday.”" :
                    "Bạn nói mình không rảnh vào ngày này. Hãy đề xuất một ngày khác."
            };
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
            [NonSerialized] public string misplacedObjection, feedback;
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
