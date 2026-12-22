using System;
using System.Collections.Generic;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal enum PracticeSkill { Listening, Speaking, Reading, Writing }
    internal enum MiraLessonStatus { NotStarted, InProgress, Finished }

    internal sealed class MiraLesson
    {
        private const int CompletionXp = 20;
        private readonly FoundationUi ui;
        private readonly MiraLessonData lesson;
        private readonly Action returnToVillage;
        private readonly Action breakfast;
        private readonly PracticeSkill[] route;
        private readonly List<int> wordOrder = new List<int>();
        private MiraPracticeProgress progress;
        private PracticeSkill current;
        private bool showTranscript;
        private WordMatchProgress wordMatch;
        private bool replaying;
        private bool viewingVocabulary;
        private bool openedFromVillage;

        public MiraLesson(FoundationUi ui, PlacementProfile profile, MiraLessonData lesson, Action returnToVillage,
            Action breakfast = null)
        {
            this.ui = ui;
            this.lesson = lesson;
            this.returnToVillage = returnToVillage;
            this.breakfast = breakfast;
            route = Route(profile);
            progress = MiraPracticeProgress.Load();
            wordMatch = WordMatchProgress.Load(lesson.WordMatchCards.Length);
        }

        internal static MiraLessonStatus LoadStatus(MiraLessonData lesson) => lesson == null
            ? MiraLessonStatus.NotStarted
            : GetStatus(MiraPracticeProgress.Load(), WordMatchProgress.Load(lesson.WordMatchCards.Length));

        public void Back()
        {
            if (viewingVocabulary)
                CloseVocabulary();
            else
                returnToVillage();
        }

        public void ShowIntroduction()
        {
            viewingVocabulary = false;
            MiraLessonStatus status = GetStatus(progress, wordMatch);
            string label = status switch
            {
                MiraLessonStatus.Finished => "Luyện lại",
                MiraLessonStatus.InProgress => "Luyện tiếp",
                _ => "Bắt đầu bài học",
            };
            string overview = status == MiraLessonStatus.Finished
                ? $"Word Match lượt đầu\nĐúng ngay: {wordMatch.FirstTryCount}/{lesson.WordMatchCards.Length} từ\nĐã nhận {CompletionXp} XP"
                : "“Hello! I’m Mira.”";
            ui.ShowMira(overview, label, () =>
            {
                ui.BeginPlacement();
                replaying = status == MiraLessonStatus.Finished;
                if (replaying)
                {
                    progress = new MiraPracticeProgress();
                    wordMatch = new WordMatchProgress(lesson.WordMatchCards.Length);
                }
                Next();
            }, OpenVocabulary, returnToVillage, breakfast);
        }

        internal void OpenVocabulary()
        {
            viewingVocabulary = true;
            ui.BeginPlacement();
            ShowVocabulary(0);
        }

        internal void OpenVillageVocabulary()
        {
            openedFromVillage = true;
            OpenVocabulary();
        }

        private void CloseVocabulary()
        {
            if (openedFromVillage)
                returnToVillage();
            else
                ShowIntroduction();
        }

        private void ShowVocabulary(int page) =>
            ui.ShowVocabulary(lesson.topic, lesson.vocabulary, page, ShowVocabulary,
                openedFromVillage ? "Về làng" : "Về chỗ Mira", CloseVocabulary);

        private static PracticeSkill[] Route(PlacementProfile profile)
        {
            if (profile.Marks != null)
            {
                var ordered = new System.Collections.Generic.List<PracticeSkill>(4);
                PracticeSkill[] skills = { PracticeSkill.Listening, PracticeSkill.Speaking, PracticeSkill.Reading, PracticeSkill.Writing };
                for (int i = 0; i < skills.Length; i++)
                    if (profile.Marks[i] != PlacementMark.MeetsTask) ordered.Add(skills[i]);
                for (int i = 0; i < skills.Length; i++)
                    if (profile.Marks[i] == PlacementMark.MeetsTask) ordered.Add(skills[i]);
                return ordered.ToArray();
            }
            if (profile.Total == 6)
                return new[] { PracticeSkill.Listening, PracticeSkill.Speaking, PracticeSkill.Reading, PracticeSkill.Writing };
            if (profile.Focus == PlacementSkill.Grammar)
                return new[] { PracticeSkill.Writing, PracticeSkill.Reading, PracticeSkill.Listening, PracticeSkill.Speaking };
            return new[] { PracticeSkill.Reading, PracticeSkill.Listening, PracticeSkill.Speaking, PracticeSkill.Writing };
        }

        private static MiraLessonStatus GetStatus(MiraPracticeProgress practice, WordMatchProgress words)
        {
            if (practice.Finished && words.Finished) return MiraLessonStatus.Finished;
            return practice.HasStarted || words.HasStarted ? MiraLessonStatus.InProgress : MiraLessonStatus.NotStarted;
        }

        private void Next()
        {
            foreach (PracticeSkill skill in route)
            {
                if (progress.IsComplete(skill)) continue;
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
            int total = lesson.WordMatchCards.Length;
            if (wordMatch.Finished)
            {
                string result = $"Word Match: {wordMatch.FirstTryCount}/{total} từ đúng ngay.";
                if (!replaying)
                    result += $"\n+{CompletionXp} XP";
                ui.ShowPracticeFeedback("Hoàn thành bài với Mira", result, "Về làng", returnToVillage, null, null);
                return;
            }

            int index = wordMatch.solved;
            WordMatchCard card = lesson.WordMatchCards[index];
            ui.ShowWordMatch(card, index, total, choice =>
            {
                bool correct = wordMatch.RecordChoice(index, card, choice);
                if (!replaying) wordMatch.Save();
                VocabularyEntry entry = card.Entry;
                ui.ShowPracticeFeedback(correct ? "Ghép đúng rồi!" : "Cùng thử lại",
                    correct ? $"{entry.term}  ·  {entry.meaning}\n{entry.example} · {entry.translation}" : card.Hint,
                    correct ? "Tiếp tục" : "Thử lại",
                    ShowWordMatch, "Về làng", returnToVillage);
            }, returnToVillage);
        }

        private void Render()
        {
            switch (current)
            {
                case PracticeSkill.Listening:
                    ShowQuestion("Nghe", lesson.listening, () => { showTranscript = !showTranscript; Render(); });
                    break;
                case PracticeSkill.Speaking:
                    ui.ShowSpeaking(lesson.speaking.prompt, lesson.speaking.model, lesson.speaking.audio,
                        () => ui.ShowMicrophone("A1", lesson.speaking.prompt, false, Render, ConfirmSpeakingPractice),
                        ConfirmSpeakingPractice,
                        returnToVillage);
                    break;
                case PracticeSkill.Reading:
                    ShowQuestion("Đọc", lesson.reading, null);
                    break;
                case PracticeSkill.Writing:
                    ui.ShowWriting(lesson.writing.prompt, lesson.writing.words, wordOrder, AddWord,
                        () => { wordOrder.Clear(); Render(); }, returnToVillage, () => ShowFreeWriting(0));
                    break;
            }
        }

        private void ShowFreeWriting(int index)
        {
            var original = new LibraryProduction
            {
                prompt = "Write a short note to Mira. Say why you came to the village and one thing you want to learn.",
                model = "Hi Mira! I came here to learn English. I want to read stories.",
            };
            WritingTask task = WritingTask.For(EnglishLevel.A1, index, original);
            string key = $"EnglishAdventure.Mira.Writing.v1.{index}";
            string draft = LearnerPrefs.GetString(key);
            void Save()
            {
                LearnerPrefs.SetString(key, draft);
                LearnerPrefs.Save();
            }
            ui.ShowLibraryWriting("A1", task, index, draft, value => draft = value,
                next => { Save(); ShowFreeWriting(next); },
                () => { Save(); ui.ShowWritingExample(task, () => ShowFreeWriting(index), Render); },
                Save, () => { Save(); Render(); });
        }

        private void ShowQuestion(string label, PracticeQuestion question, Action toggleTranscript) =>
            ui.ShowPracticeQuestion(label, question.prompt, question.options,
                choice => Answer(question.options[choice] == question.answer, question.explanation, AnswerFeedback.Choice(question,choice)),
                question.audio, question.transcript, showTranscript, toggleTranscript, returnToVillage,
                label == "Đọc" && !string.IsNullOrWhiteSpace(question.transcript)
                    ? () => ui.ShowMicrophone("A1", question.transcript, true, Render) : null);

        private void AddWord(int index)
        {
            if (wordOrder.Contains(index) || wordOrder.Count >= lesson.writing.words.Length)
                return;

            wordOrder.Add(index);
            if (wordOrder.Count < lesson.writing.words.Length)
            {
                Render();
                return;
            }

            var words = wordOrder.ConvertAll(i => lesson.writing.words[i]);
            Answer(string.Join(" ", words) == lesson.writing.answer, lesson.writing.explanation, AnswerFeedback.Compare(string.Join(" ", words),lesson.writing.answer,lesson.writing.explanation));
        }

        private void Answer(bool correct, string explanation, string hint)
        {
            progress.RecordAnswer(current, correct);
            if (!replaying) progress.Save();
            if (correct)
                ShowCompletion("Chính xác!", explanation);
            else
                ui.ShowPracticeFeedback("Chưa đúng", hint, "Thử lại",
                    () => { wordOrder.Clear(); Render(); }, "Về làng", returnToVillage);
        }

        private void ConfirmSpeakingPractice()
        {
            progress.Complete(PracticeSkill.Speaking);
            if (!replaying) progress.Save();
            ShowCompletion("Đã luyện nói", lesson.speaking.feedback);
        }

        private void ShowCompletion(string title, string explanation) =>
            ui.ShowPracticeFeedback(title, explanation, "Tiếp tục", Next, "Về làng", returnToVillage);
    }
}
