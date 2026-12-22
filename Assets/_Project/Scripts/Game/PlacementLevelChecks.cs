using System;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal enum PlacementSection { Listening, Speaking, Reading, Writing }
    internal enum PlacementMark { Unanswered, NotAssessed, NeedsPractice, MeetsTask }

    internal sealed class PlacementForm
    {
        internal readonly string AudioScript, ListeningPrompt, ReadingPrompt, SpeakingPrompt;
        internal readonly string[] ListeningOptions, ReadingOptions;
        internal readonly int ListeningAnswer, ReadingAnswer;
        internal readonly WritingTask Writing;

        internal PlacementForm(string audioScript, string listeningPrompt, int listeningAnswer, string[] listeningOptions,
            string readingPrompt, int readingAnswer, string[] readingOptions, string speakingPrompt, WritingTask writing)
        {
            AudioScript = audioScript;
            ListeningPrompt = listeningPrompt;
            ListeningAnswer = listeningAnswer;
            ListeningOptions = listeningOptions;
            ReadingPrompt = readingPrompt;
            ReadingAnswer = readingAnswer;
            ReadingOptions = readingOptions;
            SpeakingPrompt = speakingPrompt;
            Writing = writing;
        }
    }

    internal static class PlacementLevelChecks
    {
        internal const int FormCount = 3;
        internal const string FormKey = "EnglishAdventure.Placement.Form";
        private static readonly Lazy<AgePacks> ThirdForms = new Lazy<AgePacks>(() => Load("PlacementThird", 18));
        internal static string Audio(EnglishLevel level, int form) => "Placement" + level + (form + 1);
        private static readonly Lazy<AgePacks> ChildPacks = new Lazy<AgePacks>(() => Load("PlacementChild"));
        private static readonly Lazy<AgePacks> TeenPacks = new Lazy<AgePacks>(() => Load("PlacementTeen"));

        internal static PlacementForm GetForAge(AgeBand age, EnglishLevel level, int form)
        {
            if (form < 0 || form >= FormCount) return null;
            if (form == 2)
            {
                string groupName = (age == AgeBand.PreferNotToSay ? AgeBand.Adult : age).ToString();
                return Array.Find(ThirdForms.Value?.packs ?? Array.Empty<AgePack>(),
                    p => p != null && p.age == groupName && p.level == level.ToString())?.ToForm();
            }
            AgePacks group = age switch
            {
                AgeBand.Child => ChildPacks.Value,
                AgeBand.Teen => TeenPacks.Value,
                _ => null,
            };
            if (age == AgeBand.Child || age == AgeBand.Teen)
                return group?.packs[(int)level * Forms.GetLength(1) + form]?.ToForm();
            return Forms[(int)level, form];
        }

        internal static string AudioForAge(AgeBand age, EnglishLevel level, int form) => age switch
        {
            AgeBand.Child => "PlacementChild" + level + (form + 1),
            AgeBand.Teen => "PlacementTeen" + level + (form + 1),
            _ => Audio(level, form),
        };

        internal static string RotationKey(AgeBand age) => age == AgeBand.Adult ? FormKey : FormKey + "." + age;

        internal static int TakeForm(AgeBand age, EnglishLevel level)
        {
            // Use the old age-wide cursor as the starting point for each untouched level.
            string legacy = RotationKey(age);
            string key = legacy + "." + level;
            int current = LearnerPrefs.GetInt(key, LearnerPrefs.GetInt(legacy));
            if (current < 0 || current >= FormCount) current = 0;
            LearnerPrefs.SetInt(key, (current + 1) % FormCount);
            LearnerPrefs.Save();
            return current;
        }

        private static AgePacks Load(string resource, int expected = 12)
        {
            TextAsset data = Resources.Load<TextAsset>(resource);
            if (data == null) return null;
            AgePacks forms = JsonUtility.FromJson<AgePacks>(data.text);
            return forms?.packs?.Length == expected ? forms : null;
        }

        [Serializable] private sealed class AgePacks { public AgePack[] packs; }
        [Serializable] private sealed class AgePack
        {
            public string age, level;
            public string audioScript, listeningPrompt, readingPrompt, speakingPrompt, writingGenre, writingPrompt;
            public int listeningAnswer, readingAnswer, minimum, maximum;
            public string[] listeningOptions, readingOptions;

            internal PlacementForm ToForm() => new PlacementForm(audioScript, listeningPrompt, listeningAnswer, listeningOptions,
                readingPrompt, readingAnswer, readingOptions, speakingPrompt,
                new WritingTask(writingGenre, writingPrompt, "", "", minimum, maximum));
        }

        internal static bool MeetsBand(PlacementMark[] marks) =>
            marks.Length == 4 && Array.TrueForAll(marks, mark => mark == PlacementMark.MeetsTask);

        private static readonly PlacementForm[,] Forms =
        {
            {
                new PlacementForm(
                    "The music lesson is in room three. Bring a pencil. You do not need a notebook.",
                    "What should you bring?", 1, new[] { "A notebook", "A pencil", "A bag" },
                    "The pool opens at ten on Sunday. It closes at four.\nWhen does the pool open on Sunday?", 0,
                    new[] { "At ten", "At four", "At two" },
                    "Tell us about your morning. Say when you get up and one thing you do before lunch.",
                    new WritingTask("Tin nhắn", "Text a friend. Invite them to play a game and say which day you can meet.",
                        "Invite a friend to play; name a day.", "", 8, 30)),
                new PlacementForm(
                    "Your blue jacket is on the chair. The red one is on the bed.",
                    "Where is the blue jacket?", 2, new[] { "Under the bed", "By the door", "On the chair" },
                    "Free fruit in the kitchen today. Take one apple or one banana.\nHow much fruit can each person take?", 1,
                    new[] { "Two pieces", "One piece", "Three pieces" },
                    "Describe a room you know. Name two things in the room and say where one is.",
                    new WritingTask("Miêu tả", "Write about food you like. Name a food and say when you usually eat it.",
                        "Name a food; say when you eat it.", "", 8, 30))
            },
            {
                new PlacementForm(
                    "We planned to meet outside the cinema at six, but my bus is late. Can we meet inside at half past six instead?",
                    "Where and when will they meet if the friend agrees?", 2, new[] { "Outside at six", "Inside at six", "Inside at half past six" },
                    "Jamie ordered a raincoat online. It was too small, so the shop offered a larger one or a refund. Jamie chose the refund because the trip was the next day.\nWhy did Jamie ask for the money back?", 0,
                    new[] { "There was little time before the trip.", "The shop had no larger coat.", "The coat cost too much." },
                    "A friend is visiting your town for the afternoon. Suggest two things to do and explain which one to do first.",
                    new WritingTask("Email xin phép", "Email a club leader to say you cannot come this week. Explain why and ask when the next meeting is.",
                        "Address the leader; explain your absence; ask about the next meeting.", "", 20, 60)),
                new PlacementForm(
                    "The park tour goes ahead even if it rains. The guide will wait by the main gate, not at the cafe. If you arrive late, go straight to the lake.",
                    "Where should someone who arrives late go?", 1, new[] { "The cafe", "The lake", "The main gate" },
                    "Nora borrowed a bike for the weekend. The front light stopped working on Saturday, so she rode home before dark. She returned the bike on Sunday and told the owner about the light.\nWhy did Nora leave early?", 2,
                    new[] { "She had to return the bike on Saturday.", "The owner called her.", "She wanted to ride home in daylight." },
                    "Tell us about a day that did not go as planned. Say what changed and what you did next.",
                    new WritingTask("Kể chuyện", "Write about a time you helped someone. Say what they needed, what you did and how it ended.",
                        "Describe a need, your action and the outcome.", "", 20, 65))
            },
            {
                new PlacementForm(
                    "Saturday's clean-up will start at the east entrance. We have enough gloves, but the water tap by the field is broken. Please bring a full bottle.",
                    "Why should volunteers bring water?", 0, new[] { "They cannot refill at the field tap.", "The start time is earlier.", "The entrance has changed." },
                    "A repair club used to throw broken devices away. Now volunteers teach visitors to fix them. The club accepts only one item per visitor because each repair may take an hour.\nWhy does the club limit how many items people bring?", 1,
                    new[] { "Most visitors lack tools.", "The volunteers need time for each item.", "The club no longer repairs devices." },
                    "Your group can spend one afternoon planting trees or collecting litter. Recommend one option and explain how you would organise it.",
                    new WritingTask("Thông báo", "Write a notice saying a community sports event will move indoors. Give a reason, the new location and one instruction for visitors.",
                        "Announce the change; give its reason and location; tell visitors what to do.", "", 32, 85)),
                new PlacementForm(
                    "I liked the first half of the concert. The singer was easy to hear, even from the back. After the interval the drums got so loud that I could hardly hear the words.",
                    "What changed after the interval?", 2, new[] { "The singer moved to the back.", "The audience got quieter.", "The drums made the words difficult to hear." },
                    "The evening cooking course filled quickly after the centre started offering child care. The price and the teacher stayed the same. Staff want to try the same service on another evening.\nWhat probably helped more people attend?", 0,
                    new[] { "Care for their children", "A lower fee", "A different teacher" },
                    "Recommend a useful skill to learn outside class. Say why it is useful and suggest how a beginner could practise.",
                    new WritingTask("Đánh giá", "Review a public place you have used. Describe a strength and a weakness, then say who would benefit from visiting it.",
                        "Give one strength, one weakness and a suitable audience.", "", 32, 90))
            },
            {
                new PlacementForm(
                    "The new booking app did shorten queues, but it cannot be our only option. When the network went down, staff could not retrieve any of the appointments. I would keep a daily list at reception.",
                    "What change does the speaker recommend?", 1, new[] { "Abandon the booking app.", "Keep a backup at reception.", "Ask everyone to book online." },
                    "The Town Hall extended its hours to attract people who work late. The trial attracted many first-time visitors, but most came during previously quiet afternoons. The team is reconsidering whether evening staffing is the best use of funds.\nWhich observation weakens the case for more evening hours?", 2,
                    new[] { "There were no first-time visitors.", "The trial reduced afternoon attendance.", "Many new visitors came in the afternoon." },
                    "Your community can repair a rough cycle path or add more bicycle parking. Compare the effects of both options and justify a priority.",
                    new WritingTask("Bài lập luận", "Should a community centre make some classes free? Weigh a benefit and a cost, then defend a policy.",
                        "State a position; weigh a benefit and a cost; justify a policy.", "", 42, 115)),
                new PlacementForm(
                    "Having the lessons recorded makes revision easier. My problem is that the discussion disappears when everybody watches alone. Could we use the videos for preparation and keep one session each week for questions?",
                    "What does the speaker want to preserve?", 0, new[] { "Live opportunities for discussion", "A fully recorded course", "The existing number of lectures" },
                    "A town tried smaller recycling containers. Missed collections fell, but complaints rose on streets with many flats. Residents there often had nowhere to leave extra material. The council plans to keep the new containers while making separate arrangements for those streets.\nWhat is the council's approach?", 1,
                    new[] { "Return to the old scheme everywhere.", "Keep the reform and address a local problem.", "Make all streets follow one rule." },
                    "A school wants to replace its printed newsletter with an online version. Discuss one advantage and a risk, then propose a practical safeguard.",
                    new WritingTask("Thư đề xuất", "Email a bus company about unreliable evening services. Explain the impact, suggest a pilot change and say how it could be evaluated.",
                        "Explain the impact; propose a trial; suggest a measure.", "", 42, 115))
            },
            {
                new PlacementForm(
                    "The survey does suggest the trial was well received. What it cannot tell us is whether the trial brought people back: the questionnaires were handed out during opening week, before anyone had even had a chance to return.",
                    "Which conclusion is the speaker questioning?", 2, new[] { "The trial took place.", "Visitors could complete the survey.", "The trial encouraged repeat visits." },
                    "Making an archive searchable is an achievement, but the catalogue uses the names given by the institutions that collected its objects. Descendants may recognise the objects under different names. The editor calls the catalogue incomplete even though each object has a record.\nWhat does 'incomplete' refer to here?", 0,
                    new[] { "The range of perspectives represented", "The number of records", "The ability to search online" },
                    "A trial was popular with people who signed up, but many other people never heard about it. Explain the limitation and propose a fairer follow-up.",
                    new WritingTask("Báo cáo", "A new appointment system reduced the average wait but increased missed appointments. Write a report that interprets both findings and recommends what to investigate next.",
                        "Interpret both findings; identify a limitation; recommend a next step.", "", 50, 130)),
                new PlacementForm(
                    "I am happy to fund the translation itself. I am less convinced that counting downloads will establish whether people could actually use the instructions. A brief follow-up with new readers would tell us far more.",
                    "What distinction is the speaker drawing?", 1, new[] { "Between print and online publication", "Between obtaining instructions and understanding them", "Between first drafts and completed translations" },
                    "A review praises a theatre for selling more cheap tickets but notes that the seats are usually released on the morning of each show. The author argues that flexibility is effectively part of the ticket price.\nWhat does the author mean?", 2,
                    new[] { "Ticket charges depend on the seat.", "Customers can pay extra to arrive late.", "People unable to plan at short notice still face a barrier." },
                    "Two news outlets quote the same figure but draw different conclusions. Explain how an audience could evaluate the claims and give a concrete example.",
                    new WritingTask("Phản hồi chính thức", "Respond to a complaint about a venue advertising step-free access when its lift was out of service. Acknowledge the impact, offer a remedy and explain a preventive measure.",
                        "Acknowledge the impact; offer a remedy; explain prevention.", "", 50, 130))
            },
            {
                new PlacementForm(
                    "I would hesitate to call the reform a failure. After all, the only offices that reported rising costs were the ones that previously recorded none of the unpaid work. Once invisible work is counted, a more expensive service may be no more expensive to provide.",
                    "What alternative explanation does the speaker offer?", 0, new[] { "The higher figure may reflect more complete accounting.", "Unpaid work has recently disappeared.", "The offices actually receive less funding." },
                    "The labels were presented as neutral, yet their choice of starting date made the later boundary look inevitable. Adding alternative dates would not alter the map, but would make its apparent inevitability harder to sustain.\nWhat is the author chiefly questioning?", 1,
                    new[] { "The physical accuracy of the map", "The historical interpretation implied by the labels", "The usefulness of printing dates" },
                    "A panel calls a policy neutral because everyone can apply, but applicants have unequal time and resources. Distinguish procedural and practical fairness, address an objection, and propose a test of your view.",
                    new WritingTask("Bình luận", "Comment on a proposal to give schools a single performance score. Distinguish comparability from completeness, address a counterargument and propose a way to report results with less distortion.",
                        "Develop the distinction; respond to a counterargument; propose an alternative.", "", 60, 150)),
                new PlacementForm(
                    "There is something to be said for publishing the raw numbers, provided we also explain what they exclude. Otherwise the very transparency we are claiming may encourage readers to treat missing cases as evidence that nothing happened.",
                    "What risk does the speaker identify?", 2, new[] { "Readers will invent new categories.", "Publication will necessarily reveal identities.", "Readers may mistake gaps in the data for real absences." },
                    "The museum's policy favours returning disputed items upon request, but requires each applicant to document a continuous claim. The records needed to do this are often held by the museum itself. The critic calls this an exchange of obligations rather than a transfer of power.\nWhat is the critic's objection?", 0,
                    new[] { "Applicants still bear a burden controlled by the museum.", "The policy prohibits all returns.", "The museum has given away the evidence." },
                    "A group finds consensus by using a phrase each side interprets differently. Explain when that can help, when it can backfire and how to write a follow-up agreement.",
                    new WritingTask("Đề xuất chính sách", "Advise a civic group on publishing survey results from a small, unrepresentative sample. Weigh openness against misinterpretation, specify safeguards and explain when the group should revise its position.",
                        "Weigh both concerns; give safeguards; define a condition for revision.", "", 60, 150))
            }
        };
    }
}
