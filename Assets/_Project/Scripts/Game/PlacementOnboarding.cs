using System;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal sealed class PlacementOnboarding
    {
        private static readonly string[] Ages = { "Dưới 13 tuổi", "13–17 tuổi", "Từ 18 tuổi", "Không muốn trả lời" };
        private static readonly string[] Goals = { "Giao tiếp hằng ngày", "Học ở trường", "Du lịch", "Công việc" };
        private const int FirstQuestion = 2;

        private readonly FoundationUi ui;
        private readonly Action continueToVillage;
        private readonly Action returnToMenu;
        private readonly int[] answers = new int[PlacementAssessment.Questions.Length];
        private int age = -1;
        private int goal = -1;
        private int step;

        public PlacementOnboarding(FoundationUi ui, Action continueToVillage, Action returnToMenu)
        {
            this.ui = ui;
            this.continueToVillage = continueToVillage;
            this.returnToMenu = returnToMenu;
            Array.Fill(answers, -1);
        }

        public void Render()
        {
            if (step == 0)
            {
                ui.ShowPlacementChoices("1 / 3  ·  Hồ sơ", "Bạn thuộc nhóm tuổi nào?",
                    "Nhóm tuổi giúp chọn tình huống luyện tập phù hợp.", Ages, age, Choose, Back);
                return;
            }

            if (step == 1)
            {
                ui.ShowPlacementChoices("2 / 3  ·  Mục tiêu", "Bạn muốn dùng tiếng Anh để làm gì?",
                    "Chọn mục tiêu quan trọng nhất với bạn lúc này.", Goals, goal, Choose, Back);
                return;
            }

            int index = step - FirstQuestion;
            if (index == answers.Length)
            {
                PlacementProfile profile = PlacementAssessment.Score((AgeBand)age, (LearningGoal)goal, answers);
                ui.ShowPlacementResult(profile, () =>
                {
                    PlacementSave.Store(profile);
                    continueToVillage();
                }, Back);
                return;
            }

            PlacementQuestion question = PlacementAssessment.Questions[index];
            string[] options = { question.Options[0], question.Options[1], question.Options[2], "Chưa biết" };
            ui.ShowPlacementChoices($"3 / 3  ·  Câu {index + 1}/{answers.Length}", question.Prompt,
                null, options, answers[index], Choose, Back);
        }

        public void Back()
        {
            if (step == 0)
                returnToMenu();
            else
            {
                step--;
                Render();
            }
        }

        private void Choose(int option)
        {
            if (step == 0) age = option;
            else if (step == 1) goal = option;
            else answers[step - FirstQuestion] = option;

            step++;
            Render();
        }
    }

    internal static class PlacementSave
    {
        private const string Key = "EnglishAdventure.Placement.v1";

        public static PlacementProfile Load()
        {
            string[] fields = PlayerPrefs.GetString(Key).Split(':');
            if (fields.Length != 5 ||
                !int.TryParse(fields[0], out int age) || age < 0 || age > (int)AgeBand.PreferNotToSay ||
                !int.TryParse(fields[1], out int goal) || goal < 0 || goal > (int)LearningGoal.Work ||
                !ReadSkill(fields[2], out int vocabulary) || !ReadSkill(fields[3], out int grammar) ||
                !ReadSkill(fields[4], out int reading))
                return null;

            return new PlacementProfile((AgeBand)age, (LearningGoal)goal, vocabulary, grammar, reading);
        }

        public static void Store(PlacementProfile profile)
        {
            PlayerPrefs.SetString(Key, FormattableString.Invariant(
                $"{(int)profile.Age}:{(int)profile.Goal}:{profile.Vocabulary}:{profile.Grammar}:{profile.Reading}"));
            PlayerPrefs.Save();
        }

        private static bool ReadSkill(string field, out int score) =>
            int.TryParse(field, out score) && score >= 0 && score <= 2;
    }
}
