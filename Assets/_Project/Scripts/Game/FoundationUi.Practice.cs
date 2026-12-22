using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed partial class FoundationUi
    {
        private AudioSource practiceAudio;

        internal void ShowVocabulary(string topic, VocabularyEntry[] entries, int page, Action<int> changePage,
            string backLabel, Action back)
        {
            const int perPage = 2;
            int pageCount = (entries.Length + perPage - 1) / perPage;
            ShowPlacementPage($"Từ vựng · {topic}  ·  {page + 1}/{pageCount}");
            int start = page * perPage;
            for (int i = start; i < Mathf.Min(start + perPage, entries.Length); i++)
            {
                VocabularyEntry entry = entries[i];
                float y = 115 - (i - start) * 132;
                PracticeText($"{entry.term}  ·  {entry.meaning}", y, 39, 29, true);
                PracticeText($"{entry.example}\n{entry.translation}", y - 51, 63, 25);
            }

            bool lastPage = page + 1 == pageCount;
            Button returnButton = PracticeButton(backLabel, -257, -192, 206, back, lastPage);
            if (page > 0)
                PracticeButton("Trang trước", 45, -192, 180, () => changePage(page - 1));
            Button primary = lastPage ? returnButton
                : PracticeButton("Trang sau", 262, -192, 190, () => changePage(page + 1), true);
            primary.Select();
        }

        internal void ShowWordMatch(WordMatchCard card, int index, int total, Action<int> choose, Action back)
        {
            ShowPlacementPage($"Word Match · {index + 1}/{total}");
            PracticeText("Chọn nghĩa tiếng Việt.", 98, 55, 25);
            Label(placementPage, card.Entry.term, 64, Teal, Center, new Vector2(0, 14),
                new Vector2(720, 105), TextAnchor.MiddleCenter, true);
            for (int i = 0; i < card.Options.Length; i++)
            {
                int option = i;
                Button button = PracticeButton(card.Options[i], (i - 1) * 234, -104, 205, () => choose(option));
                if (i == 0) button.Select();
            }
            PracticeButton("Về làng", -280, -192, 152, back);
        }

        internal void ShowPracticeQuestion(string skill, string question, string[] options,
            Action<int> answer, string audio, string transcript, bool showTranscript,
            Action toggleTranscript, Action back, Action readAloud = null)
        {
            ShowPlacementPage(skill);
            PracticeText(question, 78, 105, 30, true);
            Button first = null;
            if (toggleTranscript != null)
            {
                Button audioButton = AddAudioButton("Nghe câu mẫu", audio, -251, -5);
                if (!audioButton.interactable)
                    PracticeText("Âm thanh chưa sẵn sàng. " + transcript, -164, 35, 19);
                else
                {
                    first = audioButton;
                    PracticeButton(showTranscript ? "Ẩn lời thoại" : "Xem lời thoại", 253, -5, 195, toggleTranscript);
                    if (showTranscript) PracticeText(transcript, -43, 34, 23);
                }
            }

            for (int i = 0; i < options.Length; i++)
            {
                int option = i;
                Button button = PracticeButton(options[i], (i - 1) * 234, -104, 205, () => answer(option));
                if (first == null) first = button;
            }
            PracticeButton("Về làng", -280, -192, 152, back);
            if (readAloud != null)
                PracticeButton("Đọc thành tiếng", 238, -192, 245, readAloud);
            first?.Select();
        }

        internal void ShowSpeaking(string prompt, string model, string audio, Action microphone, Action done, Action back)
        {
            ShowPlacementPage("Nói");
            PracticeText("Trả lời thành tiếng.", 91, 52, 30, true);
            PracticeText(prompt, 26, 50, 27, true);
            PracticeText(model, -38, 47, 25);
            AddAudioButton("Nghe Mira hỏi", audio, -221, -110).Select();
            PracticeButton("Nói qua micro", 221, -110, 230, microphone, true);
            PracticeButton("Tự luyện", 244, -192, 220, done);
            PracticeButton("Về làng", -280, -192, 152, back);
        }

        internal void ShowWriting(string prompt, string[] words, List<int> order, Action<int> add, Action clear, Action back,
            Action freeWriting = null)
        {
            ShowPlacementPage("Viết");
            PracticeText(prompt, 93, 80, 30, true);
            if (order.Count > 0)
                PracticeText(string.Join(" ", order.ConvertAll(index => words[index])), 13, 69, 29, true);

            Button first = null;
            for (int i = 0; i < words.Length; i++)
            {
                int index = i;
                Button tile = PracticeButton(words[i], (i - 2) * 143, -83, 126, () => add(index));
                tile.interactable = !order.Contains(index);
                if (tile.interactable && first == null) first = tile;
            }
            first?.Select();
            PracticeButton("Về làng", -280, -192, 152, back);
            if (freeWriting != null) PracticeButton("Tự viết", 0, -192, 172, freeWriting);
            PracticeButton("Xóa câu", 280, -192, 152, clear).interactable = order.Count > 0;
        }

        internal void ShowPracticeFeedback(string title, string message, string action, Action next,
            string secondary, Action secondaryAction, Action details = null)
        {
            ShowPlacementPage();
            PracticeText(title, 122, 70, 35, true);
            if (title == "Chưa đúng" || message.Contains("Chỗ cần sửa:"))
                AddSpokenText(message,-17,201,19,feedback:true);
            else PracticeText(message, 29, 102, 26);
            PracticeButton(action, 230, -192, 232, next, true).Select();
            if (secondaryAction != null)
                PracticeButton(secondary, -280, -192, 152, secondaryAction);
            if (details != null)
                PracticeButton("Xem giải thích", -25, -192, 230, details);
        }

        private AudioClip studioClip;
        private Button AddAudioButton(string title, string audio, float x, float y)
        {
            if (studioClip != null) Destroy(studioClip);
            AudioClip clip = audio != null && audio.StartsWith("studio:")
                ? (studioClip = StudioActivity.LoadClip(audio.Substring(7)))
                : Resources.Load<AudioClip>("LearningAudio/" + audio);
            Button button = PracticeButton(clip == null ? "Thiếu âm thanh" : title, x, y, 200, () => PlayPracticeAudio(clip));
            button.interactable = clip != null;
            return button;
        }

        internal void PlayPracticeAudio(AudioClip clip)
        {
            if (practiceAudio == null) practiceAudio = gameObject.AddComponent<AudioSource>();
            practiceAudio.playOnAwake = false;
            practiceAudio.priority = 32;
            practiceAudio.Stop();
            practiceAudio.clip = clip;
            practiceAudio.Play();
        }

        internal void StopPracticeAudio()
        {
            if (practiceAudio != null) practiceAudio.Stop();
        }

        private void PracticeText(string text, float y, float height, int size, bool bold = false)
        {
            Label(placementPage, text, size, Ink, Center, new Vector2(0, y), new Vector2(720, height),
                TextAnchor.MiddleLeft, bold);
        }

        private Button PracticeButton(string title, float x, float y, float width, Action action, bool primary = false)
        {
            return MakeButton(title, Center, new Vector2(x, y), new Vector2(width, 54),
                primary ? Amber : Teal, primary ? Ink : Paper, action, placementPage);
        }
    }
}
