using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace EnglishAdventure.Tests
{
    public sealed class FoundationFlowTests
    {
        private const string ProfileKey = "EnglishAdventure.Placement.v1";
        private const string LessonKey = "EnglishAdventure.Mira.Introduction.v2";
        private const string LegacyLessonKey = "EnglishAdventure.Mira.Introduction.v1";
        private const string WordMatchKey = "EnglishAdventure.Mira.WordMatch.v1";
        private bool hadProfile;
        private string previousProfile;
        private bool hadLesson;
        private string previousLesson;
        private bool hadLegacyLesson;
        private int previousLegacyLesson;
        private bool hadWordMatch;
        private string previousWordMatch;
        private bool keepProgress;

        [SetUp]
        public void IsolatePlacement()
        {
            hadProfile = PlayerPrefs.HasKey(ProfileKey);
            previousProfile = PlayerPrefs.GetString(ProfileKey);
            hadLesson = PlayerPrefs.HasKey(LessonKey);
            previousLesson = PlayerPrefs.GetString(LessonKey);
            hadLegacyLesson = PlayerPrefs.HasKey(LegacyLessonKey);
            previousLegacyLesson = PlayerPrefs.GetInt(LegacyLessonKey);
            hadWordMatch = PlayerPrefs.HasKey(WordMatchKey);
            previousWordMatch = PlayerPrefs.GetString(WordMatchKey);
            keepProgress = false;
            if ((WindowsFoundationPlayer.Stage == "resume" || WindowsFoundationPlayer.Stage == "completed") &&
                TestContext.CurrentContext.Test.MethodName == nameof(BootstrapOpensVillageAndOnlyOffersMiraWhenNearby))
                return;

            PlayerPrefs.DeleteKey(ProfileKey);
            PlayerPrefs.DeleteKey(LessonKey);
            PlayerPrefs.DeleteKey(LegacyLessonKey);
            PlayerPrefs.DeleteKey(WordMatchKey);
        }

        [TearDown]
        public void RestorePlacement()
        {
            if (keepProgress) return;
            if (hadProfile) PlayerPrefs.SetString(ProfileKey, previousProfile);
            else PlayerPrefs.DeleteKey(ProfileKey);
            if (hadLesson) PlayerPrefs.SetString(LessonKey, previousLesson);
            else PlayerPrefs.DeleteKey(LessonKey);
            if (hadLegacyLesson) PlayerPrefs.SetInt(LegacyLessonKey, previousLegacyLesson);
            else PlayerPrefs.DeleteKey(LegacyLessonKey);
            if (hadWordMatch) PlayerPrefs.SetString(WordMatchKey, previousWordMatch);
            else PlayerPrefs.DeleteKey(WordMatchKey);
            PlayerPrefs.Save();
        }

        [UnityTest]
        public IEnumerator BootstrapOpensVillageAndOnlyOffersMiraWhenNearby()
        {
            yield return SceneManager.LoadSceneAsync("Bootstrap");
            if (WindowsFoundationPlayer.Stage == "resume")
            {
                yield return WaitForScene("MainMenu");
                Assert.That(previousProfile, Is.EqualTo("2:2:2:2:2"));
                AssertPracticeProgress(previousLesson, 15, "2,0,1,1");
                StringAssert.Contains("\"solved\":1", previousWordMatch);
                yield return Click("Bắt đầu chơi");
                yield return WaitForScene("StarterVillage");
                CheckVillageObjective("Gặp Mira để luyện tiếp");
                yield return ApproachAndTalkUsingKeyboard();
                yield return WaitForScene("Learning");
                yield return FinishWordMatch();
                yield return CaptureScreen("mira-completion-reward");
                yield return Click("Về làng", placement: true);
                yield return WaitForScene("StarterVillage");
                CheckVillageObjective("Đã hoàn thành bài với Mira");
                yield return CaptureScreen("village-completed", "Village Camera");
                keepProgress = true;
                yield break;
            }

            if (WindowsFoundationPlayer.Stage == "completed")
            {
                yield return WaitForScene("MainMenu");
                AssertPracticeProgress(previousLesson, 15, "2,0,1,1");
                StringAssert.Contains("\"solved\":3", previousWordMatch);
                StringAssert.Contains("\"attempts\":[2,1,1]", previousWordMatch);
                yield return Click("Bắt đầu chơi");
                yield return WaitForScene("StarterVillage");
                CheckVillageObjective("Đã hoàn thành bài với Mira");
                yield return WalkToMira();
                yield return Click("Gặp Mira");
                yield return WaitForScene("Learning");
                CheckSavedWordMatchResult();
                yield return CaptureScreen("mira-saved-result");
                yield return ResizeToCompactWindow();
                CheckSavedWordMatchResult();
                yield return CaptureScreen("mira-saved-result-compact");
                yield return Click("Từ vựng");
                Assert.That(PlacementPage().Find("library  ·  Thư viện"), Is.Not.Null);
                yield return CaptureScreen("mira-vocabulary-compact");
                yield return Click("Về chỗ Mira", placement: true);
                CheckSavedWordMatchResult();
                yield return Click("Luyện lại");
                Assert.That(PlacementPage().Find("Thư viện mở cửa lúc mấy giờ?"), Is.Not.Null);
                Assert.That(PlayerPrefs.GetString(WordMatchKey), Is.EqualTo(previousWordMatch));
                yield break;
            }

            yield return WaitForScene("Bootstrap");
            Assert.That(GameObject.Find("Interface/Safe Area/Bắt đầu chơi"), Is.Null);
            if (WindowsFoundationPlayer.Stage == "save")
                yield return CaptureScreen("assessment-age");
            yield return Click("Từ 18 tuổi", placement: true);
            yield return Click("Du lịch", placement: true);
            yield return Click("Quả táo", placement: true);
            yield return Click("am", placement: true);
            yield return Click("Xanh dương", placement: true);
            yield return Click("Bữa sáng", placement: true);
            yield return Click("goes", placement: true);
            yield return Click("8 giờ", placement: true);
            Assert.That(PlacementPage().Find("Luyện vận dụng A1"), Is.Not.Null);
            Assert.That(PlayerPrefs.HasKey(ProfileKey), Is.False);
            yield return Click("Tới menu chính", placement: true);
            yield return WaitForScene("MainMenu");
            if (WindowsFoundationPlayer.Stage == "save")
                yield return CaptureScreen("main-menu");
            Assert.That(GameObject.Find("Explorer"), Is.Null);
            yield return Click("Bắt đầu chơi");
            yield return WaitForScene("StarterVillage");
            Assert.That(PlayerPrefs.HasKey(ProfileKey), Is.True);
            CheckVillageObjective("Đi tới chỗ Mira");

            Assert.That(GameObject.Find("Village Camera"), Is.Not.Null);
            CheckCrystal();
            yield return WalkToMira();

            yield return Click("Gặp Mira");
            yield return WaitForScene("Learning");
            Assert.That(GameObject.Find("Interface/Safe Area/Mira dialogue").GetComponentsInChildren<Text>()
                .Any(label => label.text.Contains("XP")), Is.False);
            yield return CheckVocabularyPages();
            Assert.That(PlayerPrefs.HasKey(LessonKey), Is.False);
            Assert.That(PlayerPrefs.HasKey(WordMatchKey), Is.False);
            yield return Click("Bắt đầu bài học");
            Assert.That(EventSystem.current.currentSelectedGameObject.name, Is.EqualTo("Nghe câu mẫu"));
            if (WindowsFoundationPlayer.Stage == "save")
            {
                yield return CaptureScreen("lesson-default");
                yield return ResizeToCompactWindow();
                yield return CaptureScreen("lesson-compact");
            }
            yield return CheckAudio("Nghe câu mẫu", "LibraryAtNine");
            yield return Click("8 giờ", placement: true);
            Assert.That(PlacementPage().Find("Nghe lại và chú ý số đứng sau từ “at”."), Is.Not.Null);
            if (WindowsFoundationPlayer.Stage == "save")
                yield return CaptureScreen("listening-hint");
            AssertPracticeProgress(PlayerPrefs.GetString(LessonKey), 0, "1,0,0,0");
            yield return Click("Về làng", placement: true);
            yield return WaitForScene("StarterVillage");
            CheckVillageObjective("Gặp Mira để luyện tiếp");
            if (WindowsFoundationPlayer.Stage == "save")
                yield return CaptureScreen("village-in-progress", "Village Camera");
            yield return WalkToMira();
            yield return Click("Gặp Mira");
            yield return WaitForScene("Learning");
            yield return Click("Luyện tiếp");
            yield return Click("9 giờ", placement: true);
            yield return Click("Tiếp tục", placement: true);
            yield return CompleteSpeakingReadingWriting();
            AssertPracticeProgress(PlayerPrefs.GetString(LessonKey), 15, "2,0,1,1");
            yield return Click("Hiệu sách", placement: true);
            Assert.That(PlacementPage().Find("Ở đây, bạn có thể mượn sách về đọc."), Is.Not.Null);
            foreach (Text label in PlacementPage().GetComponentsInChildren<Text>())
                StringAssert.DoesNotContain("Thư viện", label.text);
            yield return Click("Thử lại", placement: true);
            yield return Click("Thư viện", placement: true);
            if (WindowsFoundationPlayer.Stage == "save")
            {
                Assert.That(PlayerPrefs.GetString(ProfileKey), Is.EqualTo("2:2:2:2:2"));
                StringAssert.Contains("\"solved\":1", PlayerPrefs.GetString(WordMatchKey));
                keepProgress = true;
                yield break;
            }

            yield return Click("Về làng", placement: true);
            yield return WaitForScene("StarterVillage");
            // The saved round must resume at the next word after leaving Learning.
            yield return SceneManager.LoadSceneAsync("Learning");
            yield return WaitForScene("Learning");
            yield return FinishWordMatch();
            yield return Click("Về làng", placement: true);
            yield return WaitForScene("StarterVillage");
            CheckVillageObjective("Đã hoàn thành bài với Mira");
            Assert.That(FindTalkButton().isActiveAndEnabled, Is.False);
            yield return Click("Về menu");
            yield return WaitForScene("MainMenu");
            Assert.That(GameObject.Find("Interface/Safe Area/Đánh giá lại"), Is.Not.Null);
            yield return Click("Bắt đầu chơi");
            yield return WaitForScene("StarterVillage");
            CheckVillageObjective("Đã hoàn thành bài với Mira");
        }

        [UnityTest]
        public IEnumerator ResumesLegacyProgressAndPreservesFirstResultAfterReplay()
        {
            PlayerPrefs.SetString(ProfileKey, "2:2:2:2:2");
            PlayerPrefs.SetInt(LegacyLessonKey, 7);
            PlayerPrefs.SetString(WordMatchKey, "{\"solved\":0,\"attempts\":[1,0,0]}");
            yield return SceneManager.LoadSceneAsync("Learning");
            yield return WaitForScene("Learning");
            yield return Click("Luyện tiếp");
            yield return CompleteWriting();
            string firstLesson = PlayerPrefs.GetString(LessonKey);
            AssertPracticeProgress(firstLesson, 15, "0,0,0,1");

            yield return CompleteWordMatch();
            CheckCompletionReward();
            string firstWordMatch = PlayerPrefs.GetString(WordMatchKey);
            StringAssert.Contains("\"attempts\":[2,1,1]", firstWordMatch);
            yield return Click("Về làng", placement: true);
            yield return WaitForScene("StarterVillage");
            yield return WalkToMira();
            yield return Click("Gặp Mira");
            yield return WaitForScene("Learning");

            CheckSavedWordMatchResult();
            yield return Click("Luyện lại");
            yield return Click("9 giờ", placement: true);
            yield return Click("Tiếp tục", placement: true);
            yield return CompleteSpeakingReadingWriting();
            yield return CompleteWordMatch();
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Select(label => label.text),
                Does.Contain("Word Match: 3/3 từ đúng ngay."));
            Assert.That(PlayerPrefs.GetString(LessonKey), Is.EqualTo(firstLesson));
            Assert.That(PlayerPrefs.GetString(WordMatchKey), Is.EqualTo(firstWordMatch));
            yield return Click("Về làng", placement: true);
            yield return WaitForScene("StarterVillage");
            yield return WalkToMira();
            yield return Click("Gặp Mira");
            yield return WaitForScene("Learning");
            CheckSavedWordMatchResult();
        }

        private static void AssertPracticeProgress(string json, int completed, string attempts)
        {
            StringAssert.Contains($"\"completed\":{completed}", json);
            StringAssert.Contains($"\"attempts\":[{attempts}]", json);
        }

        private static void CheckSavedWordMatchResult()
        {
            GameObject dialogue = GameObject.Find("Interface/Safe Area/Mira dialogue");
            Assert.That(dialogue, Is.Not.Null);
            const string expected = "Word Match lượt đầu\nĐúng ngay: 2/3 từ\nĐã nhận 20 XP";
            Text overview = dialogue.GetComponentsInChildren<Text>().SingleOrDefault(label => label.text == expected);
            Assert.That(overview, Is.Not.Null);
            Canvas.ForceUpdateCanvases();
            Assert.That(overview.preferredHeight, Is.LessThanOrEqualTo(overview.rectTransform.rect.height));
        }

        private static IEnumerator CheckVocabularyPages()
        {
            yield return Click("Từ vựng");
            Assert.That(PlacementPage().Find("Trang trước"), Is.Null);
            Assert.That(EventSystem.current.currentSelectedGameObject.name, Is.EqualTo("Trang sau"));
            var expected = new[]
            {
                "library  ·  Thư viện", "book  ·  Quyển sách", "school  ·  Trường học", "wake up  ·  Thức dậy",
                "get dressed  ·  Mặc quần áo", "have breakfast  ·  Ăn sáng", "go to school  ·  Đi học",
                "go home  ·  Về nhà", "do homework  ·  Làm bài tập về nhà", "go to bed  ·  Đi ngủ",
            };
            for (int i = 0; i < expected.Length; i += 2)
            {
                Transform page = PlacementPage();
                Assert.That(page.Find(expected[i]), Is.Not.Null);
                Assert.That(page.Find(expected[i + 1]), Is.Not.Null);
                Canvas.ForceUpdateCanvases();
                foreach (Text label in page.GetComponentsInChildren<Text>())
                {
                    Assert.That(label.preferredHeight, Is.LessThanOrEqualTo(label.rectTransform.rect.height), label.text);
                    Assert.That(label.preferredWidth, Is.LessThanOrEqualTo(label.rectTransform.rect.width), label.text);
                }
                if (i + 2 < expected.Length)
                    yield return Click("Trang sau", placement: true);
            }

            Assert.That(PlacementPage().Find("Trang sau"), Is.Null);
            Assert.That(EventSystem.current.currentSelectedGameObject.name, Is.EqualTo("Về chỗ Mira"));
            if (WindowsFoundationPlayer.Stage == "save")
                yield return CaptureScreen("mira-vocabulary-default");
            yield return Click("Trang trước", placement: true);
            Assert.That(PlacementPage().Find("go home  ·  Về nhà"), Is.Not.Null);
            yield return Click("Về chỗ Mira", placement: true);
        }

        private static IEnumerator CompleteSpeakingReadingWriting()
        {
            yield return CheckAudio("Nghe Mira hỏi", "IntroduceYourself");
            yield return Click("Đã luyện nói", placement: true);
            yield return Click("Tiếp tục", placement: true);
            yield return Click("Thứ Sáu", placement: true);
            yield return Click("Tiếp tục", placement: true);
            yield return CompleteWriting();
        }

        private static IEnumerator CompleteWriting()
        {
            foreach (string word in new[] { "I", "am", "here", "to", "learn" })
                yield return Click(word, placement: true);
            yield return Click("Tiếp tục", placement: true);
        }

        private static IEnumerator CompleteWordMatch()
        {
            yield return Click("Thư viện", placement: true);
            yield return Click("Tiếp tục", placement: true);
            yield return CompleteRemainingWords();
        }

        private static IEnumerator FinishWordMatch()
        {
            yield return Click("Luyện tiếp");
            Assert.That(PlacementPage().Find("book"), Is.Not.Null);
            yield return CompleteRemainingWords();
            CheckCompletionReward();
            StringAssert.Contains("\"attempts\":[2,1,1]", PlayerPrefs.GetString(WordMatchKey));
        }

        private static void CheckCompletionReward()
        {
            const string expected = "Word Match: 2/3 từ đúng ngay.\n+20 XP";
            Text result = PlacementPage().GetComponentsInChildren<Text>().SingleOrDefault(label => label.text == expected);
            Assert.That(result, Is.Not.Null);
            Canvas.ForceUpdateCanvases();
            Assert.That(result.preferredHeight, Is.LessThanOrEqualTo(result.rectTransform.rect.height));
        }

        private static IEnumerator CompleteRemainingWords()
        {
            yield return Click("Quyển sách", placement: true);
            yield return Click("Tiếp tục", placement: true);
            yield return Click("Trường học", placement: true);
            yield return Click("Tiếp tục", placement: true);
            Assert.That(PlacementPage().Find("Hoàn thành bài với Mira"), Is.Not.Null);
        }

        private static IEnumerator ResizeToCompactWindow()
        {
            Screen.SetResolution(960, 540, FullScreenMode.Windowed);
            float deadline = Time.realtimeSinceStartup + 5f;
            while ((Screen.width != 960 || Screen.height != 540) && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(Screen.width, Is.EqualTo(960));
            Assert.That(Screen.height, Is.EqualTo(540));
        }

        private static IEnumerator CaptureScreen(string fileName, string cameraName = "Screen Camera")
        {
            yield return new WaitForEndOfFrame();
            var canvas = GameObject.Find("Interface").GetComponent<Canvas>();
            var camera = GameObject.Find(cameraName).GetComponent<Camera>();
            var screenshot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            var target = RenderTexture.GetTemporary(screenshot.width, screenshot.height, 24);
            RenderTexture active = RenderTexture.active;
            int cullingMask = camera.cullingMask;
            float planeDistance = canvas.planeDistance;
            try
            {
                camera.targetTexture = target;
                camera.cullingMask |= 1 << canvas.gameObject.layer;
                canvas.worldCamera = camera;
                canvas.planeDistance = camera.nearClipPlane + .1f;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = target;
                screenshot.ReadPixels(new Rect(0, 0, screenshot.width, screenshot.height), 0, 0);
                string report = System.Environment.GetEnvironmentVariable("ENGLISH_FOUNDATION_RESULTS");
                File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(report), fileName + ".png"), screenshot.EncodeToPNG());
                Debug.Log($"Captured {fileName} at {screenshot.width} × {screenshot.height}.");
            }
            finally
            {
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.worldCamera = null;
                canvas.planeDistance = planeDistance;
                camera.targetTexture = null;
                camera.cullingMask = cullingMask;
                RenderTexture.active = active;
                RenderTexture.ReleaseTemporary(target);
                Object.Destroy(screenshot);
            }
        }

        private static IEnumerator CheckAudio(string label, string clipName)
        {
            yield return Click(label, placement: true);
            AudioSource source = GameObject.Find("Interface").GetComponent<AudioSource>();
            Assert.That(source, Is.Not.Null);
            AudioClip clip = Resources.Load<AudioClip>("LearningAudio/" + clipName);
            Assert.That(clip, Is.Not.Null);
            Assert.That(source.clip, Is.SameAs(clip));
            Assert.That(clip.samples, Is.GreaterThan(0));
            if (WindowsFoundationPlayer.Stage == null) yield break;

            Assert.That(source.isPlaying, Is.True);
            var samples = new float[1024];
            float deadline = Time.realtimeSinceStartup + 2f;
            while (source.isPlaying && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
                if (source.timeSamples < samples.Length) continue;
                AudioListener.GetOutputData(samples, 0);
                foreach (float sample in samples)
                {
                    if (Mathf.Abs(sample) < .001f) continue;
                    Debug.Log($"Detected audio in the listener output for {clipName}.");
                    yield break;
                }
            }
            Assert.Fail($"The Unity audio listener reported no signal while {clipName} was playing.");
        }

        private static IEnumerator WalkToMira()
        {
            GameObject explorer = GameObject.Find("Explorer");
            Assert.That(explorer, Is.Not.Null);
            Assert.That(GameObject.Find("Mira"), Is.Not.Null);
            Button talkButton = FindTalkButton();
            Assert.That(talkButton.isActiveAndEnabled, Is.False);
            Transform forward = GameObject.Find("Interface/Safe Area").transform.Find("▲");
            Assert.That(forward, Is.Not.Null);
            var touch = new PointerEventData(EventSystem.current)
            {
                button = PointerEventData.InputButton.Left,
                pointerId = 0,
            };
            Assert.That(ExecuteEvents.Execute(forward.gameObject, touch, ExecuteEvents.pointerDownHandler), Is.True);
            float deadline = Time.realtimeSinceStartup + 10f;
            while (!talkButton.isActiveAndEnabled && Time.realtimeSinceStartup < deadline)
                yield return null;

            Assert.That(ExecuteEvents.Execute(forward.gameObject, touch, ExecuteEvents.pointerUpHandler), Is.True);
            Assert.That(talkButton.isActiveAndEnabled, Is.True);
            float stoppedAt = explorer.transform.position.z;
            yield return null;
            yield return null;
            Assert.That(explorer.transform.position.z, Is.EqualTo(stoppedAt).Within(.001f));
        }

        private static IEnumerator ApproachAndTalkUsingKeyboard()
        {
            FoundationInput input = InstallTestInput(out _);
            Button talk = FindTalkButton();
            Transform explorer = GameObject.Find("Explorer").transform;

            Assert.That(talk.isActiveAndEnabled, Is.False);
            input.TalkPressed = true;
            yield return null;
            input.TalkPressed = false;
            yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("StarterVillage"));
            Assert.That(talk.isActiveAndEnabled, Is.False);

            float startX = explorer.position.x;
            input.Movement = Vector2.right;
            float strafeDeadline = Time.realtimeSinceStartup + 2f;
            while (explorer.position.x <= startX && Time.realtimeSinceStartup < strafeDeadline)
                yield return null;
            Assert.That(explorer.position.x, Is.GreaterThan(startX));

            input.Movement = Vector2.up;
            float deadline = Time.realtimeSinceStartup + 10f;
            while (!talk.isActiveAndEnabled && Time.realtimeSinceStartup < deadline)
                yield return null;

            input.Movement = Vector2.zero;
            Assert.That(talk.isActiveAndEnabled, Is.True);
            float stoppedAt = explorer.position.z;
            yield return null;
            Assert.That(explorer.position.z, Is.EqualTo(stoppedAt).Within(.001f));
            input.TalkPressed = true;
            yield return null;
            if (input != null) input.TalkPressed = false;
        }

        [UnityTest]
        public IEnumerator OpeningVillageDirectlyRedirectsWhenProfileIsInvalid()
        {
            PlayerPrefs.SetString(ProfileKey, "broken");
            yield return SceneManager.LoadSceneAsync("StarterVillage");
            yield return WaitForScene("Bootstrap");
            Assert.That(GameObject.Find("Interface/Safe Area/Bắt đầu chơi"), Is.Null);
        }

        private static void CheckCrystal()
        {
            GameObject crystal = GameObject.Find("Knowledge Crystal");
            Assert.That(crystal, Is.Not.Null);
            Mesh mesh = crystal.GetComponent<MeshFilter>().sharedMesh;
            Assert.That(mesh.triangles.Length / 3, Is.EqualTo(24));
            Assert.That(mesh.bounds.min.y, Is.EqualTo(0f).Within(.001f));
            Assert.That(mesh.bounds.size.y, Is.EqualTo(1.24f).Within(.001f));
            Assert.That(crystal.GetComponent<Collider>(), Is.Null);
        }

        private static Button FindTalkButton()
        {
            GameObject ui = GameObject.Find("Interface");
            Assert.That(ui, Is.Not.Null);
            Transform button = ui.transform.Find("Safe Area/Gặp Mira");
            Assert.That(button, Is.Not.Null);
            return button.GetComponent<Button>();
        }

        private static void CheckVillageObjective(string expected)
        {
            GameObject objective = GameObject.Find("Interface/Safe Area/Village objective");
            Assert.That(objective, Is.Not.Null);
            Text label = objective.GetComponentInChildren<Text>();
            Assert.That(label.text, Is.EqualTo(expected));
            Canvas.ForceUpdateCanvases();
            Assert.That(label.preferredWidth, Is.LessThanOrEqualTo(label.rectTransform.rect.width));
            Assert.That(label.preferredHeight, Is.LessThanOrEqualTo(label.rectTransform.rect.height));
        }

        private static IEnumerator Click(string label, bool placement = false)
        {
            if (WindowsFoundationPlayer.Stage != null) yield return new WaitForEndOfFrame();

            Transform parent = placement ? PlacementPage() : GameObject.Find("Interface/Safe Area").transform;
            Transform target = parent.Find(label);
            Assert.That(target, Is.Not.Null, label);
            Button button = target.GetComponent<Button>();
            Assert.That(button, Is.Not.Null, label);
            Assert.That(button.isActiveAndEnabled && button.IsInteractable(), Is.True, label);
            var click = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
            if (WindowsFoundationPlayer.Stage != null)
            {
                Canvas.ForceUpdateCanvases();
                var rect = (RectTransform)target;
                click.position = RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center));
                var hits = new List<RaycastResult>();
                EventSystem.current.RaycastAll(click, hits);
                Assert.That(hits, Is.Not.Empty, $"{label} is outside the clickable view at {Screen.width} × {Screen.height}.");
                Assert.That(ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject), Is.SameAs(button.gameObject), label);
                yield return ClickThroughInputModule(click.position, button);
                yield break;
            }
            Assert.That(ExecuteEvents.Execute(target.gameObject, click, ExecuteEvents.pointerClickHandler), Is.True, label);
        }

        private static IEnumerator ClickThroughInputModule(Vector2 position, Button button)
        {
            string label = button.name;
            FoundationInput mouse = InstallTestInput(out StandaloneInputModule module);
            module.forceModuleActive = true;
            mouse.Position = position;
            yield return new WaitForEndOfFrame();
            Assert.That(EventSystem.current.currentInputModule, Is.SameAs(module));

            bool clicked = false;
            UnityEngine.Events.UnityAction markClick = () => clicked = true;
            button.onClick.AddListener(markClick);
            try
            {
                mouse.Held = mouse.Pressed = true;
                yield return new WaitForEndOfFrame();
                mouse.Held = mouse.Pressed = false;
                mouse.Released = true;
                yield return new WaitForEndOfFrame();
                Assert.That(clicked, Is.True, $"uGUI did not handle the mouse release on {label}.");
            }
            finally
            {
                if (button != null) button.onClick.RemoveListener(markClick);
                if (mouse != null) mouse.Held = mouse.Pressed = mouse.Released = false;
            }
        }

        private static FoundationInput InstallTestInput(out StandaloneInputModule module)
        {
            module = EventSystem.current.GetComponent<StandaloneInputModule>();
            Assert.That(module, Is.Not.Null);
            var input = module.GetComponent<FoundationInput>();
            if (input == null) input = module.gameObject.AddComponent<FoundationInput>();
            module.inputOverride = input;
            return input;
        }

        private static Transform PlacementPage()
        {
            Transform safeArea = GameObject.Find("Interface/Safe Area").transform;
            // Replaced pages are disabled immediately and destroyed at the end of the frame.
            foreach (Transform page in safeArea)
                if (page.name == "Placement" && page.gameObject.activeInHierarchy)
                    return page;
            Assert.Fail("No active placement page found.");
            return null;
        }

        private static IEnumerator WaitForScene(string name)
        {
            float deadline = Time.realtimeSinceStartup + 10f;
            while (SceneManager.GetActiveScene().name != name && Time.realtimeSinceStartup < deadline)
                yield return null;

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(name));
            yield return null;
        }
    }
}
