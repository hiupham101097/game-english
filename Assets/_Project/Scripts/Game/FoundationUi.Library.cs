using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed partial class FoundationUi
    {
        internal void ShowLibraryLevels(LibraryLesson[] lessons, Action<int> select, Action openPlan, Action back,
            Action extraReading)
        {
            ShowPlacementPage("Thư viện");
            PracticeButton("Bài của bạn", -184, 129, 350, openPlan, true).Select();
            if (extraReading != null)
                PracticeButton("Câu hỏi bổ sung", 184, 129, 350, extraReading);
            for (int i = 0; i < lessons.Length; i++)
            {
                int index = i;
                LibraryLesson lesson = lessons[i];
                float x = (i % 2 == 0) ? -184 : 184;
                float y = 60 - i / 2 * 72;
                string heading = lesson.level + " · " + lesson.topic;
                if (lesson.Complete) heading += " ✓";
                Button button = PracticeButton(heading, x, y, 350, () => select(index), lesson.Complete);
                button.name = lesson.level;
            }
            PracticeButton("Về làng", -280, -192, 152, back);
        }

        internal void ShowLibrarySkills(LibraryLesson lesson, LearningSituation situation, Action<PracticeSkill> select, Action back)
        {
            ShowPlacementPage(lesson.level + " · " + (situation?.Topic ?? lesson.topic));
            string[] names = { "Nghe", "Nói", "Đọc", "Viết" };
            for (int i = 0; i < names.Length; i++)
            {
                var skill = (PracticeSkill)i;
                bool done = lesson.HasPracticed(skill, situation);
                Button button = PracticeButton(names[i] + (done ? " · Đã luyện" : ""),
                    (i % 2 == 0) ? -184 : 184, 43 - i / 2 * 80, 350, () => select(skill), done);
                button.name = names[i];
                if (i == 0) button.Select();
            }
            PracticeButton("Chọn cấp", -280, -192, 152, back);
        }

        internal void ShowLibraryQuestion(string level, PracticeQuestion question, string passage, bool transcript,
            Action toggle, Action<int> choose, Action back, string backLabel = "Về bài học", Action readAloud = null)
        {
            bool listening = passage == null;
            ShowPlacementPage(level + (listening ? " · Nghe" : " · Đọc"));
            Button focus = null;
            if (listening)
            {
                focus = AddAudioButton("Nghe bài", question.audio, -250, 137);
                if (focus.interactable)
                    PracticeButton(transcript ? "Ẩn lời thoại" : "Xem lời thoại", 250, 137, 205, toggle);
                if (transcript || !focus.interactable)
                    PracticeText(question.transcript, 52, 112, 17);
                PracticeText(question.prompt, -24, 40, 22, true);
            }
            else
            {
                PracticeText(passage, 101, 120, 20);
                PracticeText(question.prompt, 11, 50, 23, true);
            }

            for (int i = 0; i < question.options.Length; i++)
            {
                int index = i;
                string option = question.options[i];
                Button answer = MakeButton(option, Center, new Vector2(0, -61 - 41 * i), new Vector2(720, 36),
                    Teal, Paper, () => choose(index), placementPage);
                if (focus == null || !focus.interactable) focus = answer;
            }
            PracticeButton(backLabel, -260, -192, 192, back);
            if (readAloud != null)
                PracticeButton("Đọc thành tiếng", 238, -192, 245, readAloud);
            focus.Select();
        }

        internal void ShowStudioPlan(StudioPlan plan, int index, Action back, Action practice, Action previous, Action next)
        {
            StudioPlanStep step = plan.steps[index];
            ShowPlacementPage($"{plan.level} · Bước {index + 1}/{plan.steps.Length} · {step.SkillName}");
            PracticeText(plan.title, 112, 76, 30, true);
            PracticeText(step.instruction, 12, 104, 24);
            PracticeButton("Mở bài " + step.SkillName.ToLowerInvariant(), 0, -88, 233, practice, true).Select();
            PracticeButton("Chọn cấp", -280, -192, 152, back);
            if (previous != null)
                PracticeButton("Bước trước", 0, -192, 175, previous);
            if (next != null)
                PracticeButton("Bước tiếp", 246, -192, 224, next);
        }

        internal void ShowLibrarySpeaking(string level, string prompt, Action microphone, Action showModel, Action back)
        {
            ShowPlacementPage(level + " · Nói");
            PracticeText(prompt, 65, 155, 26, true);
            PracticeButton("Về bài học", -260, -192, 192, back);
            PracticeButton("Nói qua micro", 225, -113, 260, microphone, true).Select();
            PracticeButton("Xem bài mẫu", 246, -192, 224, showModel);
        }

        internal void ShowLibraryWriting(string level, WritingTask task, int index, string draft, Action<string> change,
            Action<int> choose, Action showModel, Action save, Action back)
        {
            ShowPlacementPage(level + " · Viết");
            var difficulty = Enum.Parse<EnglishLevel>(level);
            for (int i = 0; i < 3; ++i)
            {
                int slot = i;
                string genre = i == 0 ? "Theo chủ đề" : WritingTask.For(difficulty, i, null).Genre;
                MakeButton(genre, Center, new Vector2((i - 1) * 240, 132), new Vector2(224, 36),
                    i == index ? Amber : Teal, i == index ? Ink : Paper, () => choose(slot), placementPage);
            }
            PracticeText(task.Prompt, 64, 87, 18, true);
            Text guidance = Label(placementPage, "", 15, Teal, Center, new Vector2(0, 6), new Vector2(720, 31),
                TextAnchor.MiddleLeft).GetComponent<Text>();
            Text status = Label(placementPage, "", 15, Teal, Center, new Vector2(0, -141), new Vector2(720, 39),
                TextAnchor.MiddleLeft).GetComponent<Text>();

            InputField input = AddWritingInput(draft, -66, 112);

            PracticeButton("Về bài học", -260, -192, 192, back);
            Button compare = PracticeButton("Xem bài mẫu", 0, -192, 212, showModel);
            var review = new LocalSpeechReview();
            CancellationTokenSource active = null;
            RectTransform page = placementPage;
            Button check = null;
            check = PracticeButton("Kiểm tra bài", 250, -192, 217, () =>
            {
                if (!review.WritingAvailable())
                {
                    status.text = "Bộ phản hồi chưa sẵn sàng. Bạn vẫn có thể xem bài mẫu.";
                    return;
                }
                save();
                active = new CancellationTokenSource();
                input.interactable = false;
                compare.interactable = false;
                check.interactable = false;
                status.text = "Đang đọc bài và kiểm tra các ý…";
                StartCoroutine(WaitForWritingReview(page, active,
                    review.CheckWriting(level, task, input.text, active.Token), result =>
                    {
                        active = null;
                        input.interactable = true;
                        Refresh(input.text);
                        if (result == null) status.text = "Chưa kiểm tra được. Bản nháp đã lưu, hãy thử lại.";
                        else
                            ShowWritingFeedback(result, () => choose(index));
                    }));
            }, true);
            void Refresh(string value)
            {
                int words = WritingTask.CountWords(value);
                guidance.text = $"{words} từ · Gợi ý {task.Min}–{task.Max} từ · {task.Checklist}";
                compare.interactable = words > 0;
                check.interactable = words >= task.Min && words <= 180 && active == null;
                status.text = words > 180 ? "Rút gọn bài còn tối đa 180 từ để kiểm tra." :
                    words > 0 && words < task.Min ? $"Viết ít nhất {task.Min} từ để kiểm tra." : "";
            }
            input.onValueChanged.AddListener(value =>
            {
                change(value);
                Refresh(value);
            });
            Refresh(draft);
            input.Select();
        }

        private InputField AddWritingInput(string draft, float y, float height)
        {
            RectTransform box = Rect("Bài viết", placementPage);
            Place(box, Center, new Vector2(0, y), new Vector2(720, height));
            Image plate = Panel(box, new Color32(232, 237, 222, 255), true);
            var input = box.gameObject.AddComponent<InputField>();
            input.targetGraphic = plate;
            input.textComponent = Label(box, "Draft", 19, Ink, Center, Vector2.zero, new Vector2(687, height - 19),
                TextAnchor.UpperLeft).GetComponent<Text>();
            input.placeholder = Label(box, "Nhập bài viết bằng tiếng Anh", 19, Teal, Center, Vector2.zero, new Vector2(687, height - 19),
                TextAnchor.UpperLeft).GetComponent<Text>();
            input.lineType = InputField.LineType.MultiLineNewline;
            input.characterLimit = 1600;
            input.text = draft;
            return input;
        }

        private static IEnumerator WaitForWritingReview(RectTransform page, CancellationTokenSource cancel,
            Task<SpokenResult> job, Action<SpokenResult> complete)
        {
            try
            {
                while (!job.IsCompleted && page != null && page.gameObject.activeInHierarchy) yield return null;
                if (page == null || !page.gameObject.activeInHierarchy) yield break;
                complete(job.Status == TaskStatus.RanToCompletion ? job.Result : null);
            }
            finally
            {
                if (!job.IsCompleted) cancel.Cancel();
                cancel.Dispose();
            }
        }

        private void ShowWritingFeedback(SpokenResult result, Action back)
        {
            ShowPlacementPage(result.Heading);
            AddSpokenText(result.Summary, 50, 210, 22);
            PracticeButton("Sửa bài viết", 228, -192, 245, back, true).Select();
        }

        internal void ShowWritingExample(WritingTask task, Action back, Action finish)
        {
            ShowPlacementPage("Bài mẫu · " + task.Genre);
            AddSpokenText(task.Model, 42, 215, 22);
            PracticeText("Đối chiếu với bài của bạn. " + task.Checklist, -109, 62, 18);
            PracticeButton("Sửa bài viết", -243, -192, 222, back);
            PracticeButton("Đã tự đối chiếu", 228, -192, 245, finish, true).Select();
        }

        internal void ShowLibraryModel(string model, Action finish, Action back)
        {
            ShowPlacementPage("Bài mẫu");
            PracticeText(model, 49, 180, 26);
            PracticeButton("Quay lại", -280, -192, 152, back);
            PracticeButton("Đã luyện", 246, -192, 224, finish, true).Select();
        }
    }
}
