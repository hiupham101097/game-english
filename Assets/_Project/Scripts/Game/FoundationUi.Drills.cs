using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed partial class FoundationUi
    {
        internal void ShowLibraryDrill(DrillSet set, DrillItem item, int mode, int step, int total, bool hint,
            string draft, List<int> tiles, Action<int> select, Action undo, Action<string> change, Action submit,
            Action toggleHint, Action back, int limit)
        {
            ShowPlacementPage($"{set.level} · {LibraryDrills.Modes[mode]} · {step}/{total}");
            RectTransform artwork = Rect("Minh họa tình huống", placementPage);
            Place(artwork, Center, new Vector2(-250, 78), new Vector2(204, 130));
            RawImage picture = AddArtwork(artwork, set.image);
            if (picture.texture != null)
            {
                float aspect = picture.texture.width / (float)picture.texture.height;
                float crop = 204f / (130f * aspect);
                picture.uvRect = crop < 1f ? new Rect((1f - crop) / 2f, 0, crop, 1) :
                    new Rect(0, (1f - 1f / crop) / 2f, 1, 1f / crop);
            }
            Label(placementPage, set.scene, 16, Teal, Center, new Vector2(-250, 0), new Vector2(204, 22),
                TextAnchor.MiddleCenter);
            Label(placementPage, item.prompt, 23, Ink, Center, new Vector2(104, 91), new Vector2(500, 91),
                TextAnchor.MiddleLeft, true);
            if (hint)
                Label(placementPage, item.hint, 17, Teal, Center, new Vector2(104, 29), new Vector2(500, 52),
                    TextAnchor.MiddleLeft);

            PracticeButton("Về bài học", mode == 1 ? -270 : -262, -192, mode == 1 ? 166 : 186, back);
            PracticeButton(hint ? "Ẩn gợi ý" : "Gợi ý", mode == 1 ? -91 : 0, -192, mode == 1 ? 154 : 174, toggleHint);
            if (mode == 0)
            {
                for (int i = 0; i < item.choices.Length; i++)
                {
                    int index = i;
                    Button choice = DrillButton(item.choices[i], 104, -32 - i * 48, 500, () => select(index));
                    if (i == 0) choice.Select();
                }
            }
            else if (mode == 1)
            {
                string arranged = string.Join(" ", tiles.Select(index => item.tiles[index]));
                PracticeText(arranged.Length == 0 ? "Chọn các cụm để ghép câu." : arranged, -33, 40, 19, true);
                Button first = null;
                for (int i = 0; i < item.tiles.Length; i++)
                {
                    int index = i;
                    Button tile = DrillButton(item.tiles[i], (i % 2 == 0 ? -182 : 182), -78 - i / 2 * 46, 349,
                        () => select(index));
                    tile.interactable = !tiles.Contains(index);
                    if (tile.interactable && first == null) first = tile;
                }
                Button check = PracticeButton("Kiểm tra", 261, -192, 166, submit, true);
                check.interactable = tiles.Count == item.tiles.Length;
                PracticeButton("Lùi một cụm", 85, -192, 177, undo).interactable = tiles.Count > 0;
                (first ?? check).Select();
            }
            else
            {
                string placeholder = mode == 3 ? "Nhập bản dịch tiếng Việt" :
                    mode == 4 ? "Nhập một câu tiếng Anh" : "Nhập từ hoặc cụm từ tiếng Anh";
                InputField input = AddWritingInput(draft, -84, 81, placeholder, limit);
                Button check = PracticeButton("Kiểm tra", 257, -192, 198, submit, true);
                check.interactable = !string.IsNullOrWhiteSpace(draft);
                input.onValueChanged.AddListener(value =>
                {
                    change(value);
                    check.interactable = !string.IsNullOrWhiteSpace(value);
                });
                input.Select();
            }
        }

        internal void ShowLibraryDrillResult(DrillItem item, int mode, string response, bool matches, Action retry,
            Action next, Action back)
        {
            string heading = mode switch
            {
                3 => matches ? "Bản dịch khớp mẫu" : "Đối chiếu bản dịch",
                4 => matches ? "Câu viết khớp mẫu" : "Đối chiếu câu viết",
                _ => matches ? "Đúng" : mode == 1 ? "Đối chiếu thứ tự mẫu" : "Sửa câu trả lời",
            };
            string answer = $"Bạn trả lời · {response}\nMẫu · {item.model}\nNghĩa · {item.meaning}";
            if (mode == 0)
                answer += "\n\n" + string.Join("\n", item.choices.Select((choice, i) => $"{choice}\n{item.choiceNotes[i]}"));
            else
                answer += "\n\n" + item.note;
            if (mode == 3 && !matches)
                answer += "\n\nBản dịch khác cách diễn đạt vẫn có thể đủ ý. Hãy đối chiếu các ý trong ghi chú.";
            if (mode == 4 && !matches)
                answer += "\n\nSo sánh nghĩa và cấu trúc với câu mẫu. Bạn có thể diễn đạt đúng bằng câu khác.";
            ShowLibraryExplanation(heading, answer, "Câu tiếp", next, "Làm lại", retry, back);
        }

        internal void ShowLibraryExplanation(string heading, string body, string nextLabel, Action next,
            string retryLabel, Action retry, Action back = null, string backLabel = "Về bài học")
        {
            ShowPlacementPage(heading);
            AddSpokenText(body, -8, 292, 19);
            if (back != null) PracticeButton(backLabel, -259, -192, 192, back);
            if (retry != null) PracticeButton(retryLabel, back == null ? -259 : 0, -192, 175, retry);
            PracticeButton(nextLabel, 240, -192, 224, next, true).Select();
        }

        internal void ShowLibraryDrillSummary(int count, Action review, Action again, Action back)
        {
            ShowPlacementPage("Ôn nhanh");
            PracticeText(count > 0 ? $"Có {count} câu cần đối chiếu hoặc luyện lại." : "Đã hoàn thành các câu trong lượt này.",
                58, 94, 25, true);
            PracticeButton("Về bài học", -260, -192, 192, back);
            PracticeButton("Làm lại cả bài", 0, -192, 210, again);
            if (review != null)
                PracticeButton("Ôn câu cần xem lại", 236, -192, 238, review, true).Select();
        }

        private Button DrillButton(string label, float x, float y, float width, Action action)
        {
            Button button = MakeButton(label, Center, new Vector2(x, y), new Vector2(width, 42), Teal, Paper,
                action, placementPage);
            button.GetComponentInChildren<Text>().fontSize = 18;
            return button;
        }
    }
}
