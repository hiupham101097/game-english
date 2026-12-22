using System;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed partial class FoundationUi
    {
        internal void ShowPlacementReceptive(string title, string prompt, string[] options,
            Action<int> submit, Action back, string audio = null)
        {
            ShowPlacementPage(title);
            AddSpokenText(prompt, audio == null ? 84 : 101, audio == null ? 143 : 105, 21);
            Button[] answers = new Button[options.Length];
            Button first = null;
            if (audio != null)
            {
                AudioClip clip = Resources.Load<AudioClip>("LearningAudio/" + audio);
                first = MakeButton(clip == null ? "Thiếu âm thanh" : "Nghe đoạn ghi âm", Center,
                    new Vector2(-224, 22), new Vector2(255, 42), Amber, Ink, () =>
                {
                    PlayPracticeAudio(clip);
                    foreach (Button answer in answers) answer.interactable = true;
                }, placementPage);
                first.interactable = clip != null;
            }

            for (int i = 0; i < options.Length; ++i)
            {
                int option = i;
                answers[i] = MakeButton(options[i], Center, new Vector2(0, -29 - i * 49),
                    new Vector2(720, 43), Teal, Paper,
                    () => submit(option), placementPage);
                answers[i].interactable = audio == null;
            }

            PracticeButton("Quay lại", -282, -192, 150, back);
            if (audio != null && !first.interactable)
                PracticeButton("Tiếp tục khi thiếu âm thanh", 201, -192, 316, () => submit(-1)).Select();
            else (first ?? answers[0]).Select();
        }

        internal void ShowPlacementReview(EnglishLevel band, string[] notes, Action back, Action<Action> setBack,
            Action editWriting)
        {
            ShowPlacementPage(band + " · Nhận xét bài đánh giá");
            setBack(back);
            string[] skills = { "Nghe", "Nói", "Đọc", "Viết" };
            for (int i = 0; i < skills.Length; i++)
            {
                int section = i;
                if (string.IsNullOrEmpty(notes[i])) continue;
                PracticeButton("Xem nhận xét " + skills[i].ToLowerInvariant(), 0, 105 - i * 62, 490, () =>
                {
                    ShowPlacementPage(band + " · " + skills[section]);
                    AddSpokenText(notes[section], 31, 244, 21, feedback: true);
                    Action returnToList = () => ShowPlacementReview(band, notes, back, setBack, editWriting);
                    setBack(returnToList);
                    PracticeButton("Về nhận xét", -250, -192, 205, returnToList, true).Select();
                    if (section == (int)PlacementSection.Writing && editWriting != null)
                        PracticeButton("Sửa bài viết", 241, -192, 220, editWriting);
                });
            }
            PracticeButton("Về kết quả", -266, -192, 185, back).Select();
        }

        internal void ShowPlacementWriting(string level, WritingTask task, string draft, Action<string> change,
            Action<SpokenResult> submit, Action skip, Action back, string[] criteria)
        {
            ShowPlacementPage(level + " · Viết (4/4) · " + task.Genre);
            AddSpokenText(task.Prompt, 102, 95, 20);
            Text status = Label(placementPage, "", 17, Teal, Center, new Vector2(0, -139),
                new Vector2(720, 41), TextAnchor.MiddleLeft).GetComponent<Text>();
            InputField input = AddWritingInput(draft, -25, 175);
            PracticeButton("Quay lại", -282, -192, 150, back);
            PracticeButton("Chưa nộp bài", 0, -192, 210, skip);
            RectTransform page = placementPage;
            var reviewer = new LocalSpeechReview();
            Button send = null;
            send = PracticeButton("Nộp bài viết", 245, -192, 222, () =>
            {
                if (!reviewer.WritingAvailable())
                {
                    status.text = "Chưa mở được bộ chấm bài. Bạn có thể quay lại hoặc chọn Chưa nộp bài.";
                    return;
                }

                input.interactable = false;
                send.interactable = false;
                status.text = "Đang đánh giá bài viết…";
                var cancellation = new CancellationTokenSource();
                StartCoroutine(WaitForWritingReview(page, cancellation,
                    reviewer.CheckWriting(level, task, input.text, cancellation.Token, criteria), result =>
                    {
                        if (result != null)
                        {
                            submit(result);
                            return;
                        }
                        input.interactable = true;
                        send.interactable = true;
                        status.text = "Chưa chấm được bài. Bạn có thể thử nộp lại.";
                    }));
            }, true);

            void Refresh(string value)
            {
                int count = WritingTask.CountWords(value);
                send.interactable = count >= task.Min && count <= task.Max;
                status.text = $"{count} từ · Yêu cầu {task.Min}–{task.Max} từ";
            }
            input.onValueChanged.AddListener(value =>
            {
                change(value);
                Refresh(value);
            });
            Refresh(draft);
            input.Select();
        }
    }
}
