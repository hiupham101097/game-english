using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed partial class FoundationUi
    {
        internal void ShowDailyReviewHome(string level, string schedule, string reason, string action, Action start,
            DailyReview gap, Action beginGap, Action back)
        {
            ShowPlacementPage("Ôn hôm nay · " + level);
            PracticeText(schedule, 119, 42, 23, true);
            PracticeText(reason, 66, 60, 20);
            Button primary = start == null ? null : PracticeButton(action, 0, 0, 288, start, true);
            if (gap != null)
            {
                PracticeText("Điền từ · " + gap.Topic, -62, 34, 20, true);
                PracticeText(gap.Status, -112, 64, 18);
            }
            Button leave = PracticeButton("Về bài học", -258, -192, 194, back);
            Button gapButton = gap != null && gap.Due ? PracticeButton("Bắt đầu ôn", 241, -192, 221, beginGap, true) : null;
            (primary ?? gapButton ?? leave).Select();
        }

        internal void ShowDailyReviewCard(string title, ReviewCard card, Action back, Action<int> answer)
        {
            ShowPlacementPage(title);
            PracticeText(card.prompt, 95, 95, 23, true);
            for (int i = 0; i < card.options.Length; i++)
            {
                int selection = i;
                Button option = DrillButton(card.options[i], 0, 12 - i * 49, 645, () => answer(selection));
                if (i == 0) option.Select();
            }
            PracticeButton("Quay lại", -260, -192, 192, back);
        }

        internal void ShowLibraryCourseMenu(string level, int done, int total, int pending, Action<int> start,
            Action review, Action back, Action guided)
        {
            ShowPlacementPage(level + " · Luyện theo chặng");
            PracticeText($"Đã khớp mẫu ở {done}/{total} dạng", 126, 38, 20, true);
            for (int i = 0; i < LibraryCourse.Tracks.Length; i++)
            {
                int index = i;
                Button track = PracticeButton(LibraryCourse.Tracks[i], i % 2 == 0 ? -183 : 183,
                    54 - i / 2 * 75, 344, () => start(index), guided == null && i == 3);
                if (guided == null && i == 3) track.Select();
            }
            PracticeButton("Về bài học", -257, -192, 193, back);
            if (guided != null) PracticeButton("Buổi học 4 kỹ năng", 0, -112, 310, guided, true).Select();
            Button saved = PracticeButton($"Ôn câu đã lưu ({pending})", 218, -192, 281, review);
            saved.interactable = pending > 0;
        }

        // Each sheet is a 3 by 3 grid in reading order. Items refer to subjects, not screen coordinates.
        private static readonly string[] ChildArt = { "watering", "seeds", "flowers", "indoors", "sunshine", "hose", "storm", "rabbit", "poll" };
        private static readonly string[] TeenArt = { "bridge", "backpack", "water", "shelter", "mist", "photo", "hikers", "map", "stairs" };
        private static readonly string[] AdultArt = { "library", "cafe", "market", "meeting", "phone", "restaurant", "printer", "letter", "queue" };
        private static readonly string[] SharedArt = { "borrow", "garden", "turns", "fork", "mountain", "route", "shop", "parcel", "report" };

        private static void LessonIllustration(RectTransform rect, DrillSet set, string subject = null)
        {
            string[] subjects = set.age == "Child" ? ChildArt : set.age == "Adult" ? AdultArt : TeenArt;
            int cell = Array.IndexOf(subjects, subject);
            bool personal = cell >= 0;
            var picture = AddArtwork(rect, personal ? "Practice" + set.age : "LessonScenes");
            if (!personal || picture.texture == null)
            {
                if (personal) picture.texture = Resources.Load<Texture2D>("Visuals/LessonScenes");
                cell = Array.IndexOf(SharedArt, subject);
                if (cell < 0)
                {
                    int group = set.age == "Child" ? 0 : set.age == "Adult" ? 2 : 1;
                    cell = group * 3 + (set.level[0] == 'A' ? 0 : set.level[0] == 'B' ? 1 : 2);
                }
                personal = false;
            }
            if (picture.texture == null)
            {
                picture.texture = Resources.Load<Texture2D>("Visuals/" + set.image);
                picture.color = picture.texture == null ? Color.clear : Color.white;
                return;
            }
            picture.color = Color.white;
            float scale = rect.sizeDelta.x / rect.sizeDelta.y * picture.texture.height / picture.texture.width;
            float w = Mathf.Min(.321f, .316f * scale);
            float h = w / scale;
            float x = (cell % 3 + .5f) / 3, y = (2 - cell / 3 + .5f) / 3;
            if (personal && subject == "backpack")
            {
                // Keep the map lying outside the bag out of the translation prompt.
                w = .15f;
                h = w / scale;
                x = .416f;
            }
            picture.uvRect = new Rect(x - w / 2, y - h / 2, w, h);
        }

        internal void ShowGuidedIntro(DrillSet set, GuidedLesson lesson, string focus, Action begin, Action practice, Action back)
        {
            ShowPlacementPage(set.level + " · Buổi học 4 kỹ năng");
            RectTransform art = Rect("Bối cảnh buổi học", placementPage);
            Place(art, Center, new Vector2(-242, 55), new Vector2(236, 158));
            LessonIllustration(art, set);
            Label(placementPage, lesson.objective, 23, Ink, Center, new Vector2(126, 115), new Vector2(468, 57),
                TextAnchor.MiddleLeft, true);
            Label(placementPage, lesson.phrase + "\n" + lesson.usage, 19, Teal, Center,
                new Vector2(126, 56), new Vector2(468, 61), TextAnchor.MiddleLeft);
            Label(placementPage, lesson.example + "\n" + lesson.translation, 18, Ink, Center,
                new Vector2(126, -10), new Vector2(468, 70), TextAnchor.MiddleLeft);
            Rule(placementPage, Center, 0, -48, 720, 1, new Color32(203, 184, 145, 180));
            PracticeText(lesson.contrast, -81, 59, 19);
            if (focus != null) PracticeText("Mục tiêu bạn đã chọn · " + focus, -133, 34, 19, true);
            PracticeButton("Về các chặng", -258, -192, 194, back);
            if (practice != null) PracticeButton("Luyện " + focus.ToLowerInvariant(), -14, -192, 205, practice);
            PracticeButton("Bắt đầu buổi học", 229, -192, 246, begin, true).Select();
        }

        internal void ShowGuidedTask(string title, GuidedTask task, bool speaking, string draft, Action<string> change,
            Action submit, Action skip, Action back)
        {
            ShowPlacementPage(title);
            PracticeText(task.prompt, 101, 90, 22, true);
            PracticeText(task.checklist, 22, 55, 18);
            PracticeButton("Về các chặng", -258, -192, 194, back);
            PracticeButton("Luyện sau", 0, -192, 174, skip);
            Button next = PracticeButton(speaking ? "Nói qua micro" : "Đối chiếu bài viết", 233, -192, 238, submit, true);
            if (speaking)
            {
                next.Select();
                return;
            }
            InputField input = AddWritingInput(draft, -86, 110);
            next.interactable = LibraryCourse.HasGuidedResponse(draft);
            input.onValueChanged.AddListener(value =>
            {
                change(value);
                next.interactable = LibraryCourse.HasGuidedResponse(value);
            });
            input.Select();
        }

        internal void ShowGuidedSummary(int correct, int submitted, int practiced, Action<int> choose, Action back)
        {
            ShowPlacementPage("Tổng kết buổi học");
            PracticeText("Bạn muốn luyện kỹ năng nào ở buổi sau?", 109, 52, 23, true);
            for (int i = 0; i < LibraryCourse.SkillNames.Length; i++)
            {
                int skill = i;
                int bit = 1 << i;
                string status = (correct & bit) != 0 ? "Đã trả lời đúng" :
                    (submitted & bit) != 0 ? "Có bài, chưa chấm" :
                    (practiced & bit) != 0 ? "Cần luyện thêm" : "Chưa mở trong lượt này";
                Button button = PracticeButton(LibraryCourse.SkillNames[i] + " · " + status,
                    i % 2 == 0 ? -183 : 183, 39 - i / 2 * 74, 350, () => choose(skill));
                button.GetComponentInChildren<Text>().fontSize = 19;
                if (i == 0) button.Select();
            }
            PracticeButton("Về các chặng", -257, -192, 193, back);
        }

        internal void ShowLibraryCourseStep(string title, DrillItem item, CourseMode mode, bool hint,
            string draft, HashSet<int> paired, int selected, int pairOffset, string pairFeedback, Action<int> select, Action<int> pair,
            Action<string> change, Action submit, Action toggleHint, Action microphone, Action skip, Action back)
        {
            ShowPlacementPage(title);
            PracticeButton("Về các chặng", -260, -192, 192, back);
            PracticeButton(hint ? "Ẩn gợi ý" : "Gợi ý", 0, -192, 164, toggleHint);
            if (mode == CourseMode.Match)
            {
                ShowCoursePairs(item, hint, paired, selected, pairOffset, pairFeedback, select, pair);
                return;
            }

            bool reading = mode == CourseMode.Read;
            bool hasAudio = !string.IsNullOrEmpty(item.audio);
            if (reading) PracticeText(item.passage, 102, 87, 18);
            PracticeText(item.prompt, reading ? 35 : hasAudio ? 92 : 95, reading ? 47 : 78, 21, true);
            if (hint) PracticeText(item.hint, reading ? -1 : 30, 34, 17);
            Button hear = hasAudio ? AddAudioButton(mode == CourseMode.Repeat ? "Nghe câu mẫu" : "Nghe đoạn ghi âm",
                item.audio, mode == CourseMode.Repeat ? 0 : -245, mode == CourseMode.Repeat ? -45 : -29) : null;
            if (mode == CourseMode.Repeat)
            {
                PracticeButton("Nói qua micro", 239, -109, 235, microphone, true);
                PracticeButton("Luyện sau", 248, -192, 217, skip);
                if (hear != null && hear.interactable) hear.Select();
                return;
            }
            if (hear != null && !hear.interactable)
            {
                PracticeButton("Luyện sau", 248, -192, 217, skip).Select();
                return;
            }

            if (LibraryCourse.UsesChoices(mode))
            {
                for (int i = 0; i < item.choices.Length; i++)
                {
                    int index = i;
                    Button choice = DrillButton(item.choices[i], hasAudio ? 109 : 0, -38 - i * 47, hasAudio ? 493 : 708,
                        () => select(index));
                    if (i == 0 && (hear == null || !hear.interactable)) choice.Select();
                }
                if (hear != null && hear.interactable) hear.Select();
                return;
            }

            InputField input = AddWritingInput(draft, -99, 69, mode == CourseMode.Dictation ?
                "Gõ câu tiếng Anh bạn nghe được" : "Nhập bản dịch tiếng Anh", 240);
            Button check = PracticeButton("Kiểm tra", 252, -192, 204, submit, true);
            check.interactable = !string.IsNullOrWhiteSpace(draft);
            input.onValueChanged.AddListener(value =>
            {
                change(value);
                check.interactable = !string.IsNullOrWhiteSpace(value);
            });
            if (hear != null && hear.interactable) hear.Select();
            else input.Select();
        }

        private void ShowCoursePairs(DrillItem item, bool hint, HashSet<int> paired, int selected, int pairOffset,
            string feedback, Action<int> select, Action<int> pair)
        {
            PracticeText(item.prompt, 115, 40, 22, true);
            if (hint) PracticeText(item.hint, 72, 40, 17);
            Button firstTerm = null;
            Button firstMeaning = null;
            for (int row = 0; row < item.matches.Length; row++)
            {
                int left = row;
                int right = (row + pairOffset) % item.matches.Length;
                float y = 18 - row * 51;
                string word = (paired.Contains(left) ? "✓ " : selected == left ? "› " : "") + item.tiles[left];
                Button term = DrillButton(word, -182, y, 345, () => select(left));
                term.name = item.tiles[left];
                term.interactable = !paired.Contains(left);
                if (firstTerm == null && term.interactable) firstTerm = term;
                Button meaning = DrillButton((paired.Contains(right) ? "✓ " : "") + item.matches[right], 182, y, 345,
                    () => pair(right));
                meaning.name = item.matches[right];
                meaning.interactable = selected >= 0 && !paired.Contains(right);
                if (firstMeaning == null && meaning.interactable) firstMeaning = meaning;
            }
            PracticeText(feedback, -124, 48, 18);
            (firstMeaning ?? firstTerm)?.Select();
        }

        internal void ShowLibraryCourseSummary(int count, int pending, Action back, Action review)
        {
            ShowPlacementPage("Tổng kết chặng luyện");
            PracticeText($"Đã đi qua {count} dạng trong chặng này.", 74, 47, 25, true);
            PracticeText(pending == 0 ? "Bạn đã xử lý hết các câu cần ôn ở cấp này." :
                $"Còn {pending} dạng đã lưu để ôn lại. Bạn có thể mở lại ở lần chơi sau.", 10, 83, 22);
            PracticeButton("Về các chặng", -259, -192, 192, back).Select();
            if (pending > 0) PracticeButton("Ôn câu đã lưu", 238, -192, 224, review, true);
        }
    }
}
