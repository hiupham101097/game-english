using System;

namespace EnglishAdventure.Presentation
{
    internal enum AgeBand { Child, Teen, Adult, PreferNotToSay }
    internal enum LearningGoal { Daily, School, Travel, Work }
    internal enum PlacementSkill { Vocabulary, Grammar, Reading }

    internal sealed class PlacementQuestion
    {
        public readonly PlacementSkill Skill;
        public readonly string Prompt;
        public readonly string[] Options;
        public readonly int CorrectOption;

        public PlacementQuestion(PlacementSkill skill, string prompt, int correctOption, params string[] options)
        {
            Skill = skill;
            Prompt = prompt;
            Options = options;
            CorrectOption = correctOption;
        }
    }

    internal static class PlacementAssessment
    {
        public static readonly PlacementQuestion[] Questions =
        {
            new PlacementQuestion(PlacementSkill.Vocabulary, "“Apple” có nghĩa là gì?", 1,
                "Quả cam", "Quả táo", "Quả chuối"),
            new PlacementQuestion(PlacementSkill.Grammar, "Điền từ còn thiếu: I ___ a student.", 0,
                "am", "is", "are"),
            new PlacementQuestion(PlacementSkill.Reading, "Mia has a blue bag.\nTúi của Mia màu gì?", 2,
                "Đỏ", "Xanh lá", "Xanh dương"),
            new PlacementQuestion(PlacementSkill.Vocabulary, "“Breakfast” là bữa nào?", 2,
                "Bữa trưa", "Bữa tối", "Bữa sáng"),
            new PlacementQuestion(PlacementSkill.Grammar, "Điền từ còn thiếu: She ___ to school every day.", 1,
                "go", "goes", "going"),
            new PlacementQuestion(PlacementSkill.Reading, "The train leaves at nine. Tom gets to the station at eight.\nTom đến ga lúc mấy giờ?", 0,
                "8 giờ", "9 giờ", "10 giờ"),
        };

        public static PlacementProfile Score(AgeBand age, LearningGoal goal, int[] answers)
        {
            if (answers.Length != Questions.Length)
                throw new ArgumentException("Answer every placement question before scoring.", nameof(answers));

            var scores = new int[3];
            for (int i = 0; i < Questions.Length; i++)
            {
                PlacementQuestion question = Questions[i];
                if (answers[i] < 0 || answers[i] > question.Options.Length)
                    throw new ArgumentOutOfRangeException(nameof(answers));
                if (answers[i] == question.CorrectOption)
                    scores[(int)question.Skill]++;
            }

            return new PlacementProfile(age, goal, scores[0], scores[1], scores[2]);
        }
    }

    internal sealed class PlacementProfile
    {
        public readonly AgeBand Age;
        public readonly LearningGoal Goal;
        public readonly int Vocabulary;
        public readonly int Grammar;
        public readonly int Reading;

        public PlacementProfile(AgeBand age, LearningGoal goal, int vocabulary, int grammar, int reading)
        {
            Age = age;
            Goal = goal;
            Vocabulary = vocabulary;
            Grammar = grammar;
            Reading = reading;
        }

        public int Total => Vocabulary + Grammar + Reading;
        public string StartingPoint => Total <= 2 ? "Làm quen với A1" :
            Total <= 4 ? "Củng cố A1" : "Luyện vận dụng A1";

        public PlacementSkill Focus
        {
            get
            {
                if (Vocabulary <= Grammar && Vocabulary <= Reading) return PlacementSkill.Vocabulary;
                return Grammar <= Reading ? PlacementSkill.Grammar : PlacementSkill.Reading;
            }
        }

        public string Practice
        {
            get
            {
                if (Total == PlacementAssessment.Questions.Length)
                    return "Kết hợp từ vựng, đặt câu và đọc câu ngắn.";

                switch (Focus)
                {
                    case PlacementSkill.Grammar: return "Luyện đặt câu với “am/is/are” và thì hiện tại đơn.";
                    case PlacementSkill.Reading: return "Đọc câu ngắn để tìm thông tin về giờ, màu và đồ vật.";
                    default: return "Ôn từ về đồ vật, màu sắc và sinh hoạt mỗi ngày.";
                }
            }
        }

        public string GoalScenario
        {
            get
            {
                switch (Goal)
                {
                    case LearningGoal.School: return "Hỏi về đồ dùng và lịch học.";
                    case LearningGoal.Travel: return "Hỏi đường và xem giờ tàu.";
                    case LearningGoal.Work: return "Giới thiệu bản thân và hỏi giờ hẹn.";
                    default:
                        return Age == AgeBand.Child || Age == AgeBand.Teen
                            ? "Chào hỏi và nói về sở thích với bạn bè."
                            : "Chào hỏi và nói về sinh hoạt hằng ngày.";
                }
            }
        }
    }
}
