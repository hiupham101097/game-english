using System;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed partial class FoundationUi
    {
        internal void ShowMicrophone(string level, string target, bool readAloud, Action back, Action accept = null,
            Action<SpokenResult> assessment = null, Action skipAssessment = null, string[] criteria = null, string heading = null,
            Action<SpokenResult> recorded = null, Action<SpokenResult> reviewed = null, int soundPractice = -1)
        {
            ShowPlacementPage(heading ?? (level + (assessment != null ? " · Nói (2/4)" :
                readAloud ? " · Đọc thành tiếng" : " · Nói qua micro")));
            AddSpokenText(target, 65, 160, 24);
            Text status = Label(placementPage, soundPractice>=0 ? "Thu một lần, nghe lại rồi kiểm tra." : readAloud ? "Đọc đoạn văn thành tiếng." : "Trả lời thành tiếng.",
                20, Teal, Center, new Vector2(0, -57), new Vector2(720, 52), TextAnchor.MiddleLeft, true).GetComponent<Text>();
            Button replay = PracticeButton("Nghe bản ghi", -244, -122, 220, null);
            Button submit = PracticeButton("Kiểm tra", 0, -122, 210, null, true);
            Button start = PracticeButton("Bắt đầu thu", 244, -122, 220, null, true);
            Button stop = PracticeButton("Dừng thu", 244, -122, 220, null, true);
            PracticeButton("Quay lại", -282, -192, 152, back);
            if (soundPractice<0 && assessment==null && recorded==null && skipAssessment==null)
                PracticeButton("Luyện âm", 242, -192, 225, () => SoundDrill(0, () =>
                    ShowMicrophone(level,target,readAloud,back,accept,assessment,skipAssessment,criteria,heading,recorded,reviewed)));
            if (soundPractice>=0)
                PracticeButton("Mẫu tiếp", 242, -192, 225, () => SoundDrill(soundPractice+1,back));
            if (skipAssessment != null)
                PracticeButton("Chưa thu âm", 246, -192, 222, skipAssessment);
            Action retry = () => ShowMicrophone(level, target, readAloud, back, accept, criteria: criteria, heading: heading, reviewed: reviewed);
            placementPage.gameObject.AddComponent<MicrophonePractice>().Setup(this, status, start, stop, replay, submit,
                level, target, readAloud, result =>
                {
                    if (soundPractice>=0)
                    {
                        ShowPlacementPage("Nhận xét luyện âm");
                        AddSpokenText(result.Summary, 20, 246, 22);
                        PracticeButton("Quay lại", -282, -192, 152, back);
                        PracticeButton("Thu lại", 0, -192, 175, () => SoundDrill(soundPractice,back));
                        PracticeButton("Mẫu tiếp", 242, -192, 225, () => SoundDrill(soundPractice+1,back),true).Select();
                    }
                    else if (recorded != null && !string.IsNullOrWhiteSpace(result.Transcript))
                    {
                        recorded(result);
                    }
                    else if (recorded != null)
                    {
                        ShowSpokenResult(result, false, () => ShowMicrophone(level, target, readAloud, back, accept,
                            assessment, skipAssessment, criteria, heading, recorded), back, null, skipAssessment);
                    }
                    else if (assessment != null)
                    {
                        if (result.Assessed)
                            assessment(result);
                        else
                            ShowSpokenResult(result, false,
                                () => ShowMicrophone(level, target, readAloud, back, accept, assessment, skipAssessment, criteria, heading),
                                back, null, criteria == null || string.IsNullOrEmpty(result.Transcript)
                                    ? skipAssessment : () => assessment(result));
                    }
                    else
                    {
                        reviewed?.Invoke(result);
                        ShowSpokenResult(result, false, retry, back, accept);
                    }
                }, criteria, transcriptOnly: recorded != null, soundPractice: soundPractice);
            start.Select();
        }

        private void SoundDrill(int index, Action back)
        {
            var drills=SpeechAcoustics.Exercises;
            index%=drills.Length;
            var drill=drills[index];
            ShowMicrophone("", drill.Model+"\n\n"+drill.Hint,true,back,
                heading:$"Luyện âm · {index+1}/{drills.Length}",soundPractice:index);
        }

        private void ShowSpokenResult(SpokenResult result, bool transcript, Action retry, Action back, Action accept,
            Action skip = null)
        {
            ShowPlacementPage(result.Heading);
            AddSpokenText(transcript ? result.Transcript : result.Summary, 30, 230, 22, feedback: !transcript);
            if (!string.IsNullOrWhiteSpace(result.Transcript))
                PracticeButton(transcript ? "Xem nhận xét" : "Lời nhận dạng", 242, -123, 225,
                    () => ShowSpokenResult(result, !transcript, retry, back, accept, skip));
            PracticeButton("Quay lại", -282, -192, 152, back);
            if (skip != null) PracticeButton("Chưa chấm bài nói", 0, -192, 220, skip);
            if (accept != null && result.Accepted)
            {
                PracticeButton("Thu lại", 0, -192, 175, retry);
                PracticeButton("Tiếp tục", 246, -192, 222, accept, true).Select();
            }
            else
                PracticeButton("Thu lại", 246, -192, 222, retry, true).Select();
        }

        private void AddSpokenText(string words, float y, float height, int size, float x = 0, float width = 720, bool feedback = false)
        {
            RectTransform area = Rect("Speech text", placementPage);
            Place(area, Center, new Vector2(x, y), new Vector2(width, height));
            Panel(area, new Color32(245, 241, 226, 255), false).raycastTarget = true;
            area.gameObject.AddComponent<RectMask2D>();
            RectTransform content = Rect("Speech scroll content", area);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(.5f, 1);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = new Vector2(0, height);

            RectTransform label = Label(content, words, size, Ink, new Vector2(.5f, 1), new Vector2(0, -12),
                new Vector2(width - 40, height - 24), TextAnchor.UpperLeft);
            label.pivot = new Vector2(.5f, 1);
            Text text = label.GetComponent<Text>();
            text.supportRichText = feedback;
            if (feedback) text.text = AnswerFeedback.Format(words);
            text.lineSpacing = 1.10f;
            float textHeight = Mathf.Max(height - 24, text.preferredHeight + 2f);
            label.sizeDelta = new Vector2(width - 40, textHeight);
            content.sizeDelta = new Vector2(0, textHeight + 24);

            var scroll = area.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = area;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = textHeight + 24 > height;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 36f;
            if (!scroll.vertical) return;

            var rail = Rect("Scroll track", area);
            Place(rail, Center, new Vector2(width / 2 - 10, 0), new Vector2(12, height - 20));
            Panel(rail, new Color32(221, 224, 208, 255), true);
            var handle = Rect("Scroll thumb", rail);
            handle.anchorMin = Vector2.zero;
            handle.anchorMax = Vector2.one;
            handle.offsetMin = handle.offsetMax = Vector2.zero;
            var bar = rail.gameObject.AddComponent<Scrollbar>();
            bar.navigation = new Navigation { mode = Navigation.Mode.None };
            bar.targetGraphic = Panel(handle, Teal, true);
            bar.direction = Scrollbar.Direction.BottomToTop;
            bar.handleRect = handle;
            bar.value = 1;
            scroll.verticalScrollbar = bar;
        }
    }
}
