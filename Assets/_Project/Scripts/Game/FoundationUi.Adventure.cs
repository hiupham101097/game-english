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

        internal void ShowAdventureControls(string area, Action retreat, Action quest)
        {
            MakeButton("Về vườn", new Vector2(0, 1), new Vector2(82, -42), new Vector2(132, 54), Ink, Paper, retreat);
            var journal = MakeButton(area + " · Nhiệm vụ", new Vector2(1, 1), new Vector2(-132, -42),
                new Vector2(230, 50), Teal, Paper, quest);
            journal.name = "Nhiệm vụ";
            journal.GetComponentInChildren<Text>().fontSize = 17;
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

        internal void ShowGuardianCollection(string title, EnglishLevel level, Rect[] crops, GuardianQuest quest, Action close)
        {
            ShowPlacementPage(title);
            int total = GuardianQuest.Badges(level);
            for (int i = 0; i < crops.Length; i++)
            {
                bool earned = GuardianQuest.Progress((AdventureRegion)i, level) == 2;
                int x = (i - 1) * 232;
                var rim = Rule(placementPage, Center, x, 100, 75, 75, earned ? Amber : new Color32(193, 199, 188, 255));
                rim.localRotation = Quaternion.Euler(0, 0, 45);
                Rule(rim, Center, 0, 0, 67, 67, earned ? Ink : Mist);
                var icon = Rect("Badge " + i, placementPage);
                var portrait = AddArtwork(icon, "AdventureMonsters");
                portrait.uvRect = crops[i];
                float width = 74 * portrait.texture.width * crops[i].width / (portrait.texture.height * crops[i].height);
                Place(icon, Center, new Vector2(x, 104), new Vector2(width, 74));
                if (!earned) portrait.color = new Color(1, 1, 1, .35f);
                Label(placementPage, GuardianQuest.Badge((AdventureRegion)i, level) + (earned ? "" : " · Chưa có"), 17,
                    earned ? Ink : Teal, Center, new Vector2(x, 26), new Vector2(230, 34), TextAnchor.MiddleCenter, true);
            }
            string bonus = $"Bộ huy hiệu {level} · {total}/3     Hồi 1 máu tối đa {total} lần mỗi trận.";
            Label(placementPage, bonus, 19, Teal, Center, new Vector2(0, -19), new Vector2(720, 40),
                TextAnchor.MiddleCenter, true);
            void Review() => ShowLibraryExplanation("Lời thoại · " + level,
                quest.lines[0] + "\n→ " + quest.answers[0] + "\n" + quest.firstNote + "\n\n" +
                quest.lines[1] + "\n→ " + quest.answers[1] + "\n" + quest.note, "Về bộ huy hiệu",
                () => ShowGuardianCollection(title, level, crops, quest, close), null, null);
            AddSpokenText(quest.note, -94, 97, 18);
            PracticeButton("Xem lời thoại", -244, -192, 234, Review);
            PracticeButton("Luyện nói", 0, -192, 218, () => ShowGuardianSpeaking(quest,
                () => ShowGuardianCollection(title, level, crops, quest, close)));
            PracticeButton("Quay lại", 245, -192, 225, close, true).Select();
        }

        private void ShowGuardianSpeaking(GuardianQuest quest, Action back)
        {
            ShowPlacementPage("Luyện nói · " + quest.level);
            int practice = quest.Practice;
            int priority = -1;
            for (int i = 0; i < 2; i++)
                if ((practice & (1 << i)) != 0 && (practice & (4 << i)) == 0) { priority = i; break; }

            void Return() => ShowGuardianSpeaking(quest, back);
            void Speak(int index)
            {
                bool read = index < 2;
                string target = read ? quest.answers[index] : quest.speaking;
                ShowMicrophone(quest.level, target, read, Return, Return,
                    heading: read ? $"Đọc lời đáp {index + 1} · {quest.level}" : "Tự trả lời · " + quest.level,
                    reviewed: result =>
                    {
                        if (result.Accepted) quest.MarkPractice(4 << index);
                    });
            }

            string hint = priority >= 0 ? $"Bạn từng chọn sai câu {priority + 1}. Hãy đọc lại lời đáp này." :
                (practice & 16) != 0 ? "Bạn đã tự trả lời đạt yêu cầu. Hãy thử một cách diễn đạt khác." :
                "Đọc theo mẫu hoặc tự trả lời để AI nhận xét.";
            Label(placementPage, hint, 20, Ink, Center, new Vector2(0, 132), new Vector2(720, 58),
                TextAnchor.MiddleLeft, true);
            for (int i = 0; i < 3; i++)
            {
                int index = i;
                bool done = (practice & (4 << i)) != 0;
                bool suggested = i == (priority < 0 ? 2 : priority);
                string label = i == 2 ? "Tự trả lời" : $"Đọc câu {i + 1}  ·  {quest.answers[i]}";
                var button = PracticeButton(label + (done ? "  ·  Đã đạt" : ""), 0, 64 - 76 * i, 714,
                    () => Speak(index), suggested);
                button.name = i == 2 ? "Tự trả lời" : $"Đọc câu {i + 1}";
                if (suggested) button.Select();
            }
            PracticeButton("Về bộ huy hiệu", -244, -192, 234, back);
        }

        internal void ShowGuardianReply(string name, Rect crop, string badge, GuardianQuest quest, int step,
            Action<bool> answer, Action close)
        {
            ShowPlacementPage($"{name} · {quest.level} · {step + 1}/2");
            var portrait = Rect("Guardian", placementPage);
            var image = AddArtwork(portrait, "AdventureMonsters");
            image.uvRect = crop;
            float width = 144 * image.texture.width * crop.width / (image.texture.height * crop.height);
            Place(portrait, Center, new Vector2(-262, 65), new Vector2(width, 144));
            AddSpokenText(quest.lines[step], 65, 148, 21, 104, 506);
            bool first = UnityEngine.Random.Range(0, 2) == 0;
            PracticeButton(first ? quest.answers[step] : quest.others[step], 0, -53, 712, () => answer(first)).Select();
            PracticeButton(first ? quest.others[step] : quest.answers[step], 0, -116, 712, () => answer(!first));
            PracticeButton("Để sau", -266, -192, 176, close);
            Label(placementPage, "Huy hiệu · " + badge, 18, Teal, Center, new Vector2(160, -192),
                new Vector2(385, 48), TextAnchor.MiddleRight, true);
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
