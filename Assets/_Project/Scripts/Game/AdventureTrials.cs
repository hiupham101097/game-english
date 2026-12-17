using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal enum AdventureRegion { Forest, Dungeon, Battlefield }
    internal enum ForestTrailSide { StoneArch, WoodenBridge }

    internal sealed class ForestTrailClue
    {
        private static readonly ForestTrailClue[] ByLevel =
        {
            new ForestTrailClue(ForestTrailSide.StoneArch,
                "Find the stone arch. Walk under it.", "Hãy tìm vòm đá và đi qua bên dưới.", "Tìm công trình làm bằng đá."),
            new ForestTrailClue(ForestTrailSide.WoodenBridge,
                "Take the path that crosses the stream. Look for a bridge made of wood.",
                "Hãy đi theo lối qua suối và tìm cây cầu làm bằng gỗ.", "“Crosses the stream” nghĩa là đi qua suối."),
            new ForestTrailClue(ForestTrailSide.StoneArch,
                "The bridge leads towards the river. To reach the old trail, keep to the path that passes under the stone arch.",
                "Cây cầu dẫn về phía sông. Muốn tới đường mòn cũ, hãy đi theo lối qua dưới vòm đá.",
                "Tìm mệnh đề mô tả lối dẫn vào đường mòn cũ."),
            new ForestTrailClue(ForestTrailSide.WoodenBridge,
                "Only the route that crosses the stream was inspected after the rain. The arch is still standing, but its path has not been checked.",
                "Sau cơn mưa, người ta chỉ kiểm tra lối qua suối. Vòm đá vẫn đứng vững, nhưng lối qua vòm chưa được kiểm tra.",
                "Chú ý lối nào đã được kiểm tra sau mưa."),
            new ForestTrailClue(ForestTrailSide.StoneArch,
                "The instruction to stay on this bank rules out the crossing, even if the footbridge itself is intact. Look for the arch before moving on.",
                "Chỉ dẫn yêu cầu ở nguyên bên bờ này, dù cầu đi bộ vẫn nguyên vẹn. Hãy tìm vòm đá trước khi đi tiếp.",
                "Cụm “stay on this bank” yêu cầu ở nguyên bên bờ này."),
            new ForestTrailClue(ForestTrailSide.WoodenBridge,
                "The arch was described as ‘no longer impassable’, which is hardly a recommendation. The only route the guide actually endorses is the one involving a crossing.",
                "Lối qua vòm được mô tả là đã có thể đi qua, nhưng đó chưa phải lời khuyên nên đi. Người dẫn đường chỉ khuyên chọn lối qua suối.",
                "Phân biệt lối có thể đi qua với lối được người dẫn đường khuyên chọn."),
        };

        internal readonly ForestTrailSide Side;
        internal readonly string Directions;
        internal readonly string Translation;
        internal readonly string Hint;

        private ForestTrailClue(ForestTrailSide side, string directions, string translation, string hint)
        {
            Side = side;
            Directions = directions;
            Translation = translation;
            Hint = hint;
        }

        internal static ForestTrailClue For(EnglishLevel level) => ByLevel[(int)level];
    }

    internal sealed class AdventureTrial
    {
        private readonly EnglishLevel level;
        private readonly AdventureRegion region;

        internal AdventureTrial(AdventureRegion region, EnglishLevel level)
        {
            this.region = region;
            this.level = level;
        }

        internal string Key => $"EnglishAdventure.Adventure.v1.{region}.{level}";
        internal int BrokenWards => Mathf.Clamp(PlayerPrefs.GetInt(Key), 0, 2);
        internal bool Cleared => BrokenWards == 2;
        internal bool NeedsForestTrail => region == AdventureRegion.Forest && BrokenWards == 0;
        internal bool NeedsDungeonPassage => region == AdventureRegion.Dungeon && BrokenWards == 0;
        internal ForestTrailClue Clue => ForestTrailClue.For(level);
        internal string QuestionTranslation => AdventureQuestions.ForestTranslations[(int)level];
        internal PracticeQuestion Question => region switch
        {
            AdventureRegion.Forest => AdventureQuestions.ForestGuard[(int)level],
            AdventureRegion.Battlefield => (BrokenWards == 0 ? AdventureQuestions.BattleOpening : AdventureQuestions.BattleGuard)[(int)level],
            _ => null,
        };

        internal bool FollowForestTrail(ForestTrailSide side)
        {
            if (!NeedsForestTrail || side != Clue.Side)
                return false;
            SaveProgress(1);
            return true;
        }

        internal bool Answer(PracticeQuestion question, int choice)
        {
            int wards = BrokenWards;
            if (wards == 2 || NeedsForestTrail || question == null || question != Question || question.options[choice] != question.answer)
                return false;

            SaveProgress(wards + 1);
            return true;
        }

        internal bool OpenDungeonPassage(DungeonListeningLesson lesson, DungeonDoor door)
        {
            if (!NeedsDungeonPassage || lesson.level != level.ToString() || lesson.Door != door)
                return false;
            SaveProgress(1);
            return true;
        }

        internal bool OpenDungeonSeal(DungeonListeningLesson lesson, DungeonRune first, DungeonRune second)
        {
            if (region != AdventureRegion.Dungeon || BrokenWards != 1 || lesson.level != level.ToString() ||
                first != lesson.FirstRune || second != lesson.SecondRune)
                return false;
            SaveProgress(2);
            return true;
        }

        private void SaveProgress(int wards)
        {
            PlayerPrefs.SetInt(Key, wards);
            PlayerPrefs.Save();
        }
    }

    internal static class AdventureQuestions
    {
        internal static readonly string[] ForestTranslations =
        {
            "Đi qua vòm đá. Hãy tìm hai trụ đá cạnh cổng.",
            "Cú xuất hiện khi trời tối. Chúng ta sẽ rời đi trước khi mặt trời lặn.",
            "Tôi buộc một dải ruy băng lên cây để những người khác tìm được chỗ rẽ, kể cả khi họ đến muộn.",
            "Biển trong rừng khuyên đi theo đường đã đánh dấu. Biển chỉ cảnh báo lá rụng có thể che khuất một số lối khác.",
            "Kiểm lâm công nhận đường mới giúp giảm ùn tắc, song tự hỏi liệu tình trạng đông đúc có chỉ chuyển tới một khu yên tĩnh hơn không.",
            "Khu rừng nay thoáng hơn, ít nhất là vì hàng rào đã được gỡ bỏ. Sự im lặng của những người từng đi dạo ở đây cho thấy tình hình phức tạp hơn.",
        };

        internal static readonly PracticeQuestion[] ForestGuard =
        {
            Q("Walk past the arch. Look for two stone pillars next to the gate.", "What marks the gate?",
                1, "A wooden bridge", "Two stone pillars", "A red flag",
                "“Next to” nghĩa là ở bên cạnh.", "Hai trụ đá nằm ngay cạnh cổng."),
            Q("The owl comes out after dark. We’ll be gone by sunset.", "Will the group see the owl that night?", 1, "Yes, before dark.", "No, they’ll leave too early.", "Yes, at sunset.",
                "So sánh lúc cú xuất hiện và lúc nhóm rời đi.", "Nhóm rời đi trước khi mặt trời lặn. Cú xuất hiện khi trời đã tối."),
            Q("I left a ribbon on the tree so the others could find the turn even if they arrived late.", "Why did the speaker leave a ribbon?", 0, "To mark the turn", "To decorate the tree", "To show the time",
                "Cụm “so … could” chỉ mục đích.", "Dải ruy băng đánh dấu chỗ những người khác cần rẽ."),
            Q("The forest sign recommends the marked trail. It does not ban other routes, but warns that some disappear under fallen leaves.", "What does the sign say about other routes?", 2, "They are forbidden.", "They are easier to see.", "They may be hard to follow.",
                "Phân biệt lời cảnh báo và lệnh cấm.", "Có thể đi các lối khác. Lá rụng có thể che khuất một số lối."),
            Q("The ranger accepts that the new path eases congestion, but wonders whether the pressure has simply moved to a quieter part of the forest.", "What does the ranger suspect?", 1, "The new path is unpopular.", "The problem may have shifted elsewhere.", "The quiet area has become safer.",
                "Chú ý cụm “simply moved”.", "Đường mới có thể chỉ chuyển tình trạng đông đúc sang nơi khác."),
            Q("The forest is now more open, at least in the sense that the fences have gone. The silence of those who used to walk here tells a more complicated story.", "What is the effect of “at least in the sense”?", 0, "It qualifies the claim of greater openness.", "It confirms that nothing has changed.", "It attributes the change to silence.",
                "Xem người viết chấp nhận từ “open” theo nghĩa nào.", "Người viết thừa nhận hàng rào đã được gỡ và đặt câu hỏi về trải nghiệm của những người từng tới."),
        };

        internal static readonly PracticeQuestion[] BattleOpening =
        {
            Q("Stand behind the yellow line.", "Where should you stand?", 1, "On the line", "Behind the line", "In front of the line",
                "Look for the word before “the yellow line”.", "“Behind” tells you which side of the line to stand on."),
            Q("Practice begins at half past three. Meet at the gate fifteen minutes before it starts.", "What time should you meet?", 2,
                "At 3:30", "At 3:45", "At 3:15",
                "Count back fifteen minutes from 3:30.", "Fifteen minutes before 3:30 is 3:15."),
            Q("Because the north gate is being repaired, both groups will use the south gate. The practice time has not changed.", "What is different today?", 0,
                "Where the groups enter", "When practice begins", "How many groups attend",
                "Separate the new entrance from the unchanged schedule.", "Both groups enter at the south gate instead."),
            Q("Players may repeat the round as often as they like, but only their first attempt is counted in the tournament.", "What is a later attempt useful for?", 1,
                "Changing the official score", "Practising the round", "Adding a tournament round",
                "Look at the distinction between repeating and counting.", "A repeat gives more practice. Only the first attempt counts."),
            Q("The new rule applies to both teams, which makes it formally equal. Its practical effect is another matter: only one team can use the equipment the rule assumes.", "What is the writer questioning?", 2,
                "Whether both teams know the rule", "Whether the rule exists", "Whether equal wording ensures equal access",
                "Contrast the formal rule with who can use the equipment.", "An identical rule can have unequal effects when access differs."),
            Q("The captain’s praise was exact: the team had ‘avoided defeat’. It was the silence about anything the team had achieved that made the judgement sting.", "How does the praise function?", 0,
                "Its narrow wording conveys criticism.", "It celebrates a clear victory.", "It leaves the result entirely unknown.",
                "Think about what was withheld from the praise.", "Praising only the absence of defeat implies little else was worth praising."),
        };

        internal static readonly PracticeQuestion[] BattleGuard =
        {
            Q("The blue flag is on the left.", "Where is the blue flag?", 1, "On the right", "On the left", "In the middle",
                "Look at the last word.", "The flag is on the left."),
            Q("Wait by the gate until you hear two bells. One bell means the path is still closed.", "What should you do after one bell?", 2, "Go through the gate.", "Leave the gate.", "Keep waiting.",
                "How many bells signal that you may proceed?", "One bell is not the signal to move."),
            Q("Rather than block the bridge, the team moved the supplies beside it so people could keep crossing.", "Why did the team move the supplies?", 0, "To keep the bridge usable", "To stop people crossing", "To move the bridge",
                "Read what follows “so”.", "They moved the supplies to let people continue crossing."),
            Q("The commander supports reopening the court, but only if both teams agree to the revised rules.", "Under what condition does the commander support reopening?", 1, "One team approves.", "Both teams accept the changes.", "The old rules are restored.",
                "“Only if” makes the condition necessary.", "Both teams must accept the revised rules."),
            Q("Attendance rose after the practice court reopened. That is encouraging, though it tells us little about whether the quieter group felt welcome.", "What conclusion does the writer resist?", 2, "The court reopened.", "The attendance count increased.", "Higher attendance proves everyone felt welcome.",
                "Look for the outcome the figures do not measure.", "The increase alone does not show how a particular group felt."),
            Q("“If by agreement we mean nobody interrupted the announcement, then yes, the plan was agreed.”", "What does the speaker suggest?", 0, "Silence is weak evidence of consent.", "The vote was unanimous.", "Interruptions prevented a decision.",
                "Consider the speaker’s narrow definition of agreement.", "The conditional phrasing questions whether silence amounts to real consent."),
        };

        private static PracticeQuestion Q(string passage, string prompt, int correct, string first, string second, string third,
            string hint, string explanation)
        {
            var options = new[] { first, second, third };
            return new PracticeQuestion
            {
                transcript = passage,
                prompt = prompt,
                options = options,
                answer = options[correct],
                hint = hint,
                explanation = explanation,
            };
        }
    }
}
