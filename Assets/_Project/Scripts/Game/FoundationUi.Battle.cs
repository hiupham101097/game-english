using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    public sealed partial class FoundationUi
    {
        private const float BattleColumn = 175;
        private Texture2D duelShadow;

        internal void ShowBattleTurn(string heading, int life, int armor, PracticeQuestion question,
            string passage, Action guard, bool guarding, int heals, Action heal, Action<int> answer, Action retreat)
        {
            ShowPlacementPage(heading);
            BattleScene(life, armor, out _, out _);
            if (heals > 0 && life < 3)
                MakeButton($"Hồi 1 máu · {heals}", Center, new Vector2(-217, -121), new Vector2(248, 43),
                    Amber, Ink, heal, placementPage);
            else Label(placementPage, "Trả lời đúng để phá khiên.", 18, Jade, Center, new Vector2(-217, -122),
                new Vector2(314, 42), TextAnchor.MiddleCenter, true);
            bool listening = passage == null;
            Button[] options = new Button[question.options.Length];
            if (listening)
            {
                var clip = Resources.Load<AudioClip>("LearningAudio/" + question.audio);
                PracticeButton("Nghe đoạn ghi âm", BattleColumn, 102, 268, () =>
                {
                    PlayPracticeAudio(clip);
                    foreach (Button button in options) button.interactable = true;
                }, true).Select();
            }
            else
            {
                BattleText(passage, 104, 109, 19, false);
            }
            BattleText(question.prompt, 16, 62, 20, true);
            for (int i = 0; i < options.Length; i++)
            {
                int index = i;
                var button = MakeButton(question.options[i], Center, new Vector2(BattleColumn, -50 - 55 * i),
                    new Vector2(402, 46), Teal, Paper, () => answer(index), placementPage);
                var text = button.GetComponentInChildren<Text>();
                Place(text.rectTransform, Center, Vector2.zero, new Vector2(378, 44));
                text.fontSize = 18;
                text.resizeTextForBestFit = true;
                text.resizeTextMinSize = 15;
                text.resizeTextMaxSize = 18;
                button.interactable = !listening;
                options[i] = button;
                if (!listening && i == 0) button.Select();
            }
            MakeButton("Rút lui", Center, new Vector2(-308, -183), new Vector2(122, 46),
                Teal, Paper, retreat, placementPage);
            if (guard == null)
            {
                Label(placementPage, guarding ? "Đang đỡ đòn" : "Đã dùng đỡ đòn", 17, Teal, Center,
                    new Vector2(-145, -183), new Vector2(174, 46), TextAnchor.MiddleCenter, true);
                return;
            }
            Button defend = null;
            defend = MakeButton("Đỡ đòn · 1", Center, new Vector2(-145, -183), new Vector2(174, 46),
                Amber, Ink, () =>
                {
                    guard();
                    defend.GetComponentInChildren<Text>().text = "Đang đỡ đòn";
                    defend.interactable = false;
                    if (options[0].interactable) options[0].Select();
                    else placementPage.Find("Nghe đoạn ghi âm").GetComponent<Button>().Select();
                }, placementPage);
        }

        private void BattleText(string body, float y, float height, int size, bool bold)
        {
            var label = Label(placementPage, body, size, Ink, Center, new Vector2(BattleColumn, y),
                new Vector2(400, height), TextAnchor.MiddleLeft, bold).GetComponent<Text>();
            while (label.fontSize > 17 && label.preferredHeight > height) label.fontSize--;
            if (label.preferredHeight <= height) return;
            label.gameObject.SetActive(false);
            Destroy(label.gameObject);
            AddSpokenText(body, y, height, 18, BattleColumn, 404);
        }

        internal void ShowBattleResult(string heading, int life, int armor, bool hit, bool blocked, string body,
            string nextLabel, Action next, Action retreat)
        {
            ShowPlacementPage(heading);
            BattleScene(life, armor, out var hero, out var foe);
            AddSpokenText(body, 10, 286, 18, BattleColumn, 404, feedback: true);
            string impact = hit ? "Phá khiên" : blocked ? "Chặn phản công" : "Mất 1 máu";
            Label(placementPage, impact, 21, Jade, Center, new Vector2(-217, -126),
                new Vector2(306, 46), TextAnchor.MiddleCenter, true);
            if (retreat != null) PracticeButton("Rút lui", -274, -188, 190, retreat);
            PracticeButton(nextLabel, 260, -188, 230, next, true).Select();
            StartCoroutine(Strike(placementPage, hit ? hero : foe, hit ? foe : hero, hit ? 1 : -1,
                blocked, hit ? armor == 0 : life == 0));
        }

        private void BattleScene(int life, int armor, out RawImage hero, out RawImage foe)
        {
            var stage = Rect("Duel stage", placementPage);
            Place(stage, Center, new Vector2(-215, 60), new Vector2(316, 196));
            var ground = AddArtwork(stage, "AdventureBattlefield");
            // The blue banner is on the learner's left, as in the second A1 clue.
            ground.uvRect = new Rect(.872f, .168f, -.744f, .82f);
            Rule(stage, Center, -32, -40, 6, 103, new Color32(151, 93, 38, 195)).localRotation =
                Quaternion.Euler(0, 0, -9);
            Rule(stage, Center, -32, -40, 4, 102, new Color32(255, 237, 63, 255)).localRotation =
                Quaternion.Euler(0, 0, -9);
            if (duelShadow == null) duelShadow = WorldArt.MakeShadowTexture();
            hero = Fighter(stage, "Explorer2D", new Rect(0, 0, .5f, 1), -84, 112);
            foe = Fighter(stage, "AdventureMonsters", new Rect(.666f, .117f, .334f, .77f), 73, 136);
            BattleMeter("Máu", life, 3, -297, Teal);
            BattleMeter("Khiên", armor, 2, -133, new Color32(139, 64, 55, 255));
            Rule(placementPage, Center, -42, 4, 1, 302, new Color32(213, 198, 165, 255));
        }

        private void BattleMeter(string title, int value, int total, float x, Color color)
        {
            Label(placementPage, $"{title} {value}/{total}", 17, Ink, Center, new Vector2(x, -59),
                new Vector2(148, 26), TextAnchor.MiddleCenter, true);
            float width = 146f / total;
            for (int i = 0; i < total; i++)
                Rule(placementPage, Center, x - 73 + width * (i + .5f), -83, width - 4, 9,
                    i < value ? color : new Color32(212, 210, 198, 255));
        }

        private RawImage Fighter(RectTransform stage, string name, Rect crop, float x, float height)
        {
            var shadow = Rect("Footprint", stage);
            Place(shadow, Center, new Vector2(x, -71), new Vector2(height * .64f, 15));
            var shade = shadow.gameObject.AddComponent<RawImage>();
            shade.texture = duelShadow;
            shade.raycastTarget = false;
            var figure = Rect(name, stage);
            RawImage sprite = AddArtwork(figure, name);
            sprite.uvRect = crop;
            float width = height * sprite.texture.width * crop.width / (sprite.texture.height * crop.height);
            Place(figure, Center, new Vector2(x, -74 + height / 2), new Vector2(width, height));
            return sprite;
        }

        private static IEnumerator Strike(RectTransform page, RawImage attacker, RawImage target, int direction,
            bool blocked, bool defeated)
        {
            var a = attacker.rectTransform;
            var b = target.rectTransform;
            var startShadow = (RectTransform)a.parent.GetChild(a.GetSiblingIndex() - 1);
            var endShadow = (RectTransform)b.parent.GetChild(b.GetSiblingIndex() - 1);
            Vector2 start = a.anchoredPosition, end = b.anchoredPosition;
            Color glow = blocked ? new Color32(82, 241, 239, 255) : Amber;
            var sparks = new RectTransform[9];
            for (int i = 0; i < sparks.Length; i++)
                sparks[i] = Rule(a.parent, Center, 0, 0, 0, 0, i % 2 == 0 ? glow : Color.white);
            for (float t = 0; t < .66f; t += Time.unscaledDeltaTime)
            {
                if (page == null || !page.gameObject.activeInHierarchy) yield break;
                float dash = t < .23f ? Mathf.SmoothStep(0, 1, t / .23f) : Mathf.SmoothStep(1, 0, (t - .23f) / .38f);
                a.anchoredPosition = start + new Vector2(direction * 86 * dash, 13 * Mathf.Sin(dash * Mathf.PI));
                float recoil = Mathf.Clamp01((t - .21f) / .4f);
                b.anchoredPosition = end + Vector2.right * (direction * (blocked ? 5 : 16) * Mathf.Sin(recoil * Mathf.PI));
                startShadow.anchoredPosition = new Vector2(a.anchoredPosition.x, -71);
                endShadow.anchoredPosition = new Vector2(b.anchoredPosition.x, -71);
                target.color = Color.Lerp(Color.white, glow, Mathf.Sin(recoil * Mathf.PI));
                if (defeated) target.color = Color.Lerp(target.color, Color.clear, recoil * recoil);
                for (int i = 0; i < sparks.Length; i++)
                {
                    var ray = Quaternion.Euler(0, 0, i * 40);
                    sparks[i].localRotation = ray;
                    sparks[i].anchoredPosition = end - Vector2.right * (direction * 29) +
                        (Vector2)(ray * Vector3.right) * (12 + 48 * recoil);
                    sparks[i].sizeDelta = new Vector2(25, 5) * Mathf.Sin(recoil * Mathf.PI);
                }
                yield return null;
            }
            if (page == null) yield break;
            a.anchoredPosition = start;
            b.anchoredPosition = end;
            startShadow.anchoredPosition = new Vector2(start.x, -71);
            endShadow.anchoredPosition = new Vector2(end.x, -71);
            if (defeated) endShadow.gameObject.SetActive(false);
            target.color = defeated ? Color.clear : Color.white;
            foreach (var spark in sparks) Destroy(spark.gameObject);
        }
    }
}
