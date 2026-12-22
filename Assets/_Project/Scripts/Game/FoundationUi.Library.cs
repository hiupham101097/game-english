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
        internal void ShowLibraryLevels(LibraryLesson[] lessons, LibraryLesson[] continuations, Action<int> select,
            Action openPlan, Action back, Action extraReading, Action activities = null)
        {
            ShowPlacementPage("Thư viện");
            PracticeButton("Bài của bạn", 234, 112, 252, openPlan, true).Select();
            Label(placementPage, "Chọn trình độ", 28, Ink, Center, new Vector2(-143, 112),
                new Vector2(434, 56), TextAnchor.MiddleLeft, true);
            for (int i = 0; i < lessons.Length; i++)
            {
                int index = i;
                LibraryLesson lesson = lessons[i];
                float x = i % 2 == 0 ? -185 : 185;
                float y = 36 - i / 2 * 75;
                bool complete = lesson.Complete && continuations[i].Complete;
                Button button = MakeButton(lesson.topic + (complete ? " ✓" : ""), Center, new Vector2(x, y),
                    new Vector2(350, 60), Teal, Paper, () => select(index), placementPage);
                button.name = lesson.level;
                var topic = button.GetComponentInChildren<Text>();
                topic.alignment = TextAnchor.MiddleLeft;
                topic.fontSize = 18;
                Place(topic.rectTransform, Center, new Vector2(33, 0), new Vector2(260, 54));
                // Balance wrapped titles instead of leaving a single word on line two.
                if (topic.preferredWidth > topic.rectTransform.rect.width)
                {
                    int split = topic.text.IndexOf(' ', topic.text.Length / 2);
                    if (split > 0 && split < topic.text.Length - 3)
                        topic.text = topic.text.Substring(0, split) + "\n" + topic.text.Substring(split + 1);
                }
                Label(button.transform, lesson.level, 22, Jade, Center, new Vector2(-141, 0),
                    new Vector2(60, 42), TextAnchor.MiddleCenter, true);
                Rule(button.transform, Center, -112, 0, 1, 30, new Color32(119, 158, 144, 160));
            }
            PracticeButton("Về làng", -280, -196, 160, back);
            if (activities != null) PracticeButton("Luyện thêm", -48, -196, 228, activities);
            if (extraReading != null)
                PracticeButton("Câu hỏi bổ sung", 238, -196, 244, extraReading);
        }

        internal void ShowLibrarySkills(LibraryLesson lesson, LearningSituation situation, Action<PracticeSkill> select,
            Action back, Action guide, string otherLabel, Action otherLesson, Action drills, Action course, Action daily, Action history)
        {
            ShowPlacementPage(lesson.level + " · " + (situation?.Topic ?? lesson.topic));
            PracticeButton("Tiến bộ", 0, 121, 230, history);
            string[] names = { "Nghe", "Nói", "Đọc", "Viết" };
            for (int i = 0; i < names.Length; i++)
            {
                var skill = (PracticeSkill)i;
                string status = lesson.Status(skill, situation, out bool done);
                Button button = PracticeButton(names[i] + (status.Length == 0 ? "" : " · " + status),
                    (i % 2 == 0) ? -184 : 184, 43 - i / 2 * 80, 350, () => select(skill), done);
                button.name = names[i];
                if (i == 0) button.Select();
            }
            PracticeButton("Chọn cấp", -280, -192, 152, back);
            PracticeButton("Tra cứu", 0, -192, 176, guide);
            PracticeButton(otherLabel, 241, -192, 228, otherLesson);
            if (drills != null) PracticeButton("Ôn nhanh", daily != null ? -244 : course == null ? 0 : -183,
                -111, daily != null ? 220 : 296, drills);
            if (course != null) PracticeButton("Luyện theo chặng", daily != null ? 0 : drills == null ? 0 : 183,
                -111, daily != null ? 230 : 296, course, true);
            if (daily != null) PracticeButton("Ôn hôm nay", 244, -111, 220, daily);
        }

        internal void ShowHistory(string level, SkillHistory[] records, int priority, Action<PracticeSkill> practice, Action back)
        {
            ShowPlacementPage("Tiến bộ · " + level);
            string[] names = { "Nghe", "Nói", "Đọc", "Viết" };
            Label(placementPage, "Gợi ý luyện " + names[priority].ToLowerInvariant() + " trước  ·  Ôn sau 1, 7 và 30 ngày",
                20, Ink, Center, new Vector2(0, 139), new Vector2(720, 52), TextAnchor.MiddleLeft, true);
            for (int i = 0; i < records.Length; i++)
            {
                int index = i;
                float y = 80 - i * 65;
                var button = PracticeButton(names[i], -280, y, 150, () => practice((PracticeSkill)index), i == priority);
                if (i == priority) button.Select();
                Label(placementPage, records[i].Summary(), 18, Ink, Center, new Vector2(90, y),
                    new Vector2(540, 58), TextAnchor.MiddleLeft);
            }
            PracticeButton("Về bài học", -250, -192, 210, back);
        }

        internal void ShowLibraryGuide(string level, LibraryGuide guide, Action back, int tab = 0, int termIndex = 0)
        {
            string[] tabs = { "Hướng dẫn", "Từ vựng", "Ngữ pháp" };
            ShowPlacementPage(level + " · Tra cứu");
            for (int i = 0; i < tabs.Length; i++)
            {
                int index = i;
                Button button = PracticeButton(tabs[i], (i - 1) * 240, 124, 216,
                    () => ShowLibraryGuide(level, guide, back, index), tab == i);
                if (tab == i) button.Select();
            }

            LibraryTerm term = guide.terms[termIndex];
            string body = tab switch
            {
                1 => $"{term.term}  {term.pronunciation}  ·  {term.category}\n\n{term.meaning}\n\n{term.usage}\n\n{term.example}\n{term.translation}",
                2 => guide.grammar,
                _ => guide.objective + "\n\nNghe • " + guide.steps[0] + "\n\nNói • " + guide.steps[1] +
                    "\n\nĐọc • " + guide.steps[2] + "\n\nViết • " + guide.steps[3],
            };
            AddSpokenText(body, -28, 242, 19);
            PracticeButton("Về bài đang luyện", -236, -192, 242, back);
            if (tab == 1 && termIndex > 0)
                PracticeButton("Từ trước", 30, -192, 164, () => ShowLibraryGuide(level, guide, back, tab, termIndex - 1));
            if (tab == 1 && termIndex + 1 < guide.terms.Length)
                PracticeButton("Từ tiếp", 251, -192, 164, () => ShowLibraryGuide(level, guide, back, tab, termIndex + 1));
        }

        internal void ShowLibraryQuestion(string level, PracticeQuestion question, string passage, bool transcript,
            Action toggle, Action<int> choose, Action back, string backLabel = "Về bài học", Action readAloud = null,
            Action guide = null, Action played = null)
        {
            bool listening = passage == null;
            ShowPlacementPage(level + (listening ? " · Nghe" : " · Đọc"));
            Button focus = null;
            if (listening)
            {
                focus = AddAudioButton("Nghe bài", question.audio, -250, 137);
                if (played != null) focus.onClick.AddListener(() => played());
                if (focus.interactable)
                    PracticeButton(transcript ? "Ẩn lời thoại" : "Xem lời thoại", 250, 137, 205, toggle);
                if (transcript || !focus.interactable)
                    PracticeText(question.transcript, 58, 100, 17);
                PracticeText(question.prompt, -10, 36, 20, true);
            }
            else
            {
                PracticeText(passage, 102, 118, 20);
                PracticeText(question.prompt, 14, 54, 22, true);
            }

            for (int i = 0; i < question.options.Length; i++)
            {
                int index = i;
                string option = question.options[i];
                Button answer = MakeButton(option, Center, new Vector2(0, (listening ? -46 : -38) - 45 * i), new Vector2(720, 38),
                    Teal, Paper, () => choose(index), placementPage);
                var caption = answer.GetComponentInChildren<Text>();
                Place(caption.rectTransform, Center, new Vector2(22, 0), new Vector2(644, 38));
                caption.alignment = TextAnchor.MiddleLeft;
                caption.fontSize = 19;
                Label(answer.transform, ((char)('A' + i)).ToString(), 16, Teal, Center, new Vector2(-334, 0),
                    new Vector2(40, 34), TextAnchor.MiddleCenter, true);
                Rule(answer.transform, Center, -311, 0, 1, 20, new Color32(119, 158, 144, 155));
                if (focus == null || !focus.interactable) focus = answer;
            }
            PracticeButton(backLabel, -260, -192, 192, back);
            if (guide != null)
                PracticeButton("Tra cứu", 0, -192, 176, guide);
            if (readAloud != null)
                PracticeButton("Đọc thành tiếng", 238, -192, 245, readAloud);
            focus.Select();
        }

        internal void StudioPicker(StudioActivity[] items, int page, Action<int> choose, Action<int> turn, Action back)
        {
            int pages = (items.Length + 4) / 5;
            ShowPlacementPage($"Luyện thêm · {items[0].level} · {page+1}/{pages}");
            for (int i=0; i<5 && page*5+i<items.Length; i++)
            {
                int n=page*5+i;
                var item=items[n];
                string skill=item.Listening ? "Nghe" : item.skill=="Speaking" ? "Nói" : "Viết";
                var b=PracticeButton(skill+" · "+item.title,0,126-i*62,710,()=>choose(n));
                if(i==0)b.Select();
            }
            PracticeButton("Quay lại",-268,-192,180,back);
            if(page>0) PracticeButton("Trang trước",0,-192,190,()=>turn(page-1));
            if(page+1<pages) PracticeButton("Trang sau",254,-192,190,()=>turn(page+1));
        }

        internal void StudioGuide(string title, string text, Action back)
        {
            ShowPlacementPage(title);
            AddSpokenText(text,20,278,20);
            PracticeButton("Quay lại",0,-192,200,back,true).Select();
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

        internal void ShowLibrarySpeaking(string level, string prompt, Action microphone, Action showModel, Action back,
            Action guide, bool rubric = false)
        {
            ShowPlacementPage(level + " · Nói");
            PracticeText(prompt, 65, 155, 26, true);
            PracticeButton("Về bài học", -260, -192, 192, back);
            PracticeButton(rubric ? "Tiêu chí" : "Tra cứu", 0, -192, 176, guide);
            PracticeButton("Nói qua micro", 225, -113, 260, microphone, true).Select();
            PracticeButton("Xem bài mẫu", 246, -192, 224, showModel);
        }

        internal void ShowLibraryWriting(string level, WritingTask task, int index, string draft, Action<string> change,
            Action<int> choose, Action showModel, Action save, Action back, Action guide = null, bool showOtherGenres = true,
            Action<SpokenResult> reviewed = null, string[] criteria = null)
        {
            ShowPlacementPage(level + " · Viết");
            if (guide != null)
                MakeButton(criteria == null ? "Tra cứu" : "Tiêu chí", Center, new Vector2(280, 207), new Vector2(160, 34), Teal, Paper, guide, placementPage);
            var difficulty = Enum.Parse<EnglishLevel>(level);
            for (int i = 0; showOtherGenres && i < 3; ++i)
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
                    review.CheckWriting(level, task, input.text, active.Token, criteria), result =>
                    {
                        active = null;
                        input.interactable = true;
                        Refresh(input.text);
                        if (result == null) status.text = "Chưa kiểm tra được. Bản nháp đã lưu, hãy thử lại.";
                        else
                        {
                            reviewed?.Invoke(result);
                            ShowWritingFeedback(result, () => choose(index));
                        }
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

        private InputField AddWritingInput(string draft, float y, float height,
            string placeholder = "Nhập bài viết bằng tiếng Anh", int limit = 1600)
        {
            RectTransform box = Rect("Bài viết", placementPage);
            Place(box, Center, new Vector2(0, y), new Vector2(720, height));
            Image plate = Panel(box, new Color32(232, 237, 222, 255), true);
            var input = box.gameObject.AddComponent<InputField>();
            input.targetGraphic = plate;
            input.textComponent = Label(box, "Draft", 19, Ink, Center, Vector2.zero, new Vector2(687, height - 19),
                TextAnchor.UpperLeft).GetComponent<Text>();
            input.placeholder = Label(box, placeholder, 19, Teal, Center, Vector2.zero, new Vector2(687, height - 19),
                TextAnchor.UpperLeft).GetComponent<Text>();
            input.lineType = InputField.LineType.MultiLineNewline;
            input.characterLimit = limit;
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
            AddSpokenText(result.Summary, 50, 210, 22, feedback: true);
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

        internal void ShowLibraryModel(string model, Action back, Action finish)
        {
            ShowPlacementPage("Bài mẫu");
            PracticeText(model, 49, 180, 26);
            PracticeButton("Quay lại", -280, -192, 152, back);
            PracticeButton("Về bài học", 246, -192, 224, finish, true).Select();
        }
    }
}
