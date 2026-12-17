namespace EnglishAdventure.Presentation
{
    internal sealed class LearningSituation
    {
        internal readonly string Id;
        internal readonly string Topic;
        private readonly string situation;
        private readonly string plan;
        private readonly string reason;
        private readonly string alternative;
        private readonly string drawback;

        private LearningSituation(string id, string topic, string situation, string plan, string reason,
            string alternative, string drawback)
        {
            Id = id;
            Topic = topic;
            this.situation = situation;
            this.plan = plan;
            this.reason = reason;
            this.alternative = alternative;
            this.drawback = drawback;
        }

        internal static LearningSituation For(PlacementProfile profile)
        {
            bool child = profile.Age == AgeBand.Child;
            bool teen = profile.Age == AgeBand.Teen;
            switch (profile.Goal)
            {
                case LearningGoal.School:
                    return child
                        ? new LearningSituation("school-child", "Làm bài cùng bạn", "You and a classmate have a poster to finish.",
                            "We can finish the poster in the library", "The library has a big table",
                            "We could use our classroom", "the classroom is noisier")
                        : new LearningSituation("school", "Hẹn ôn tập", "Arrange a study session with your classmate.",
                            "We can review the notes in the library", "The library stays open after class",
                            "We could meet online", "it would be harder to share handwritten notes");
                case LearningGoal.Travel:
                    return child
                        ? new LearningSituation("travel-child", "Đi tham quan bảo tàng", "You are planning a museum visit with your family.",
                            "We can go to the museum on Saturday", "There is a dinosaur show on Saturday",
                            "We could go on Sunday", "we would miss the dinosaur show")
                        : new LearningSituation("travel", "Chọn chuyến tàu", "You and a travel companion are choosing a train.",
                            "We can take the morning train", "The morning train arrives before lunch",
                            "We could take the later train", "we would have less time at the destination");
                case LearningGoal.Work:
                    return teen
                        ? new LearningSituation("work-teen", "Đổi ca tình nguyện", "You help at an event and need to agree on a shift.",
                            "I can help on Saturday morning", "I have a school activity in the afternoon",
                            "I could help on Sunday", "the event would need someone else on Saturday")
                        : new LearningSituation("work", "Đổi lịch họp", "You need to reschedule a meeting with a colleague.",
                            "We can meet at ten on Thursday", "Our colleague will be available then",
                            "We could meet on Friday", "the team would have less time to use our feedback");
                default:
                    if (child)
                        return new LearningSituation("daily-child", "Hẹn bạn vẽ tranh", "Invite a friend to draw with you.",
                            "We can draw at my house at three", "I have some crayons",
                            "We could draw in the park", "the paper might get wet if it rains");
                    if (teen)
                        return new LearningSituation("daily-teen", "Hẹn bạn sau giờ học", "Arrange to meet a friend after school.",
                            "We can meet at the sports centre after school", "We can play badminton there",
                            "We could meet in the park", "there is nowhere to play indoors");
                    return new LearningSituation("daily", "Hẹn gặp bạn bè", "Make a plan to meet a friend this weekend.",
                        "We can meet at the cafe at eleven", "The cafe is close to the bus stop",
                        "We could meet at the park", "getting there takes longer by bus");
            }
        }

        internal LibraryProduction Task(EnglishLevel level, bool writing)
        {
            string instruction;
            string model;
            switch (level)
            {
                case EnglishLevel.A1:
                    instruction = writing ? "Write one short sentence to suggest a plan." : "Suggest a plan in one short sentence.";
                    model = plan + ".";
                    break;
                case EnglishLevel.A2:
                    instruction = "Make a suggestion, give a reason and ask if it is convenient.";
                    model = $"{plan}. {reason}. Is that OK for you?";
                    break;
                case EnglishLevel.B1:
                    instruction = "Explain your plan and suggest another option.";
                    model = $"{plan}. {reason}. If that doesn’t work, here’s another option. {alternative}.";
                    break;
                case EnglishLevel.B2:
                    instruction = "Compare both options. Explain one drawback and justify your choice.";
                    model = $"{plan}. {reason}. {alternative}, although {drawback}. I’d choose the first option unless it is inconvenient for you.";
                    break;
                case EnglishLevel.C1:
                    instruction = "Acknowledge the other option and explain when you would change your recommendation.";
                    model = $"{alternative}, although {drawback}. I prefer the first option. {plan}. {reason}. I would change plans if the first option excluded someone.";
                    break;
                default:
                    instruction = writing
                        ? "Write two recommendations, one for a friend and one for a group organiser. Keep the trade-off clear."
                        : "Recommend a plan to a friend and to a group organiser. Change your tone and keep the trade-off clear.";
                    model = $"To a friend: {plan}. We have another option, but {drawback}.\nTo an organiser: I recommend the first option. {alternative}, although {drawback}.";
                    break;
            }

            string medium = level == EnglishLevel.A1 || level == EnglishLevel.C2
                ? ""
                : writing ? "Write to the other person. " : "Speak to the other person. ";
            return new LibraryProduction { prompt = situation + "\n" + medium + instruction, model = model };
        }
    }
}
