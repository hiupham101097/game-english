using UnityEngine;
using System.IO;
using System.Collections.Generic;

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

    [System.Serializable]
    internal sealed class GuardianQuest
    {
        [System.Serializable] private sealed class Bank { public GuardianQuest[] items; }
        public string region, level, firstNote, note, speaking, example, focus, monster, badge;
        internal static readonly string[] BadgesByRegion = { "Lá Rừng", "Đá Vọng Âm", "Khiên Cổ" };
        public string[] lines, answers, others;

        private static Bank current;
        private static Bank Catalog => current ??= LoadCatalog();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void Reload() => current = null;

        private static bool Fits(string value, int limit) => !string.IsNullOrWhiteSpace(value) &&
            value.Length <= limit && value.IndexOfAny(new[] { '<', '>', '/', '\n', '\r' }) < 0;

        internal static bool ValidPublished(string raw) => Valid(JsonUtility.FromJson<Bank>(raw));

        private static bool Valid(Bank catalog)
        {
            if (catalog?.items?.Length != 18) return false;
            var keys = new HashSet<string>();
            var prompts = new HashSet<string>();
            foreach (var q in catalog.items)
            {
                if (q == null || !System.Enum.TryParse<AdventureRegion>(q.region, out var region) ||
                    !System.Enum.IsDefined(typeof(AdventureRegion), region) || region.ToString() != q.region ||
                    !System.Enum.TryParse<EnglishLevel>(q.level, out var level) ||
                    !System.Enum.IsDefined(typeof(EnglishLevel), level) || level.ToString() != q.level ||
                    !keys.Add(q.region + q.level) || !prompts.Add(q.speaking) ||
                    !Fits(q.monster, 12) || !Fits(q.badge, 12) || !Fits(q.speaking, 145) ||
                    !Fits(q.firstNote, 220) || !Fits(q.note, 220) || !Fits(q.focus, 220) || !Fits(q.example, 220) ||
                    q.lines?.Length != 2 || q.answers?.Length != 2 || q.others?.Length != 2) return false;
                for (int i = 0; i < 2; i++)
                    if (!Fits(q.lines[i], 180) || !Fits(q.answers[i], 48) || !Fits(q.others[i], 48) ||
                        string.Equals(q.answers[i].Trim(), q.others[i].Trim(), System.StringComparison.OrdinalIgnoreCase))
                        return false;
            }
            return true;
        }

        private static Bank LoadCatalog()
        {
            string path = Path.Combine(Application.persistentDataPath, "StudioGuardians.json");
            try
            {
                if (File.Exists(path))
                {
                    using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                    if (file.Length <= 256 * 1024)
                    {
                        using var reader = new StreamReader(file);
                        var published = JsonUtility.FromJson<Bank>(reader.ReadToEnd());
                        if (Valid(published)) return published;
                    }
                }
            }
            catch (System.Exception e) when (e is IOException || e is System.ArgumentException ||
                e is System.UnauthorizedAccessException) { Debug.LogWarning("Cannot load StudioGuardians.json"); }
            var source = Resources.Load<TextAsset>("GuardianQuests");
            if (source == null) return null;
            try { return JsonUtility.FromJson<Bank>(source.text); }
            catch (System.ArgumentException) { return null; }
        }

        internal static string Badge(AdventureRegion area, EnglishLevel level) =>
            Find(area, level)?.badge ?? BadgesByRegion[(int)area];

        internal static GuardianQuest SpeakingTask(string level, string prompt)
        {
            var items = Catalog?.items;
            return items == null ? null : System.Array.Find(items, q => q != null &&
                q.level == level && q.speaking == prompt);
        }

        internal static GuardianQuest Find(AdventureRegion region, EnglishLevel level)
        {
            Bank data = Catalog;
            if (data?.items == null) return null;
            var quest = System.Array.Find(data.items, q => q != null && q.region == region.ToString() && q.level == level.ToString());
            return quest?.lines?.Length == 2 && quest.answers?.Length == 2 && quest.others?.Length == 2 &&
                MiraLessonData.HasText(quest.lines) && MiraLessonData.HasText(quest.answers) &&
                MiraLessonData.HasText(quest.others) && MiraLessonData.HasText(quest.firstNote, quest.note, quest.speaking, quest.example, quest.focus) ? quest : null;
        }

        // Each area stores the number of completed replies. Step two is the badge itself.
        internal static int Progress(AdventureRegion area, EnglishLevel level)
        {
            int step = LearnerPrefs.GetInt($"EnglishAdventure.Guardian.v1.{level}.{area}");
            return step >= 0 && step <= 2 ? step : 0;
        }

        internal static int Badges(EnglishLevel level)
        {
            int total = 0;
            foreach (AdventureRegion area in System.Enum.GetValues(typeof(AdventureRegion)))
                if (Progress(area, level) == 2) total++;
            return total;
        }

        private string PracticeKey => $"EnglishAdventure.GuardianPractice.v1.{level}.{region}";
        // Bits 0–1 track missed replies, 2–3 matched readings, 4 an accepted free reply.
        internal int Practice => LearnerPrefs.GetInt(PracticeKey) & 31;

        internal void MarkPractice(int flag)
        {
            int previous = Practice;
            if ((previous & flag) != 0) return;
            LearnerPrefs.SetInt(PracticeKey, previous | flag);
            LearnerPrefs.Save();
        }

        internal void CompleteReply(int step)
        {
            string key = $"EnglishAdventure.Guardian.v1.{level}.{region}";
            if (LearnerPrefs.GetInt(key) == 2) return;
            LearnerPrefs.SetInt(key, step + 1);
            LearnerPrefs.Save();
        }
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
        internal int BrokenWards => Mathf.Clamp(LearnerPrefs.GetInt(Key), 0, 2);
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
            LearnerPrefs.SetInt(Key, wards);
            LearnerPrefs.Save();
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

        internal static readonly string[] BattleNotes =
        {
            "“Behind” là phía sau. Hãy đứng sau vạch vàng. “On” là ngay trên vạch, còn “in front of” là phía trước.",
            "“On the left” nghĩa là bên trái. “On the right” là bên phải, “in the middle” là ở giữa.",
            "“Half past three” là 3 giờ 30. Đến trước 15 phút nên giờ hẹn là 3 giờ 15.",
            "“Until” nghĩa là cho đến khi. Nghe một tiếng chuông thì vẫn phải đợi tiếng thứ hai.",
            "Cổng bắc đang sửa nên cả hai nhóm vào cổng nam. Giờ tập và số nhóm vẫn giữ nguyên.",
            "“So people could keep crossing” nêu mục đích dời vật dụng sang bên để mọi người vẫn qua cầu được.",
            "“Only their first attempt” giới hạn kết quả thi ở lượt đầu. Các lượt sau giúp luyện tập.",
            "“Only if” nêu điều kiện bắt buộc. Cả hai đội phải đồng ý với luật mới thì sân mới được mở lại.",
            "Quy định giống nhau nhưng chỉ một đội dùng được thiết bị. Bình đẳng trên giấy chưa đảm bảo cơ hội tiếp cận như nhau.",
            "Số người đến sân tăng không chứng minh rằng nhóm ít lên tiếng cảm thấy được chào đón.",
            "Đội trưởng chỉ khen đội đã tránh được thất bại. Việc không nhắc đến thành tích nào biến lời khen thành lời chê kín đáo.",
            "Người nói thu hẹp nghĩa của “agreement” thành không ai ngắt lời. Sự im lặng chưa đủ để kết luận mọi người đồng ý.",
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
