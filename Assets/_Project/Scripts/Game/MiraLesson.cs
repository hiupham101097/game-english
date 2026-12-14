using System;
using System.Collections.Generic;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal enum PracticeSkill { Listening, Speaking, Reading, Writing }

    internal static class MiraLessonContent
    {
        public const string ListeningAudio = "LibraryAtNine";
        public const string ListeningTranscript = "The library opens at nine.";
        public const string SpeakingAudio = "IntroduceYourself";
        public const string SpeakingPrompt = "Please tell me your name.";
        public const string SpeakingModel = "I’m [tên bạn]. Nice to meet you!";
        public const string WritingModel = "I am here to learn";
        public static readonly string[] Times = { "8 giờ", "9 giờ", "10 giờ" };
        public static readonly string[] Days = { "Thứ Hai", "Thứ Tư", "Thứ Sáu" };
        public static readonly string[] Words = { "learn", "I", "here", "to", "am" };

        public static PracticeSkill[] Route(PlacementProfile profile)
        {
            if (profile.Total == PlacementAssessment.Questions.Length)
                return new[] { PracticeSkill.Listening, PracticeSkill.Speaking, PracticeSkill.Reading, PracticeSkill.Writing };
            if (profile.Focus == PlacementSkill.Grammar)
                return new[] { PracticeSkill.Writing, PracticeSkill.Reading, PracticeSkill.Listening, PracticeSkill.Speaking };
            return new[] { PracticeSkill.Reading, PracticeSkill.Listening, PracticeSkill.Speaking, PracticeSkill.Writing };
        }
    }

    internal sealed class MiraLesson
    {
        private const string ProgressKey = "EnglishAdventure.Mira.Introduction.v1";
        private const string WordMatchKey = "EnglishAdventure.Mira.WordMatch.v1";
        private const int AllSkills = 15;
        private readonly FoundationUi ui;
        private readonly PlacementProfile profile;
        private readonly Action returnToVillage;
        private readonly PracticeSkill[] route;
        private readonly List<int> wordOrder = new List<int>();
        private int completed;
        private PracticeSkill current;
        private bool showTranscript;
        private WordMatchProgress wordMatch;
        private bool replaying;

        public MiraLesson(FoundationUi ui, PlacementProfile profile, Action returnToVillage)
        {
            this.ui = ui;
            this.profile = profile;
            this.returnToVillage = returnToVillage;
            route = MiraLessonContent.Route(profile);
            int saved = PlayerPrefs.GetInt(ProgressKey);
            completed = saved >= 0 && saved <= AllSkills ? saved : 0;
            wordMatch = LoadWordMatch();
        }

        public void ShowIntroduction() => ui.ShowMira(profile,
            LessonFinished ? "Luyện lại" : completed > 0 ? "Luyện tiếp" : "Bắt đầu bài học",
            () =>
            {
                ui.BeginPlacement();
                replaying = LessonFinished;
                if (replaying)
                {
                    completed = 0;
                    wordMatch = new WordMatchProgress();
                }
                Next();
            }, returnToVillage);

        private bool LessonFinished => completed == AllSkills && wordMatch.Finished;

        private void Next()
        {
            foreach (PracticeSkill skill in route)
            {
                if ((completed & (1 << (int)skill)) != 0) continue;
                current = skill;
                showTranscript = false;
                wordOrder.Clear();
                Render();
                return;
            }
            ShowWordMatch();
        }

        private void ShowWordMatch()
        {
            if (wordMatch.Finished)
            {
                int total = WordMatchContent.Cards.Length;
                ui.ShowPracticeFeedback("Đã hoàn thành buổi luyện với Mira",
                    $"Bạn đã ghép đúng {total}/{total} từ. Đúng ngay lần đầu: {wordMatch.FirstTryCount}/{total}.",
                    profile.GoalScenario, "Về làng", returnToVillage, null, null);
                return;
            }

            int index = wordMatch.solved;
            WordMatchCard card = WordMatchContent.Cards[index];
            ui.ShowWordMatch(card, index, choice =>
            {
                bool correct = wordMatch.RecordChoice(index, choice);
                if (!replaying || wordMatch.Finished)
                {
                    PlayerPrefs.SetString(WordMatchKey, JsonUtility.ToJson(wordMatch));
                    PlayerPrefs.Save();
                }
                string pair = $"{card.Word}  ·  {card.Options[card.CorrectOption]}";
                ui.ShowPracticeFeedback(correct ? "Ghép đúng rồi!" : "Cùng thử lại",
                    correct ? $"{pair}\n{card.Example}" : card.Hint, null, correct ? "Tiếp tục" : "Thử lại",
                    ShowWordMatch, "Về làng", returnToVillage);
            }, returnToVillage);
        }

        private static WordMatchProgress LoadWordMatch()
        {
            string saved = PlayerPrefs.GetString(WordMatchKey);
            if (saved.Length > 0)
            {
                try
                {
                    var progress = JsonUtility.FromJson<WordMatchProgress>(saved);
                    if (progress != null && progress.IsValid())
                        return progress;
                }
                catch (ArgumentException)
                {
                    // An invalid save starts the matching round again.
                }
            }
            return new WordMatchProgress();
        }

        private void Render()
        {
            switch (current)
            {
                case PracticeSkill.Listening:
                    ui.ShowPracticeQuestion("Nghe", "Thư viện mở cửa lúc mấy giờ?", MiraLessonContent.Times,
                        1, "“Opens at nine” nghĩa là mở cửa lúc 9 giờ.", Answer,
                        MiraLessonContent.ListeningAudio, showTranscript ? MiraLessonContent.ListeningTranscript : null,
                        () => { showTranscript = !showTranscript; Render(); }, returnToVillage);
                    break;
                case PracticeSkill.Speaking:
                    ui.ShowSpeaking(MiraLessonContent.SpeakingPrompt, MiraLessonContent.SpeakingModel,
                        MiraLessonContent.SpeakingAudio,
                        () => Complete("Đã luyện nói", "Bạn có thể thử lại với tên khác để luyện cách giới thiệu."),
                        returnToVillage);
                    break;
                case PracticeSkill.Reading:
                    ui.ShowPracticeQuestion("Đọc", "“The library is closed on Friday.”\nThư viện đóng cửa vào ngày nào?",
                        MiraLessonContent.Days, 2, "“Closed on Friday” nghĩa là đóng cửa vào thứ Sáu.",
                        Answer, null, null, null, returnToVillage);
                    break;
                case PracticeSkill.Writing:
                    ui.ShowWriting(MiraLessonContent.Words, wordOrder, AddWord,
                        () => { wordOrder.Clear(); Render(); }, returnToVillage);
                    break;
            }
        }

        private void AddWord(int index)
        {
            if (wordOrder.Contains(index) || wordOrder.Count >= MiraLessonContent.Words.Length)
                return;

            wordOrder.Add(index);
            if (wordOrder.Count < MiraLessonContent.Words.Length)
            {
                Render();
                return;
            }

            var words = wordOrder.ConvertAll(i => MiraLessonContent.Words[i]);
            Answer(string.Join(" ", words) == MiraLessonContent.WritingModel,
                "I am here to learn. · Tôi đến đây để học.");
        }

        private void Answer(bool correct, string explanation)
        {
            if (correct)
                Complete("Chính xác!", explanation);
            else
                ui.ShowPracticeFeedback("Cùng thử lại", explanation, null, "Thử lại",
                    () => { wordOrder.Clear(); Render(); }, "Về làng", returnToVillage);
        }

        private void Complete(string title, string explanation)
        {
            completed |= 1 << (int)current;
            int saved = PlayerPrefs.GetInt(ProgressKey);
            // Replaying a completed lesson must not erase earlier progress.
            if (saved < 0 || saved > AllSkills) saved = 0;
            PlayerPrefs.SetInt(ProgressKey, saved | completed);
            PlayerPrefs.Save();
            ui.ShowPracticeFeedback(title, explanation, null, "Tiếp tục", Next, "Về làng", returnToVillage);
        }
    }
}
