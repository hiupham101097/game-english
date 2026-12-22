using System;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed partial class FoundationUi
    {
        internal void ShowBreakfastActivity(MiraBreakfastActivity task, string draft, Action<string> change,
            Action<string> submit, Action microphone, Action leave)
        {
            string stage = task.stage switch
            {
                "learn" => "Học từ",
                "practice" => "Luyện tập",
                "apply" => "Vận dụng",
                "check" => "Kiểm tra",
                _ => "Ôn tập",
            };
            ShowPlacementPage(task.level + " · " + stage);
            PracticeText(task.objective, 132, 34, 18, true);
            AddSpokenText(task.prompt + (task.mode == "repeat" ? "\n" + task.transcript : ""), 69, 84, 22);
            PracticeButton("Về làng", -282, -192, 152, leave);

            if (task.mode == "choice")
            {
                Button[] answers = new Button[task.options.Length];
                bool listening = !string.IsNullOrEmpty(task.audio);
                for (int i = 0; i < answers.Length; i++)
                {
                    string value = task.options[i];
                    answers[i] = PracticeButton(value, (i - 1) * 244, -97, 228, () => submit(value));
                    answers[i].interactable = !listening;
                }
                if (listening)
                    BreakfastAudio(task.audio, -20, () =>
                    {
                        foreach (Button answer in answers) answer.interactable = true;
                    }).Select();
                else answers[0].Select();
            }
            else if (task.mode == "text")
            {
                InputField input = AddWritingInput(draft, -43, 110);
                Button send = PracticeButton("Nộp câu", 242, -192, 220, () => submit(input.text), true);
                send.interactable = !string.IsNullOrWhiteSpace(draft);
                input.onValueChanged.AddListener(value =>
                {
                    send.interactable = !string.IsNullOrWhiteSpace(value);
                    change(value);
                });
                input.Select();
            }
            else
            {
                if (!string.IsNullOrEmpty(task.audio)) BreakfastAudio(task.audio, -55, null).Select();
                if (task.mode == "repeat")
                    PracticeButton("Nói qua micro", 0, -192, 222, microphone);
                PracticeButton(task.mode == "repeat" ? "Đã tự luyện" : "Tiếp tục", 242, -192, 220,
                    () => submit(""), true);
            }
        }

        private Button BreakfastAudio(string audio, float y, Action started)
        {
            AudioClip clip = Resources.Load<AudioClip>("LearningAudio/" + audio);
            Button button = PracticeButton(clip == null ? "Thiếu âm thanh" : "Nghe câu mẫu", 0, y, 220,
                () => { PlayPracticeAudio(clip); started?.Invoke(); });
            button.interactable = clip != null;
            return button;
        }

        internal void ShowBreakfastFeedback(string title, string message, string action, Action next, Action leave)
        {
            ShowPlacementPage(title);
            AddSpokenText(message, 29, 225, 22, feedback: true);
            PracticeButton("Về làng", -282, -192, 152, leave);
            PracticeButton(action, 240, -192, 229, next, true).Select();
        }

        internal void ShowBreakfastResult(int correct, int total, bool reviewed, Action review, Action next, Action leave,
            Action answers)
        {
            ShowPlacementPage("Bữa sáng cùng Mira");
            PracticeText($"Kiểm tra: {correct}/{total} câu đúng", 93, 72, 32, true);
            PracticeText(reviewed ? "Đã hoàn thành bài ôn." : "Ôn lại cách dùng eat và eats với một câu mới.",
                25, 52, 21);
            PracticeButton("Xem đáp án", -125, -67, 225, answers);
            PracticeButton(reviewed ? "Ôn lại" : "Ôn một câu", 125, -67, 225, review);
            PracticeButton("Về làng", -282, -192, 152, leave);
            PracticeButton("Học tiếp A1", 240, -192, 229, next, true).Select();
        }
    }
}
