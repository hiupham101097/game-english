using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed partial class FoundationUi
    {
        private readonly List<GameObject> hiddenWorldControls = new List<GameObject>();
        private GameObject encounterShade;

        internal void ShowAdventureControls(string area, Action retreat)
        {
            MakeButton("Về vườn", new Vector2(0, 1), new Vector2(82, -42), new Vector2(132, 54), Ink, Paper, retreat);
            RectTransform title = Rect("Adventure region", safeArea);
            Place(title, new Vector2(1, 1), new Vector2(-132, -42), new Vector2(224, 50));
            Panel(title, Teal, false);
            Label(title, area, 23, Paper, Center, Vector2.zero, new Vector2(210, 48));
            AddWorldPad();
        }

        internal Button CreateForestReviewButton(Action open) => MakeButton("Chỉ dẫn của Mira", new Vector2(0, 1),
            new Vector2(135, -105), new Vector2(236, 49), Teal, Paper, open);

        internal void BeginEncounter()
        {
            foreach (Transform item in safeArea)
            {
                if (!item.gameObject.activeSelf)
                    continue;
                hiddenWorldControls.Add(item.gameObject);
                item.gameObject.SetActive(false);
            }
            Backplate(transform, "Encounter shade", new Color32(10, 28, 34, 170));
            encounterShade = transform.Find("Encounter shade").gameObject;
            encounterShade.transform.SetAsFirstSibling();
        }

        internal void CloseEncounter()
        {
            StopPracticeAudio();
            if (placementPage != null)
            {
                placementPage.gameObject.SetActive(false);
                Destroy(placementPage.gameObject);
                placementPage = null;
            }
            if (encounterShade != null)
            {
                encounterShade.SetActive(false);
                Destroy(encounterShade);
                encounterShade = null;
            }
            foreach (GameObject item in hiddenWorldControls)
                item.SetActive(true);
            hiddenWorldControls.Clear();
        }

        internal RectTransform CreateDungeonDirections(string level, string transcript, Action replay, out Text message,
            out Text caption)
        {
            RectTransform panel = Rect("Dungeon directions", safeArea);
            Place(panel, new Vector2(.5f, 1), new Vector2(0, -88), new Vector2(466, 160));
            Panel(panel, Paper, false).raycastTarget = false;
            Label(panel, "Đá vọng âm · " + level, 19, Teal, Center, new Vector2(0, 57), new Vector2(438, 26),
                TextAnchor.MiddleLeft, true);
            message = Label(panel, "Nghe rồi đi tới cửa được chỉ dẫn.", 17, Ink, Center, new Vector2(0, 22),
                new Vector2(438, 38), TextAnchor.MiddleLeft).GetComponent<Text>();
            caption = Label(panel, transcript, 16, Ink, Center, new Vector2(0, 8), new Vector2(438, 79),
                TextAnchor.MiddleLeft).GetComponent<Text>();
            Text feedback = message;
            Text words = caption;
            caption.gameObject.SetActive(false);
            MakeButton("Nghe lại", Center, new Vector2(-120, -55), new Vector2(161, 36), Teal, Paper, replay, panel);
            MakeButton("Lời thoại", Center, new Vector2(70, -55), new Vector2(171, 36), Teal, Paper, () =>
            {
                bool show = !words.gameObject.activeSelf;
                words.gameObject.SetActive(show);
                feedback.gameObject.SetActive(!show);
            }, panel);
            return panel;
        }

        internal Text ShowDungeonSeal(DungeonListeningLesson lesson, Action play, Action<DungeonRune> select, Action retreat)
        {
            ShowPlacementPage("Cổng đá · " + lesson.level);
            PracticeText("Nghe và chạm hai biểu tượng theo thứ tự.", 135, 43, 25, true);
            RectTransform caption = Label(placementPage, lesson.seal, 19, Ink, Center, new Vector2(0, 24), new Vector2(720, 82),
                TextAnchor.MiddleLeft);
            caption.gameObject.SetActive(false);
            PracticeButton("Nghe mật lệnh", -231, 82, 245, play, true).Select();
            PracticeButton("Lời thoại", 231, 82, 200, () => caption.gameObject.SetActive(!caption.gameObject.activeSelf));
            string[] icons = { "☾", "☀", "★" };
            for (int i = 0; i < icons.Length; i++)
            {
                var rune = (DungeonRune)i;
                int x = (i - 1) * 230;
                Label(placementPage, icons[i], 32, Teal, Center, new Vector2(x, -40), new Vector2(192, 41));
                PracticeButton(rune.ToString(), x, -85, 190, () => select(rune));
            }
            PracticeButton("Quay lại", -260, -192, 192, retreat);
            return Label(placementPage, "", 20, Teal, Center, new Vector2(0, -139), new Vector2(720, 43),
                TextAnchor.MiddleLeft, true).GetComponent<Text>();
        }

        internal RectTransform CreateForestClue(ForestTrailClue lesson, out Text feedback)
        {
            RectTransform panel = Rect("Forest directions", safeArea);
            Place(panel, new Vector2(.5f, 1), new Vector2(0, -104), new Vector2(470, 187));
            Panel(panel, Paper, false).raycastTarget = false;
            Label(panel, "Biển chỉ đường", 18, Teal, Center, new Vector2(-56, 70), new Vector2(332, 25),
                TextAnchor.MiddleLeft, true);
            Text clue = Label(panel, lesson.Directions, 18, Ink, Center, new Vector2(0, 12), new Vector2(444, 83),
                TextAnchor.MiddleLeft).GetComponent<Text>();
            bool translated = false;
            Button translation = MakeButton("Bản dịch", Center, new Vector2(161, 69), new Vector2(123, 33), Teal, Paper, null, panel);
            Text buttonLabel = translation.GetComponentInChildren<Text>();
            buttonLabel.fontSize = 16;
            translation.onClick.AddListener(() =>
            {
                translated = !translated;
                clue.text = translated ? lesson.Translation : lesson.Directions;
                buttonLabel.text = translated ? "Tiếng Anh" : "Bản dịch";
            });
            feedback = Label(panel, "", 16, Teal, Center, new Vector2(0, -59), new Vector2(444, 51),
                TextAnchor.MiddleLeft, true).GetComponent<Text>();
            return panel;
        }

        internal Text CreateForestObjective()
        {
            RectTransform status = Rect("Forest trail found", safeArea);
            Place(status, new Vector2(.5f, 1), new Vector2(0, -42), new Vector2(458, 53));
            Panel(status, Teal, false).raycastTarget = false;
            return Label(status, "", 18, Paper, Center, Vector2.zero, new Vector2(440, 46),
                TextAnchor.MiddleCenter, true).GetComponent<Text>();
        }

        internal RectTransform ForestLandmark(string title, float width, Action click)
        {
            Button button = MakeButton(title, Center, Vector2.zero, new Vector2(width, 37), Teal, Paper, click);
            button.GetComponentInChildren<Text>().fontSize = 18;
            return (RectTransform)button.transform;
        }

        internal void ShowWardQuestion(string heading, PracticeQuestion question, Action<int> answer, Action retreat,
            string translation = null)
        {
            ShowPlacementPage(heading);
            Text passage = Label(placementPage, question.transcript, 23, Ink, Center, new Vector2(0, 102), new Vector2(720, 100),
                TextAnchor.MiddleLeft).GetComponent<Text>();
            if (translation != null)
            {
                bool translated = false;
                PracticeButton("Bản dịch", 268, -192, 175, () =>
                {
                    translated = !translated;
                    passage.text = translated ? translation : question.transcript;
                });
            }
            PracticeText(question.prompt, 24, 50, 23, true);
            for (int i = 0; i < question.options.Length; i++)
            {
                int option = i;
                Button button = MakeButton(question.options[i], Center, new Vector2(0, -53 - 43 * i),
                    new Vector2(720, 38), Teal, Paper, () => answer(option), placementPage);
                if (i == 0) button.Select();
            }
            PracticeButton("Rút lui", -260, -192, 192, retreat);
        }
    }
}
