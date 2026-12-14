using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed partial class FoundationUi
    {
        private AudioSource practiceAudio;

        internal void ShowWordMatch(WordMatchCard card, int index, Action<int> choose, Action back)
        {
            ShowPlacementPage($"Ghép từ với Mira  ·  {index + 1}/{WordMatchContent.Cards.Length}");
            PracticeText("Chọn nghĩa tiếng Việt của từ này.", 98, 55, 25);
            Label(placementPage, card.Word, 64, Teal, Center, new Vector2(0, 14),
                new Vector2(720, 105), TextAnchor.MiddleCenter, true);
            for (int i = 0; i < card.Options.Length; i++)
            {
                int option = i;
                Button button = PracticeButton(card.Options[i], (i - 1) * 234, -104, 205, () => choose(option));
                if (i == 0) button.Select();
            }
            PracticeButton("Về làng", -280, -192, 152, back);
        }

        internal void ShowPracticeQuestion(string skill, string question, string[] options, int correct,
            string explanation, Action<bool, string> answer, string audio, string transcript,
            Action toggleTranscript, Action back)
        {
            ShowPlacementPage("Học cùng Mira  ·  " + skill);
            PracticeText(question, 78, 105, 30, true);
            if (audio != null)
            {
                AddAudioButton("Nghe câu mẫu", audio, -251, -5);
                if (Resources.Load<AudioClip>("LearningAudio/" + audio) == null)
                    PracticeText("Âm thanh chưa sẵn sàng. " + MiraLessonContent.ListeningTranscript, -164, 35, 19);
                else
                {
                    PracticeButton(transcript == null ? "Xem lời thoại" : "Ẩn lời thoại", 253, -5, 195, toggleTranscript);
                    if (transcript != null) PracticeText(transcript, -43, 34, 23);
                }
            }

            for (int i = 0; i < options.Length; i++)
            {
                bool matches = i == correct;
                PracticeButton(options[i], (i - 1) * 234, -104, 205, () => answer(matches, explanation));
            }
            PracticeButton("Về làng", -280, -192, 152, back).Select();
        }

        internal void ShowSpeaking(string model, string audio, Action done, Action back)
        {
            ShowPlacementPage("Học cùng Mira  ·  Nói");
            PracticeText("Nghe Mira rồi nói lại thành tiếng.", 91, 52, 32, true);
            PracticeText(model, 26, 50, 30, true);
            PracticeText("Thử thay “Mira” bằng tên của bạn.", -38, 47, 23);
            AddAudioButton("Nghe câu mẫu", audio, -221, -110).Select();
            PracticeButton("Đã luyện nói", 221, -110, 230, done, true);
            PracticeButton("Về làng", -280, -192, 152, back);
        }

        internal void ShowWriting(string[] words, List<int> order, Action<int> add, Action clear, Action back)
        {
            ShowPlacementPage("Học cùng Mira  ·  Viết");
            PracticeText("Xếp từ thành câu: “Tôi đến đây để học.”", 93, 80, 30, true);
            string attempt = order.Count == 0 ? "Chọn từng từ theo thứ tự." :
                string.Join(" ", order.ConvertAll(index => words[index]));
            PracticeText(attempt, 13, 69, 29, true);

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
            PracticeButton("Xóa câu", 280, -192, 152, clear).interactable = order.Count > 0;
        }

        internal void ShowPracticeFeedback(string title, string message, string detail, string action, Action next,
            string secondary, Action secondaryAction)
        {
            ShowPlacementPage("Học cùng Mira");
            PracticeText(title, 94, 70, 35, true);
            PracticeText(message, 3, 94, 26);
            if (detail != null)
                PracticeText("Mục tiêu tiếp theo: " + detail, -92, 64, 23);
            PracticeButton(action, 230, -192, 232, next, true).Select();
            if (secondaryAction != null)
                PracticeButton(secondary, -280, -192, 152, secondaryAction);
        }

        private Button AddAudioButton(string title, string audio, float x, float y)
        {
            AudioClip clip = Resources.Load<AudioClip>("LearningAudio/" + audio);
            Button button = PracticeButton(clip == null ? "Thiếu âm thanh" : title, x, y, 200, () =>
            {
                if (practiceAudio == null) practiceAudio = gameObject.AddComponent<AudioSource>();
                practiceAudio.playOnAwake = false;
                practiceAudio.Stop();
                practiceAudio.clip = clip;
                practiceAudio.Play();
            });
            button.interactable = clip != null;
            return button;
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
