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
        private const string ActiveLearnerKey = "EnglishAdventure.ActiveLearner.v1";
        private int originalLearner;
        private const string ProfileKey = "EnglishAdventure.Placement.v1";
        private const string AssessedTravelProfile = "2:2:2:2:2:0:1:0:3333";
        private const string PlacementFormKey = "EnglishAdventure.Placement.Form";
        private readonly Dictionary<string, int> formCursors = new Dictionary<string, int>();
        private int previousForm = -1;
        private int previousChildForm = -1;
        private int previousTeenForm = -1;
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
            originalLearner = PlayerPrefs.GetInt(ActiveLearnerKey, -1);
            PlayerPrefs.DeleteKey(ActiveLearnerKey);
            formCursors.Clear();
            foreach (string suffix in new[] { "", ".Teen", ".Child", ".PreferNotToSay" })
            foreach (string band in new[] { "A1", "A2", "B1", "B2", "C1", "C2" })
            {
                string key = PlacementFormKey + suffix + "." + band;
                formCursors[key] = PlayerPrefs.GetInt(key, -1);
                PlayerPrefs.DeleteKey(key);
            }
            previousForm = PlayerPrefs.GetInt(PlacementFormKey, -1);
            PlayerPrefs.DeleteKey(PlacementFormKey);
            previousChildForm = PlayerPrefs.GetInt(PlacementFormKey + ".Child", -1);
            previousTeenForm = PlayerPrefs.GetInt(PlacementFormKey + ".Teen", -1);
            PlayerPrefs.DeleteKey(PlacementFormKey + ".Child");
            PlayerPrefs.DeleteKey(PlacementFormKey + ".Teen");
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
            if (originalLearner < 0) PlayerPrefs.DeleteKey(ActiveLearnerKey);
            else PlayerPrefs.SetInt(ActiveLearnerKey, originalLearner);
            foreach (var cursor in formCursors)
                if (cursor.Value < 0) PlayerPrefs.DeleteKey(cursor.Key);
                else PlayerPrefs.SetInt(cursor.Key, cursor.Value);
            if (previousForm < 0) PlayerPrefs.DeleteKey(PlacementFormKey);
            else PlayerPrefs.SetInt(PlacementFormKey, previousForm);
            if (previousChildForm < 0) PlayerPrefs.DeleteKey(PlacementFormKey + ".Child");
            else PlayerPrefs.SetInt(PlacementFormKey + ".Child", previousChildForm);
            if (previousTeenForm < 0) PlayerPrefs.DeleteKey(PlacementFormKey + ".Teen");
            else PlayerPrefs.SetInt(PlacementFormKey + ".Teen", previousTeenForm);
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
                Assert.That(previousProfile, Is.EqualTo(AssessedTravelProfile));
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
            yield return Click("Làm bài đánh giá", placement: true);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Select(label => label.text), Does.Contain("A1 · Nghe (1/4)"));
            Assert.That(PlacementPage().Find("A pencil").GetComponent<Button>().interactable, Is.False);
            yield return CheckAudio("Nghe đoạn ghi âm", "PlacementA11");
            yield return Click("A pencil", placement: true);
            Assert.That(PlacementPage().Find("Bắt đầu thu"), Is.Not.Null);
            SubmitPlacementMark("MeetsTask"); // Model verdict is supplied for this navigation test.
            yield return Click("At ten", placement: true);
            Assert.That(PlacementPage().Find("Nộp bài viết").GetComponent<Button>().interactable, Is.False);
            PlacementPage().Find("Bài viết").GetComponent<InputField>().text =
                "Hi Ben! Can you play football with me on Saturday?";
            Assert.That(PlacementPage().Find("Nộp bài viết").GetComponent<Button>().interactable, Is.True);
            SubmitPlacementMark("MeetsTask");
            Assert.That(PlacementPage().Find("Gợi ý bắt đầu ở A1"), Is.Not.Null);
            Assert.That(PlacementPage().Find("Thử cấp cao hơn"), Is.Not.Null);
            Assert.That(PlayerPrefs.HasKey(ProfileKey), Is.False);
            yield return Click("Tới menu chính", placement: true);
            yield return WaitForScene("MainMenu");
            if (WindowsFoundationPlayer.Stage == "save")
                yield return CaptureScreen("main-menu");
            yield return CheckPlayerProfiles();
            Assert.That(GameObject.Find("Explorer"), Is.Null);
            yield return Click("Bắt đầu chơi");
            yield return WaitForScene("StarterVillage");
            Assert.That(PlayerPrefs.HasKey(ProfileKey), Is.True);
            CheckVillageObjective("Đi tới chỗ Mira");

            Assert.That(GameObject.Find("Village Camera"), Is.Not.Null);
            CheckVillageArtwork();
            if (WindowsFoundationPlayer.Stage == "save")
                yield return CaptureScreen("village-2d", "Village Camera");
            yield return WalkToMira();

            yield return Click("Gặp Mira");
            yield return WaitForScene("Learning");
            Assert.That(GameObject.Find("Mira artwork").GetComponent<RawImage>().texture,
                Is.SameAs(Resources.Load<Texture2D>("Visuals/Mira2D")));
            if (WindowsFoundationPlayer.Stage == "save")
                yield return CaptureScreen("mira-2d-dialogue");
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
            var listeningFeedback = PlacementPage().GetComponentsInChildren<Text>().Single(t => t.text.Contains("Nghe lại và chú ý số đứng sau từ “at”."));
            StringAssert.Contains("<color=#A21E2B><b>8 giờ</b></color>",listeningFeedback.text);
            StringAssert.Contains("Đáp án · 9 giờ",listeningFeedback.text);
            StringAssert.Contains("“Opens at nine” nghĩa là mở cửa lúc 9 giờ.",listeningFeedback.text);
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
                Assert.That(PlayerPrefs.GetString(ProfileKey), Is.EqualTo(AssessedTravelProfile));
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
            yield return Click("Tự luyện", placement: true);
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
            int sortingOrder = canvas.sortingOrder;
            try
            {
                camera.targetTexture = target;
                camera.cullingMask |= 1 << canvas.gameObject.layer;
                canvas.worldCamera = camera;
                canvas.planeDistance = camera.nearClipPlane + .1f;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.sortingOrder = short.MaxValue;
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
                canvas.sortingOrder = sortingOrder;
                camera.targetTexture = null;
                camera.cullingMask = cullingMask;
                RenderTexture.active = active;
                RenderTexture.ReleaseTemporary(target);
                Object.Destroy(screenshot);
            }
        }

        private static IEnumerator CheckAudio(string label, string clipName, bool placement = true)
        {
            yield return Click(label, placement);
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

        [System.Serializable] private class RecordedReviews { public RecordedReview[] cases; }
        [System.Serializable] private class RecordedReview
        {
            public string id, response, raw;
            public string[] criteria, expected, evidence;
            public bool accept;
        }

        [Test]
        public void VoiceReviewSeparatesReadingMatchGrammarAndMeaning()
        {
            var history = System.Type.GetType("EnglishAdventure.Presentation.SkillHistory, Assembly-CSharp", true);
            var record = System.Activator.CreateInstance(history, true);
            var instance = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            void Submit(int day, bool correct, bool independent = true) =>
                history.GetMethod("Apply", instance).Invoke(record, new object[] { day, correct, independent });
            int Due() => (int)history.GetProperty("Due", instance).GetValue(record);
            Submit(100, true, false);
            Assert.That(Due(), Is.Zero);
            Submit(100, true);
            Assert.That(Due(), Is.EqualTo(101));
            int First(string day) => (int)history.GetField(day).GetValue(record);
            Submit(101, false, false);
            Assert.AreEqual(0, First("day1"));
            Submit(101, true);
            Assert.AreEqual(1, First("day1"));
            Assert.That(Due(), Is.EqualTo(107));
            Submit(107, false);
            Assert.That(Due(), Is.EqualTo(108));
            Submit(107, true);
            Assert.That(Due(), Is.EqualTo(108));
            Submit(108, true);
            Assert.That(Due(), Is.EqualTo(130));
            Assert.AreEqual(-1, First("day7"));
            Assert.AreEqual(0, First("day30"));
            record = JsonUtility.FromJson(JsonUtility.ToJson(record), history);
            Assert.AreEqual(-1, First("day7"));
            Submit(130, true);
            Assert.AreEqual(1, First("day30"));
            Assert.That(Due(), Is.Zero);

            const System.Reflection.BindingFlags methods =
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;
            const System.Reflection.BindingFlags fields =
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            var reading = System.Type.GetType("EnglishAdventure.Presentation.SpokenAssessment, Assembly-CSharp", true);
            var compare = reading.GetMethod("CompareReading", methods);
            object correct = compare.Invoke(null, new object[] { "We’ll meet at the cafe at 6:30.", "We will meet at the cafe at six thirty." });
            var status = correct.GetType().GetField("Accepted", fields);
            var details = correct.GetType().GetField("Summary", fields);
            Assert.That(status.GetValue(correct), Is.True);
            object formattedTime = compare.Invoke(null, new object[] { "We’ll meet at the cafe at 6:30.", "We will meet at the cafe at 6.30." });
            Assert.That(status.GetValue(formattedTime), Is.True);
            object incorrect = compare.Invoke(null, new object[] { "The library opens at nine.", "The library at ten." });
            Assert.That(status.GetValue(incorrect), Is.False);
            StringAssert.Contains("opens", (string)details.GetValue(incorrect));
            StringAssert.Contains("nine", (string)details.GetValue(incorrect));

            var judge = System.Type.GetType("EnglishAdventure.Presentation.LocalSpeechReview, Assembly-CSharp", true);
            var match = judge.GetMethod("CheckExample", methods);
            const string offer = "I'll help you carry the shield to the blue tent.";
            object positive = match.Invoke(null, new object[] { "I will help you carry the shield to the blue tent", offer });
            Assert.That(status.GetValue(positive), Is.True);
            object refusal = match.Invoke(null, new object[] { "I will not help you carry the shield to the blue tent.", offer });
            Assert.That(status.GetValue(refusal), Is.False);
            Assert.That(match.Invoke(null, new object[] { "I will carry the shield to the red tent.", offer }), Is.Null);
            var review = judge.GetMethod("ReadReview", methods);
            object grammar = review.Invoke(null, new object[]
            {
                "{\"syntax\":\"issue\",\"meaning\":\"ok\",\"quote\":\"I likes\",\"revision\":\"I like\",\"reason\":\"You named a hobby.\",\"evidence\":\"to draw\"}",
                "I likes to draw.", "Name a hobby.",
            });
            Assert.That(status.GetValue(grammar), Is.False);
            StringAssert.Contains("I like", (string)details.GetValue(grammar));
            StringAssert.Contains("đúng trọng tâm", (string)details.GetValue(grammar));
            object invented = review.Invoke(null, new object[]
            {
                "{\"syntax\":\"issue\",\"meaning\":\"ok\",\"quote\":\"he don't\",\"revision\":\"he doesn't\",\"reason\":\"\"}",
                "I like drawing.", "Name a hobby.",
            });
            StringAssert.Contains("Chưa đủ căn cứ", (string)details.GetValue(invented));
            object missingTime = review.Invoke(null, new object[]
            {
                "{\"syntax\":\"ok\",\"meaning\":\"ok\",\"quote\":\"\",\"revision\":\"\",\"reason\":\"The response proposes a time.\"}",
                "Let's meet at the cafe at Kari.", "Suggest a place and time to meet a friend.",
            });
            Assert.That(status.GetValue(missingTime), Is.False);
            StringAssert.Contains("Chưa nghe được giờ", (string)details.GetValue(missingTime));
            object contraryGrammar = review.Invoke(null, new object[]
            {
                "{\"syntax\":\"ok\",\"meaning\":\"issue\",\"quote\":\"\",\"revision\":\"\",\"reason\":\"The reply omits the time.\"}",
                "She are here.", "Suggest a place and time to meet a friend.",
            });
            Assert.That(status.GetValue(contraryGrammar), Is.False);
            StringAssert.Contains("She is", (string)details.GetValue(contraryGrammar));

            var writing = judge.GetMethod("ParseReview", methods);
            const string invitation = "Text a friend. Invite them to play a game and say which day you can meet.";
            const string questionableVerdict = "{\"syntax\":\"ok\",\"meaning\":\"ok\",\"quote\":\"\",\"revision\":\"\"," +
                "\"reason\":\"The answer is on topic.\",\"evidence\":\"The answer gives a day.\"}";
            object completeInvitation = writing.Invoke(null, new object[]
            {
                questionableVerdict, "Hi Ben! Can you play football with me on Saturday?", invitation, true,
            });
            Assert.That(status.GetValue(completeInvitation), Is.True);
            object noDay = writing.Invoke(null, new object[]
            {
                questionableVerdict, "Hi Ben! Can you play football with me?", invitation, true,
            });
            Assert.That(status.GetValue(noDay), Is.False);
            StringAssert.Contains("ngày hẹn", (string)details.GetValue(noDay));

            const string park = "Text a friend to invite them to the park. Say the day and time.";
            foreach (var item in new[]
            {
                ("How about meeting at the park this Sunday at 3 pm?", true, "đúng trọng tâm"),
                ("Can you come to the park last Monday at two?", false, "đã qua"),
                ("Can you come to the park this Monday?", false, "giờ hẹn"),
                ("I was busy last Monday. Shall we go to the park tomorrow at noon?", true, "đúng trọng tâm")
            })
            {
                object verdict = writing.Invoke(null, new object[] { questionableVerdict, item.Item1, park, true });
                Assert.That(status.GetValue(verdict), Is.EqualTo(item.Item2), item.Item1);
                StringAssert.Contains(item.Item3, (string)details.GetValue(verdict));
            }

            const string threeTenses = "Yesterday I go home. She play tennis every day. I will went to class tomorrow.";
            object corrections = writing.Invoke(null,
                new object[] { "{}", threeTenses, "Describe your plans and activities.", true });
            string explanation = (string)details.GetValue(corrections);
            StringAssert.Contains("I went", explanation);
            StringAssert.Contains("Quá khứ đơn", explanation);
            StringAssert.Contains("She plays", explanation);
            StringAssert.Contains("Hiện tại đơn", explanation);
            StringAssert.Contains("I will go", explanation);
            StringAssert.Contains("Tương lai với will", explanation);
            StringAssert.Contains("Cách dùng", explanation);
            Assert.That(status.GetValue(corrections), Is.False);
            object cleanDraft = writing.Invoke(null,
                new object[] { "{}", "Yesterday I went home. She plays tennis. I will go tomorrow.", "Describe your activities.", true });
            StringAssert.DoesNotContain("Chỗ cần sửa", (string)details.GetValue(cleanDraft));
            object article = writing.Invoke(null, new object[]
            {
                "{\"syntax\":\"ok\",\"meaning\":\"ok\",\"quote\":\"I bought a apple.\",\"revision\":\"I bought an apple.\",\"evidence\":\"I bought an apple.\"}",
                "I bought a apple.", "Write about what you bought.", true,
            });
            StringAssert.Contains("“a apple”", (string)details.GetValue(article));
            StringAssert.Contains("“an apple”", (string)details.GetValue(article));
            StringAssert.Contains("Mạo từ", (string)details.GetValue(article));
            Assert.That(status.GetValue(article), Is.False);

            var rubricType = System.Type.GetType("EnglishAdventure.Presentation.RequiredIdeas, Assembly-CSharp", true);
            var parseIdeas = rubricType.GetMethod("Parse", methods);
            var rubricStatus = rubricType.GetProperty("Verdict", fields);
            var explain = rubricType.GetMethod("Explain", fields);
            string recorded = System.Environment.GetEnvironmentVariable("ENGLISH_RECORDED_RUBRICS");
            if (!string.IsNullOrEmpty(recorded))
            {
                var samples=JsonUtility.FromJson<RecordedReviews>(File.ReadAllText(recorded));
                Assert.AreEqual(186,samples.cases.Length);
                Assert.AreEqual(samples.cases.Length, samples.cases.Select(c => c.id).Distinct().Count());
                int checkedRows = 0;
                foreach(var sample in samples.cases)
                {
                    object parsed=parseIdeas.Invoke(null,new object[]{sample.raw,sample.response,sample.criteria});
                    Assert.AreEqual(sample.accept,(string)rubricStatus.GetValue(parsed)=="ok",sample.id);
                    var lines = ((string)explain.Invoke(parsed, null)).Split('\n');
                    Assert.AreEqual(sample.criteria.Length, sample.expected.Length);
                    for(int i=0;i<sample.criteria.Length;i++)
                    {
                        string label = sample.expected[i] switch
                        {
                            "met" => "Đạt", "missing" => "Thiếu ý", "conflict" => "Sai ý",
                            _ => throw new System.ArgumentException(sample.id)
                        };
                        int line = System.Array.IndexOf(lines, $"{i+1}. {label} — {sample.criteria[i]}");
                        Assert.GreaterOrEqual(line, 0, sample.id + " " + sample.criteria[i]);
                        if (sample.expected[i] != "missing" || (line+1 < lines.Length && lines[line+1].StartsWith("“") && lines[line+1].EndsWith("”")))
                        {
                            StringAssert.StartsWith("“", lines[line+1], sample.id);
                            StringAssert.EndsWith("”", lines[line+1], sample.id);
                            string quote = lines[line+1].Substring(1, lines[line+1].Length-2);
                            Assert.IsNotEmpty(quote, sample.id);
                            StringAssert.Contains(quote, sample.response, sample.id);
                            if (sample.evidence != null && i < sample.evidence.Length && !string.IsNullOrEmpty(sample.evidence[i]))
                                Assert.AreEqual(sample.evidence[i], quote, sample.id + " " + sample.criteria[i]);
                        }
                        else
                            Assert.IsTrue(line+1 < lines.Length && !string.IsNullOrWhiteSpace(lines[line+1]), sample.id);
                        checkedRows++;
                    }
                }
                Assert.AreEqual(501, checkedRows);
                Debug.Log($"Recorded rubric decisions verified: {samples.cases.Length}, criteria: {checkedRows}");
            }
            foreach (bool measured in new[] { false, true })
            {
                var pilotProposal = "Trial the new route for ten days" + (measured ? " and count late arrivals" : "");
                var raw = "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"" + pilotProposal +
                          "\"},{\"id\":2,\"status\":\"met\",\"quote\":\"" + pilotProposal + "\"}]}";
                var pilotReview = parseIdeas.Invoke(null, new object[] { raw, pilotProposal,
                    new[] { "Propose a pilot change", "Give a way to measure the result" } });
                Assert.AreEqual(measured ? "ok" : "issue", rubricStatus.GetValue(pilotReview), pilotProposal);
            }
            var criteria = new[] { "Name a place", "Name a time" };
            const string answer = "Meet me near the fountain after lunch.";
            object unsupported = parseIdeas.Invoke(null, new object[]
            {
                "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"the fountain\"},{\"id\":2,\"status\":\"met\",\"quote\":\"before lunch\"}]}",
                answer, criteria,
            });
            Assert.That(rubricStatus.GetValue(unsupported), Is.EqualTo("unclear"));
            string feedback = (string)explain.Invoke(unsupported, null);
            StringAssert.Contains("Đạt — Name a place", feedback);
            StringAssert.Contains("“the fountain”", feedback);
            StringAssert.DoesNotContain("before lunch", feedback);
            object missing = parseIdeas.Invoke(null, new object[]
            {
                "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"the fountain\"},{\"id\":2,\"status\":\"missing\",\"quote\":\"\"}]}",
                answer, criteria,
            });
            Assert.That(rubricStatus.GetValue(missing), Is.EqualTo("issue"));
            StringAssert.Contains("Thiếu ý — Name a time", (string)explain.Invoke(missing, null));
            object duplicate = parseIdeas.Invoke(null, new object[]
            {
                "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"the fountain\"},{\"id\":1,\"status\":\"met\",\"quote\":\"the fountain\"},{\"id\":2,\"status\":\"met\",\"quote\":\"after lunch\"}]}",
                answer, criteria,
            });
            Assert.That(rubricStatus.GetValue(duplicate), Is.EqualTo("unclear"));
            object unavailableDay = parseIdeas.Invoke(null, new object[]
            {
                "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"Thursday\"}]}",
                "Let's play tennis. I'm not free on Thursday.", new[] { "State the day you can meet" },
            });
            Assert.That(rubricStatus.GetValue(unavailableDay), Is.EqualTo("issue"));
            StringAssert.Contains("I'm not free on Thursday", (string)explain.Invoke(unavailableDay, null));
            object availableDay = parseIdeas.Invoke(null, new object[]
            {
                "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"Saturday works\"}]}",
                "I'm not free on Thursday, but Saturday works.", new[] { "State the day you can meet" },
            });
            Assert.That(rubricStatus.GetValue(availableDay), Is.EqualTo("ok"));
            object CheckDate(string excerpt, string response, string criterion = "State the day you can meet")
                => parseIdeas.Invoke(null, new object[]
                {
                    "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"" + excerpt + "\"}]}",
                    response, new[] { criterion },
                });
            const string pastGame = "We played cards last Monday. I hope your week is going well.";
            object oldDay = CheckDate("Monday", pastGame);
            Assert.That(rubricStatus.GetValue(oldDay), Is.EqualTo("issue"));
            StringAssert.Contains("We played cards last Monday", (string)explain.Invoke(oldDay, null));
            StringAssert.Contains("đã qua", (string)explain.Invoke(oldDay, null));
            Assert.That(rubricStatus.GetValue(CheckDate("played cards", pastGame, "Invite the friend to play a game")), Is.EqualTo("issue"));
            Assert.That(rubricStatus.GetValue(CheckDate("Saturday", "Would you like to play on Saturday?")), Is.EqualTo("ok"));
            const string alternative = "We played chess on Saturday. Can you come on Friday?";
            Assert.That(rubricStatus.GetValue(CheckDate("Saturday", alternative)), Is.EqualTo("unclear"));
            Assert.That(rubricStatus.GetValue(CheckDate("Friday", alternative)), Is.EqualTo("ok"));
            const string changedDay = "We played chess last Tuesday. Would you like to play again this Saturday?";
            object newDay = CheckDate("We played chess last Tuesday.", changedDay);
            Assert.That(rubricStatus.GetValue(newDay), Is.EqualTo("ok"));
            StringAssert.Contains("Would you like to play again this Saturday", (string)explain.Invoke(newDay, null));
            StringAssert.DoesNotContain("Tuesday", (string)explain.Invoke(newDay, null));
            object inventedDate = CheckDate("I can meet you on Saturday.", "Would you like to play a board game with me?");
            Assert.That(rubricStatus.GetValue(inventedDate), Is.EqualTo("issue"));
            StringAssert.DoesNotContain("I can meet you on Saturday.", (string)explain.Invoke(inventedDate, null));
            const string changedPlan = "Would you like to play chess? I can't meet on Monday, but Friday works for me.";
            object replacement = CheckDate(changedPlan, changedPlan);
            Assert.That(rubricStatus.GetValue(replacement), Is.EqualTo("ok"));
            StringAssert.Contains("Friday works for me", (string)explain.Invoke(replacement, null));
            object unsupportedDate = CheckDate("We can meet by the fountain", "We played cards last Monday. Shall we play again next Friday?");
            Assert.That(rubricStatus.GetValue(unsupportedDate), Is.EqualTo("ok"));
            StringAssert.Contains("Shall we play again next Friday", (string)explain.Invoke(unsupportedDate, null));
            StringAssert.DoesNotContain("fountain", (string)explain.Invoke(unsupportedDate, null));
            Assert.That(rubricStatus.GetValue(CheckDate("Friday", "Maybe next week.")), Is.EqualTo("unclear"));
            object noQuestion = parseIdeas.Invoke(null, new object[]
            {
                "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"Thanks\"}]}",
                "I cannot attend this week. Thanks, Jo.", new[] { "Ask when the next meeting is" },
            });
            Assert.That(rubricStatus.GetValue(noQuestion), Is.EqualTo("issue"));
            object noReturn = parseIdeas.Invoke(null, new object[]
            {
                "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"tomorrow\"}]}",
                "Could I borrow a ruler tomorrow?", new[] { "Say when you will return it" },
            });
            Assert.That(rubricStatus.GetValue(noReturn), Is.EqualTo("issue"));
            const string objectionRequirement = "Address an objection";
            const string proposal = "I'd compare completion rates before and after offering flexible times.";
            object proposalOnly = parseIdeas.Invoke(null, new object[]
            {
                "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"I'd compare completion rates\"}]}",
                proposal, new[] { objectionRequirement },
            });
            Assert.That(rubricStatus.GetValue(proposalOnly), Is.EqualTo("unclear"));
            StringAssert.Contains("Nêu một ý kiến phản đối cụ thể", (string)explain.Invoke(proposalOnly, null));
            const string rebuttal = "Some argue flexible hours are costly, but existing staff could stagger their shifts.";
            object supportedObjection = parseIdeas.Invoke(null, new object[]
            {
                "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"Some argue flexible hours are costly, but existing staff could stagger their shifts.\"}]}",
                rebuttal, new[] { objectionRequirement },
            });
            Assert.That(rubricStatus.GetValue(supportedObjection), Is.EqualTo("ok"));
            const string fairnessTest = "We would compare application completion rates across shifts.";
            object descriptiveFairness = parseIdeas.Invoke(null, new object[]
            {
                "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"Not everyone has a computer.\"}]}",
                "Not everyone has a computer.", new[] { "Propose a test for fairness" },
            });
            Assert.That(rubricStatus.GetValue(descriptiveFairness), Is.EqualTo("unclear"));
            object negatedFairness = parseIdeas.Invoke(null, new object[]
            {
                "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"compare completion rates across groups\"}]}",
                "We will not compare completion rates across groups.", new[] { "Propose a test for fairness" },
            });
            Assert.That(rubricStatus.GetValue(negatedFairness), Is.EqualTo("unclear"));
            foreach (string statement in new[]
            {
                "The old audit advised us to compare completion rates across groups.",
                "We could compare completion rates across groups?",
                "We should pause the trial rather than compare completion rates across groups.",
            })
            {
                object unsupportedMeasure = parseIdeas.Invoke(null, new object[]
                {
                    "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"compare completion rates across groups\"}]}",
                    statement, new[] { "Propose a test for fairness" },
                });
                Assert.That(rubricStatus.GetValue(unsupportedMeasure), Is.EqualTo("unclear"), statement);
            }
            object swapped = parseIdeas.Invoke(null, new object[]
            {
                "{\"items\":[{\"id\":1,\"status\":\"met\",\"quote\":\"We would compare application completion rates across shifts.\"}," +
                    "{\"id\":2,\"status\":\"met\",\"quote\":\"Some argue flexible hours are costly, but existing staff could stagger their shifts.\"}]}",
                rebuttal + " " + fairnessTest, new[] { objectionRequirement, "Propose a test for fairness" },
            });
            var swap = rubricType.GetMethod("TryRepairFairnessSwap", fields);
            object[] swapArguments = { -1 };
            Assert.That(swap.Invoke(swapped, swapArguments), Is.True);
            Assert.That(swapArguments[0], Is.EqualTo(1));
            Assert.That(rubricStatus.GetValue(swapped), Is.EqualTo("unclear"));
            var findTest = rubricType.GetMethod("TryFindFairnessTest", fields);
            Assert.That(findTest.Invoke(swapped, new object[] { 1, rebuttal }), Is.False);
            Assert.That(findTest.Invoke(swapped, new object[] { 1, rebuttal + " " + fairnessTest }), Is.True);
            Assert.That(rubricStatus.GetValue(swapped), Is.EqualTo("ok"));
            StringAssert.Contains(fairnessTest, (string)explain.Invoke(swapped, null));
            var grammarFor = rubricType.GetMethod("GrammarFor", methods);
            string rubricGrammar = (string)grammarFor.Invoke(null, new object[] { 3 });
            StringAssert.Contains("ws \"3\" ws", rubricGrammar);
            StringAssert.DoesNotContain("REQUIRED_ROWS", rubricGrammar);

            var reviewWithRubric = judge.GetMethod("ParseReviewCore", methods);
            const string flatteringReview = "{\"syntax\":\"ok\",\"meaning\":\"ok\",\"quote\":\"\",\"revision\":\"\",\"evidence\":\"the fountain\"}";
            object blended = reviewWithRubric.Invoke(null, new[] { flatteringReview, answer, "Suggest a place and time.", (object)false, missing, false });
            Assert.That(status.GetValue(blended), Is.False);
            StringAssert.Contains("Thiếu ý — Name a time", (string)details.GetValue(blended));

            var catalog = System.Type.GetType("EnglishAdventure.Presentation.PlacementRubrics, Assembly-CSharp", true);
            var find = catalog.GetMethod("Find", methods);
            var checks = System.Type.GetType("EnglishAdventure.Presentation.PlacementLevelChecks, Assembly-CSharp", true);
            var get = checks.GetMethod("GetForAge", methods);
            var audio = checks.GetMethod("AudioForAge", methods);
            var types = get.GetParameters();
            var prompts = new HashSet<string>();
            var recordings = new HashSet<string>();
            for (int age = 0; age < 3; age++)
            for (int level = 0; level < 6; level++)
            for (int form = 0; form < 3; form++)
            {
                object[] args = { System.Enum.ToObject(types[0].ParameterType, age),
                    System.Enum.ToObject(types[1].ParameterType, level), form };
                var pack = get.Invoke(null, args);
                var name = (string)audio.Invoke(null, args);
                Assert.That(pack, Is.Not.Null, name);
                Assert.That(recordings.Add(name), Is.True, name);
                var clip = Resources.Load<AudioClip>("LearningAudio/" + name);
                Assert.That(clip != null && clip.length > 1, Is.True, name);
                object Field(string key) => pack.GetType().GetField(key, fields).GetValue(pack);
                foreach (var part in new[] { "Listening", "Reading" })
                {
                    var options = (string[])Field(part + "Options");
                    Assert.That(options.Distinct().Count(), Is.EqualTo(3), name);
                    Assert.That((int)Field(part + "Answer"), Is.InRange(0, 2), name);
                }
                object task = Field("Writing");
                foreach (string prompt in new[] { (string)Field("SpeakingPrompt"),
                    (string)task.GetType().GetField("Prompt", fields).GetValue(task) })
                {
                    Assert.That(prompts.Add(prompt), Is.True, name);
                    Assert.That(((string[])find.Invoke(null, new object[] { prompt })).Length, Is.InRange(2, 5), name);
                }
            }
            Assert.That(prompts.Count, Is.EqualTo(108));
            Assert.That((string[])find.Invoke(null, new object[]
            {
                "Should a community centre make some classes free? Weigh a benefit and a cost, then defend a policy.",
            }), Has.Length.EqualTo(3));
        }

        [UnityTest]
        [Timeout(900000)]
        public IEnumerator VoiceEnginesCheckRecordedEnglishOnWindows()
        {
            string fixtures = System.Environment.GetEnvironmentVariable("ENGLISH_SPEECH_QA_FIXTURES");
            string root = System.Environment.GetEnvironmentVariable("ENGLISH_SPEECH_QA_ROOT");
            if (WindowsFoundationPlayer.Stage != "save" || string.IsNullOrWhiteSpace(fixtures) || string.IsNullOrWhiteSpace(root))
                Assert.Ignore("This test uses offline speech engines and prepared WAVs in the Windows save stage.");

            var type = System.Type.GetType("EnglishAdventure.Presentation.LocalSpeechReview, Assembly-CSharp", true);
            object assessor = System.Activator.CreateInstance(type,
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic, null, new object[] { root }, null);
            var check = type.GetMethod("Check", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            const string destination = "We’ll meet at the cafe at 6:30.";
            const string task = "Suggest a place and time to meet a friend.";
            var cases = new[]
            {
                (name: "reading-match", prompt: destination, read: true, accepted: true, proof: "khớp"),
                (name: "reading-different-time", prompt: destination, read: true, accepted: false, proof: "seven"),
                (name: "reading-match", prompt: task, read: false, accepted: true, proof: "đúng trọng tâm"),
                (name: "speaking-grammar", prompt: task, read: false, accepted: false, proof: "She is"),
            };
            if (File.Exists(Path.Combine(fixtures, "guardian-reply.wav")))
            {
                var guardian = JsonUtility.FromJson<QuestCases>(Resources.Load<TextAsset>("GuardianQuests").text)
                    .items.Single(x => x.level == "A1" && x.region == "Battlefield");
                string challenge = guardian.speaking;
                cases = cases.Concat(new[]
                {
                    ("guardian-reply", challenge, false, true, "đúng trọng tâm"),
                    ("speaking-off-topic", challenge, false, false, "giúp mang khiên")
                }).ToArray();
            }
            bool solo = File.Exists(Path.Combine(fixtures, "solo-a1.wav"));
            if (solo)
            {
                var quests = JsonUtility.FromJson<QuestCases>(Resources.Load<TextAsset>("GuardianQuests").text).items;
                string Prompt(string level, string area) => quests.Single(x => x.level == level && x.region == area).speaking;
                cases = cases.Concat(new[]
                {
                    ("solo-a1", Prompt("A1", "Dungeon"), false, true, "đúng trọng tâm"),
                    ("solo-a2", Prompt("A2", "Battlefield"), false, true, "đúng trọng tâm"),
                    ("solo-b1", "The train leaves at ten, but we must arrive at eight.", true, false, "ten"),
                    ("solo-b2", "Bring a torch and ask a guard to escort you if you have no pass.", true, false, "“the”"),
                    ("solo-c1", Prompt("C1", "Battlefield"), false, true, "đúng trọng tâm"),
                    ("solo-c2", "The seal is inconclusive evidence.", true, false, "inconclusive"),
                    ("solo-negative", Prompt("A1", "Battlefield"), false, false, "not")
                }).ToArray();
            }
            foreach (var lesson in cases)
            {
                byte[] audio = File.ReadAllBytes(Path.Combine(fixtures, lesson.name + ".wav"));
                var job = (System.Threading.Tasks.Task)check.Invoke(assessor, new object[]
                {
                    audio, lesson.name.StartsWith("solo-") && lesson.name != "solo-negative" ?
                        lesson.name.Substring(5).ToUpperInvariant() : "A1", lesson.prompt, lesson.read, System.Threading.CancellationToken.None,
                });
                while (!job.IsCompleted) yield return null;
                job.GetAwaiter().GetResult();
                object response = job.GetType().GetProperty("Result").GetValue(job);
                var resultFields = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                string summary = (string)response.GetType().GetField("Summary", resultFields).GetValue(response);
                string transcript = (string)response.GetType().GetField("Transcript", resultFields).GetValue(response);
                string label = $"{lesson.name} ({(lesson.read ? "reading" : "speaking")}): {transcript}\n{summary}";
                Assert.That(response.GetType().GetField("Accepted", resultFields).GetValue(response), Is.EqualTo(lesson.accepted), label);
                StringAssert.Contains(lesson.proof, summary, label);
                Debug.Log($"Offline speech fixture passed: {label}");
            }
            if (!solo) yield break;
            var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            var writing = type.Assembly.GetType("EnglishAdventure.Presentation.WritingTask", true);
            var assignment = System.Activator.CreateInstance(writing, flags, null, new object[]
            {
                "Tin nhắn", "Text a friend to invite them to the park. Say the day and time.",
                "Mời bạn · Ngày · Giờ", "", 5, 55
            }, null);
            foreach (var sample in new[]
            {
                (text: "Hi Alex! Would you like to go to the park on Sunday at three?", pass: true, proof: "đúng trọng tâm"),
                (text: "Hi Alex! Can you come to the park at three?", pass: false, proof: "ngày hẹn"),
                (text: "She are my friend. Can you meet me at the park on Sunday at three?", pass: false, proof: "She is")
            })
            {
                var job = (System.Threading.Tasks.Task)type.GetMethod("CheckWriting", flags).Invoke(assessor,
                    new object[] { "A1", assignment, sample.text, System.Threading.CancellationToken.None, null });
                while (!job.IsCompleted) yield return null;
                job.GetAwaiter().GetResult();
                object result = job.GetType().GetProperty("Result").GetValue(job);
                var summary = (string)result.GetType().GetField("Summary", flags).GetValue(result);
                Assert.That(result.GetType().GetField("Accepted", flags).GetValue(result), Is.EqualTo(sample.pass), summary);
                StringAssert.Contains(sample.proof, summary);
                Debug.Log("Solo writing passed: " + sample.text + "\n" + summary);
            }
        }

        private static IEnumerator WalkToMira()
        {
            GameObject explorer = GameObject.Find("Explorer");
            Assert.That(explorer, Is.Not.Null);
            Assert.That(GameObject.Find("Mira"), Is.Not.Null);
            Button talkButton = FindTalkButton();
            Assert.That(talkButton.isActiveAndEnabled, Is.False);
            Transform forward = GameObject.Find("Interface/Safe Area").transform.Find("▲");
            var controls = InstallTestInput(out _);
            PointerEventData touch = null;
            if (Application.isMobilePlatform)
            {
                Assert.That(forward, Is.Not.Null);
                touch = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left, pointerId = 0 };
                Assert.That(ExecuteEvents.Execute(forward.gameObject, touch, ExecuteEvents.pointerDownHandler), Is.True);
            }
            else
            {
                CheckNoDesktopPad();
                controls.Movement = Vector2.up;
            }
            float deadline = Time.realtimeSinceStartup + 10f;
            while (!talkButton.isActiveAndEnabled && Time.realtimeSinceStartup < deadline)
                yield return null;

            if (touch != null)
                Assert.That(ExecuteEvents.Execute(forward.gameObject, touch, ExecuteEvents.pointerUpHandler), Is.True);
            controls.Movement = Vector2.zero;
            Assert.That(talkButton.isActiveAndEnabled, Is.True);
            float stoppedAt = explorer.transform.position.y;
            yield return null;
            yield return null;
            Assert.That(explorer.transform.position.y, Is.EqualTo(stoppedAt).Within(.001f));
        }

        private static void CheckNoDesktopPad()
        {
            if (Application.isMobilePlatform) return;
            Transform hud = GameObject.Find("Interface/Safe Area").transform;
            foreach (string direction in new[] { "▲", "◀", "▼", "▶" })
                Assert.That(hud.Find(direction), Is.Null, direction);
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

            input.Movement = Vector2.down;
            yield return new WaitForSeconds(.5f);
            input.Movement = Vector2.zero;
            yield return null;
            Collider2D paving = GameObject.Find("Walkable paving").GetComponent<Collider2D>();
            Assert.That(paving.OverlapPoint(explorer.position), Is.True);
            Assert.That(explorer.position.y - paving.bounds.min.y, Is.InRange(0f, .20f));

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
            float stoppedAt = explorer.position.y;
            yield return null;
            Assert.That(explorer.position.y, Is.EqualTo(stoppedAt).Within(.001f));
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

        private static void CheckVillageArtwork()
        {
            Assert.That(GameObject.Find("Village Camera").GetComponent<Camera>().orthographic, Is.True);
            Assert.That(GameObject.Find("Village Map").GetComponent<SpriteRenderer>().sprite.texture,
                Is.SameAs(Resources.Load<Texture2D>("Visuals/VillageMap2D")));
            Assert.That(GameObject.Find("Mira").transform.Find("Sprite").GetComponent<SpriteRenderer>().sprite.texture,
                Is.SameAs(Resources.Load<Texture2D>("Visuals/Mira2D")));
            Assert.That(GameObject.Find("Explorer").GetComponent<CharacterController>(), Is.Null);
            Collider2D paving = GameObject.Find("Walkable paving").GetComponent<Collider2D>();
            Collider2D crystal = GameObject.Find("Knowledge Crystal").GetComponent<Collider2D>();
            Assert.That(paving.OverlapPoint(crystal.bounds.center), Is.True);
            Assert.That(crystal.OverlapPoint(paving.bounds.center), Is.False);
        }

        private static IEnumerator VerifyAccount()
        {
            var type = System.Type.GetType("EnglishAdventure.Presentation.CloudPlayer, Assembly-CSharp", true);
            var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            string user = "qa" + System.Guid.NewGuid().ToString("N").Substring(0,16);
            string password = System.Guid.NewGuid().ToString("N");
            for (int pass = 0; pass < 2; pass++)
            {
                yield return SceneManager.LoadSceneAsync("Bootstrap");
                yield return WaitForScene("Bootstrap");
                var view = GameObject.Find("Interface").GetComponent("FoundationUi");
                var area = view.transform.Find("Safe Area");
                foreach (Transform child in area) child.gameObject.SetActive(false);
                bool entered = false;
                view.GetType().GetMethod("ShowAccount",flags).Invoke(view, new object[] {new System.Action(() => entered = true)});
                var card = area.Find("Account");
                if (pass == 0) card.Find("Tạo tài khoản").GetComponent<Button>().onClick.Invoke();
                yield return CaptureScreen(pass == 0 ? "account-register" : "account-login");
                var inputs = card.GetComponentsInChildren<InputField>();
                Assert.AreEqual(pass == 0 ? 3 : 2, inputs.Length);
                inputs[0].text = user;
                Assert.AreEqual(InputField.ContentType.Password, inputs[1].contentType);
                var submit = card.GetComponentsInChildren<Button>().Single(b => b.name == "Đăng nhập");
                inputs[1].text = "short";
                submit.onClick.Invoke();
                Assert.IsTrue(card.GetComponentsInChildren<Text>().Any(t=>t.text.Contains("cần ít nhất 6")));
                inputs[1].text = password;
                if (pass == 0) inputs[2].text = password;
                submit.onClick.Invoke();
                float deadline = Time.realtimeSinceStartup + 36;
                while (!entered && Time.realtimeSinceStartup < deadline && !card.GetComponent<CanvasGroup>().interactable) yield return null;
                Assert.IsTrue(entered, "Account form did not open the profile");
                var player = type.GetField("Current",System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).GetValue(null);
                var values = (Dictionary<string,string>)type.GetField("Values",flags).GetValue(player);
                if (pass == 0)
                {
                    values["EnglishAdventure.Test"] = "checkpoint";
                    type.GetMethod("Save",flags).Invoke(player,null);
                }
                else Assert.AreEqual("checkpoint",values["EnglishAdventure.Test"]);
                if (System.Environment.GetEnvironmentVariable("ENGLISH_ACTIVITY_TEST") == "1")
                {
                    string path = Path.Combine(Application.persistentDataPath,"StudioLearning.json");
                    float until = Time.realtimeSinceStartup + 18;
                    while ((!File.Exists(path) || !File.ReadAllText(path).Contains("Studio Voice QA")) && Time.realtimeSinceStartup < until) yield return null;
                    Assert.IsTrue(File.ReadAllText(path).Contains("Studio Voice QA"));
                }
                var close = (System.Threading.Tasks.Task)type.GetMethod("Close",flags).Invoke(player,null);
                while (!close.IsCompleted) yield return null;
                Assert.IsFalse(close.IsFaulted);
                PlayerPrefs.DeleteKey("CloudPlayer.v1." + user);
            }
            Debug.Log("Account restore verified");
        }

        [UnityTest]
        public IEnumerator PublishedStudioContentMatchesTheProfileAndOpensFromTheLibrary()
        {
            if (WindowsFoundationPlayer.Stage == null)
                Assert.Ignore("Uses the isolated Windows acceptance player and a published Studio fixture.");
            string source = System.Environment.GetEnvironmentVariable("ENGLISH_STUDIO_QA_CONTENT");
            if (string.IsNullOrEmpty(source))
                Assert.Ignore("Set ENGLISH_STUDIO_QA_CONTENT to the published browser test fixture.");

            if (System.Environment.GetEnvironmentVariable("ENGLISH_ACCOUNT_TEST") == "1")
                yield return VerifyAccount();
            string bankSource = Path.Combine(Path.GetDirectoryName(source), "StudioGuardians.json");
            var apply = System.Type.GetType("EnglishAdventure.Presentation.StudioSync, Assembly-CSharp", true)
                .GetMethod("Apply", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            string dir = Path.Combine(Application.temporaryCachePath, System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try
            {
                foreach (bool quests in new[] { false, true })
                {
                    string raw = File.ReadAllText(quests ? bankSource : source);
                    string file = Path.Combine(dir, quests ? "StudioGuardians.json" : "StudioLearning.json");
                    File.WriteAllText(file, "previous");
                    object Apply(string data) => apply.Invoke(null, new object[] { dir, quests, data });
                    Assert.AreEqual("updated", Apply(raw));
                    Assert.AreEqual("previous", File.ReadAllText(file + ".bak"));
                    Assert.AreEqual("unchanged", Apply(raw));
                    Assert.AreEqual("invalid", Apply("{}"));
                    Assert.AreEqual(raw, File.ReadAllText(file));
                }
            }
            finally { Directory.Delete(dir, true); }
            if (File.Exists(bankSource)) yield return VerifyGuardianPublication(bankSource);
            string contentPath = Path.Combine(Application.persistentDataPath, "StudioLearning.json");
            byte[] previous = File.Exists(contentPath) ? File.ReadAllBytes(contentPath) : null;
            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                File.Copy(source, contentPath, true);
                yield return SceneManager.LoadSceneAsync("Bootstrap");
                yield return WaitForScene("Bootstrap");
                yield return Click("Từ 18 tuổi", placement: true);
                yield return Click("Du lịch", placement: true);
                yield return Click("A2", placement: true);
                yield return CheckAudio("Nghe đoạn ghi âm", "PlacementA21");
                yield return Click("Outside at six", placement: true);
                yield return Click("Chưa thu âm", placement: true);
                yield return Click("The shop had no larger coat.", placement: true);
                yield return Click("Chưa nộp bài", placement: true);
                Assert.That(PlacementPage().Find("Tới menu chính"), Is.Null);
                yield return Click("Thử đề A1", placement: true);
                yield return CheckAudio("Nghe đoạn ghi âm", "PlacementA11");
                yield return Click("Quay lại", placement: true);
                yield return Click("A2", placement: true);
                yield return CheckAudio("Nghe đoạn ghi âm", "PlacementA22");
                yield return Click("Quay lại", placement: true);
                yield return Click("A2", placement: true);
                yield return CheckAudio("Nghe đoạn ghi âm", "PlacementA23");
                yield return Click("Before three", placement: true);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(t => t.text.Contains("a shop you often visit")), Is.True);
                SubmitPlacementMark("MeetsTask");
                yield return Click("A large suitcase", placement: true);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(t => t.text.Contains("Email a hotel")), Is.True);
                Assert.That(PlayerPrefs.GetInt(PlacementFormKey + ".A2"), Is.Zero);
                Assert.That(PlayerPrefs.GetInt(PlacementFormKey + ".A1"), Is.EqualTo(1));
                SubmitPlacementMark("MeetsTask");
                Assert.That(PlacementPage().Find("Chuyến tàu cuối tuần"), Is.Not.Null);
                yield return Click("Tới menu chính", placement: true);
                yield return WaitForScene("MainMenu");
                yield return Click("Bắt đầu chơi");
                yield return WaitForScene("StarterVillage");
                yield return WalkToStudyStop("Vào thư viện", Vector2.left);
                yield return WaitForScene("Learning");
                yield return Click("Bài của bạn", placement: true);
                Assert.That(PlacementPage().Find("Chuyến tàu cuối tuần"), Is.Not.Null);
                yield return Click("Bước tiếp", placement: true);
                yield return Click("Mở bài nói", placement: true);
                Assert.That(PlacementPage().Find("A2 · Nói"), Is.Not.Null);
                yield return Click("Về bài học", placement: true);
                yield return Click("Bước trước", placement: true);
                yield return Click("Mở bài đọc", placement: true);
                Assert.That(PlacementPage().Find("Where is the train going?"), Is.Not.Null);
                yield return Click("The airport", placement: true);
                Assert.That(PlacementPage().Find("Chưa đúng"), Is.Not.Null);
                Assert.IsTrue(PlacementPage().GetComponentsInChildren<Text>().Any(t=>t.text.Contains("<color=#A21E2B>") && t.text.Contains("Đáp án")));
                yield return CaptureScreen("choice-correction");
                yield return Click("Thử lại", placement: true);
                yield return Click("The museum", placement: true);
                Assert.That(PlacementPage().Find("Đúng"), Is.Not.Null);
                yield return Click("Quay lại", placement: true);
                yield return Click("Chọn cấp", placement: true);
                yield return Click("Câu hỏi bổ sung", placement: true);
                Assert.That(PlacementPage().Find("Where is the train going?"), Is.Not.Null);
                yield return Click("Quay lại", placement: true);
                yield return Click("Về làng", placement: true);
                yield return WaitForScene("StarterVillage");

                if (System.Environment.GetEnvironmentVariable("ENGLISH_ACTIVITY_TEST") == "1")
                {
                    Assert.IsNotNull(previous);
                    File.WriteAllBytes(contentPath,previous);
                    yield return WalkToStudyStop("Vào thư viện",Vector2.left);
                    yield return WaitForScene("Learning");
                    yield return Click("Luyện thêm",placement:true);
                    yield return CaptureScreen("studio-activities");
                    yield return Click("Nghe · Studio Audio QA",placement:true);
                    yield return Click("Nghe bài",placement:true);
                    var player = GameObject.Find("Interface").GetComponent<AudioSource>();
                    Assert.IsTrue(player.isPlaying);
                    StringAssert.StartsWith("Studio-",player.clip.name);
                    yield return Click("Museum",placement:true);
                    Assert.IsNotNull(PlacementPage().Find("Đúng"));
                    yield return Click("Quay lại",placement:true);
                    yield return Click("Nói · Studio Voice QA",placement:true);
                    yield return Click("Tiêu chí",placement:true);
                    Assert.IsNotNull(PlacementPage().Find("Tiêu chí bắt buộc"));
                    yield return Click("Quay lại",placement:true);
                    yield return Click("Nói qua micro",placement:true);
                    Assert.IsNotNull(PlacementPage().Find("Bắt đầu thu"));
                    yield return Click("Quay lại",placement:true);
                    yield return Click("Về bài học",placement:true);
                    yield return Click("Viết · Studio Text QA",placement:true);
                    PlacementPage().GetComponentInChildren<InputField>().text="We can go by train on Tuesday.";
                    yield return Click("Về bài học",placement:true);
                    yield return Click("Viết · Studio Text QA",placement:true);
                    Assert.AreEqual("We can go by train on Tuesday.",PlacementPage().GetComponentInChildren<InputField>().text);
                    yield return Click("Tiêu chí",placement:true);
                    Assert.IsNotNull(PlacementPage().Find("Tiêu chí bắt buộc"));
                    File.Copy(source,contentPath,true);
                }
                // The same level with a different learning goal still uses the built-in lesson.
                PlayerPrefs.SetString(ProfileKey, "2:0:0:0:0:1:0");
                yield return SceneManager.LoadSceneAsync("StarterVillage");
                yield return WaitForScene("StarterVillage");
                yield return WalkToStudyStop("Vào thư viện", Vector2.left);
                yield return WaitForScene("Learning");
                Assert.That(PlacementPage().Find("Câu hỏi bổ sung"), Is.Null);
                yield return Click("Bài của bạn", placement: true);
                Assert.That(PlacementPage().Find("Chuyến tàu cuối tuần"), Is.Null);
                Assert.That(PlacementPage().Find("Nghe"), Is.Not.Null);
            }
            finally
            {
                if (previous == null) File.Delete(contentPath);
                else File.WriteAllBytes(contentPath, previous);
            }
        }

        [UnityTest]
        public IEnumerator LibraryOffersSixLevelsWithFourSkillsAndIndependentProgress()
        {
            string[] levels = { "A1", "A2", "B1", "B2", "C1", "C2" };
            string[] listening = { "On foot", "The meeting place", "Admit visitors in timed groups",
                "Trial online reservations", "The success measure misses who lost access",
                "Administrative savings versus costs shifted to users" };
            string[] reading = { "At 10:30", "Call the cafe", "To see whether extra opening is practical",
                "It is useful but incomplete", "The decision may be effectively settled",
                "Access and interpretation can change in different directions" };
            string[] nextListening = { "On the blue desk", "At the station", "Give two volunteers different jobs",
                "To compare cup returns and waiting times", "Starting the course versus completing it",
                "Accurate events can coexist with lost social meaning" };
            string[] nextReading = { "One book and a pencil", "Buy a train ticket", "The hall is busy earlier",
                "Short-term waste fell, but total cost is unknown", "It may have little influence on the contract decision",
                "Keep well-timed subtitles for all and pilot notes on three films" };
            string[] terms = { "borrow", "valid", "queue", "deposit", "plausible", "fidelity" };
            string[] primaryKeys = levels.Select(level => "EnglishAdventure.Library.v1." + level).ToArray();
            string[] keys = primaryKeys.Concat(primaryKeys.Select(key => key + ".practice")).ToArray();
            var schedules = levels.SelectMany(level => new[] { "Child", "Teen", "Adult" }
                .SelectMany(age => new[] { "Listening", "Reading" }
                    .Select(skill => $"EnglishAdventure.SkillReview.v1.{age}.{level}.{skill}")))
                .Concat(new[] { 3, 4, 6 }.Select(mode => $"EnglishAdventure.OpenReview.v1.Child.A1.{mode}"))
                .ToDictionary(key => key, key => PlayerPrefs.GetString(key));
            foreach (string schedule in schedules.Keys) PlayerPrefs.DeleteKey(schedule);
            var masks = keys.ToDictionary(key => key, key => PlayerPrefs.GetInt(key, -1));
            var drafts = keys.ToDictionary(key => key, key => PlayerPrefs.HasKey(key + ".draft")
                ? PlayerPrefs.GetString(key + ".draft") : null);
            foreach (string key in keys)
            {
                PlayerPrefs.DeleteKey(key);
                PlayerPrefs.DeleteKey(key + ".draft");
            }

            try
            {
                PlayerPrefs.SetString(ProfileKey, "2:2:2:2:2");
                yield return SceneManager.LoadSceneAsync("StarterVillage");
                yield return WaitForScene("StarterVillage");
                if (WindowsFoundationPlayer.Stage == "save")
                {
                    yield return ResizeToCompactWindow();
                    yield return CaptureScreen("village-learning-stops-compact", "Village Camera");
                }
                yield return WalkToStudyStop("Vào thư viện", Vector2.left);
                yield return WaitForScene("Learning");
                if (WindowsFoundationPlayer.Stage == "save")
                    yield return CaptureScreen("library-levels-compact");

                for (int i = 0; i < levels.Length; i++)
                {
                    yield return Click(levels[i], placement: true);
                    yield return Click("Nghe", placement: true);
                    yield return CheckAudio("Nghe bài", "Library" + levels[i]);
                    yield return Click("Xem lời thoại", placement: true);
                    CheckPracticeTextFits();
                    if (i == 0)
                    {
                        yield return Click("By bus", placement: true);
                        Assert.That(PlayerPrefs.HasKey(keys[i]), Is.False);
                        yield return Click("Xem giải thích", placement: true);
                        Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label =>
                            label.text.Contains("I take the bus") && label.text.Contains("I walk to school")), Is.True);
                        yield return Click("Thử lại", placement: true);
                    }
                    yield return Click(listening[i], placement: true);
                    yield return Click("Về bài học", placement: true);
                    yield return Click("Đọc", placement: true);
                    if (i == 1)
                    {
                        yield return Click("Đọc thành tiếng", placement: true);
                        Assert.That(PlacementPage().Find("Bắt đầu thu"), Is.Not.Null);
                        CheckPracticeTextFits();
                        string soundFolder = System.Environment.GetEnvironmentVariable("ENGLISH_SOUND_TESTS");
                        if (WindowsFoundationPlayer.Stage == "save" && !string.IsNullOrEmpty(soundFolder))
                            yield return CheckSoundPractice(soundFolder);
                        yield return Click("Quay lại", placement: true);
                    }
                    CheckPracticeTextFits();
                    if (i == 5 && WindowsFoundationPlayer.Stage == "save")
                        yield return CaptureScreen("library-c2-reading-compact");
                    yield return Click(reading[i], placement: true);
                    yield return Click("Về bài học", placement: true);
                    yield return Click("Tiến bộ", true);
                    CheckAdventureWard("Tiến bộ · " + levels[i]);
                    CheckPracticeTextFits();
                    if (i == 0 && WindowsFoundationPlayer.Stage == "save") yield return CaptureScreen("skill-history");
                    yield return Click("Về bài học", true);
                    yield return Click("Nói", placement: true);
                    if (i == 0)
                    {
                        yield return Click("Nói qua micro", placement: true);
                        Assert.That(PlacementPage().Find("Bắt đầu thu"), Is.Not.Null);
                        CheckPracticeTextFits();
                        yield return Click("Quay lại", placement: true);
                    }
                    yield return Click("Xem bài mẫu", placement: true);
                    CheckPracticeTextFits();
                    Assert.That(PlacementPage().Find("Đã luyện"), Is.Null);
                    yield return Click("Về bài học", placement: true);
                    Assert.That(PlacementPage().Find("Nói").GetComponentInChildren<Text>().text, Is.EqualTo("Nói · Đã xem mẫu"));
                    yield return Click("Viết", placement: true);
                    InputField field = PlacementPage().Find("Bài viết").GetComponent<InputField>();
                    Assert.That(PlacementPage().Find("Xem bài mẫu").GetComponent<Button>().interactable, Is.False);
                    field.text = "My practice response for " + levels[i] + ".";
                    if (i == 0)
                    {
                        yield return Click("Nhắn tin", placement: true);
                        Assert.That(PlacementPage().Find("Bài viết").GetComponent<InputField>().text, Is.Empty);
                        Assert.That(PlacementPage().Find("Kiểm tra bài").GetComponent<Button>().interactable, Is.False);
                        yield return Click("Miêu tả", placement: true);
                        Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label =>
                            label.text.Contains("Write about a place you like")), Is.True);
                        yield return Click("Theo chủ đề", placement: true);
                    }
                    yield return Click("Về bài học", placement: true);
                    yield return Click("Viết", placement: true);
                    Assert.That(PlacementPage().Find("Bài viết").GetComponent<InputField>().text,
                        Is.EqualTo("My practice response for " + levels[i] + "."));
                    if (i == 5 && WindowsFoundationPlayer.Stage == "save")
                        yield return CaptureScreen("library-c2-writing-compact");
                    yield return Click("Xem bài mẫu", placement: true);
                    CheckPracticeTextFits();
                    yield return Click("Đã tự đối chiếu", placement: true);
                    Assert.That(PlayerPrefs.GetInt(keys[i]) & 15, Is.EqualTo(5));
                    if (i + 1 < levels.Length) Assert.That(PlayerPrefs.HasKey(keys[i + 1]), Is.False);
                    string practiceKey = keys[i] + ".practice";
                    Assert.That(PlayerPrefs.HasKey(practiceKey), Is.False);
                    yield return Click("Bài tiếp theo", placement: true);
                    yield return Click("Nghe", placement: true);
                    yield return CheckAudio("Nghe bài", "LibraryPractice" + levels[i]);
                    yield return Click("Xem lời thoại", placement: true);
                    CheckPracticeTextFits();
                    yield return Click("Tra cứu", placement: true);
                    yield return Click("Từ vựng", placement: true);
                    Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label =>
                        label.text.Contains(terms[i]) && label.text.Contains("/")), Is.True);
                    yield return Click("Từ tiếp", placement: true);
                    CheckPracticeTextFits();
                    Assert.That(PlacementPage().Find("Từ tiếp"), Is.Null);
                    if (i == 5 && WindowsFoundationPlayer.Stage == "save")
                        yield return CaptureScreen("library-c2-reference-compact");
                    yield return Click("Từ trước", placement: true);
                    yield return Click("Ngữ pháp", placement: true);
                    CheckPracticeTextFits();
                    yield return Click("Về bài đang luyện", placement: true);
                    Assert.That(PlacementPage().Find("Ẩn lời thoại"), Is.Not.Null);
                    yield return Click(nextListening[i], placement: true);
                    yield return Click("Về bài học", placement: true);
                    yield return Click("Đọc", placement: true);
                    CheckPracticeTextFits();
                    yield return Click(nextReading[i], placement: true);
                    yield return Click("Về bài học", placement: true);
                    yield return Click("Nói", placement: true);
                    CheckPracticeTextFits();
                    yield return Click("Xem bài mẫu", placement: true);
                    Assert.That(PlacementPage().Find("Đã luyện"), Is.Null);
                    yield return Click("Về bài học", placement: true);
                    Assert.That(PlacementPage().Find("Nói").GetComponentInChildren<Text>().text, Is.EqualTo("Nói · Đã xem mẫu"));
                    yield return Click("Viết", placement: true);
                    field = PlacementPage().Find("Bài viết").GetComponent<InputField>();
                    Assert.That(field.text, Is.Empty);
                    field.text = "New draft for " + levels[i] + ".";
                    yield return Click("Tra cứu", placement: true);
                    yield return Click("Về bài đang luyện", placement: true);
                    Assert.That(PlacementPage().Find("Bài viết").GetComponent<InputField>().text,
                        Is.EqualTo("New draft for " + levels[i] + "."));
                    yield return Click("Xem bài mẫu", placement: true);
                    yield return Click("Đã tự đối chiếu", placement: true);
                    Assert.That(PlayerPrefs.GetInt(practiceKey) & 15, Is.EqualTo(5));
                    Assert.That(PlayerPrefs.GetString(keys[i] + ".draft"), Is.EqualTo("My practice response for " + levels[i] + "."));
                    yield return Click("Bài trước", placement: true);
                    yield return Click("Chọn cấp", placement: true);
                }

                yield return Click("Về làng", placement: true);
                yield return WaitForScene("StarterVillage");
                yield return WalkToStudyStop("Mở sổ từ vựng", Vector2.right);
                yield return WaitForScene("Learning");
                Assert.That(PlacementPage().Find("library  ·  Thư viện"), Is.Not.Null);
                yield return Click("Về làng", placement: true);
                yield return WaitForScene("StarterVillage");
                yield return WalkToStudyStop("Vào thư viện", Vector2.left);
                yield return WaitForScene("Learning");
                yield return Click("C2", placement: true);
                Assert.That(PlacementPage().Find("Viết").GetComponentInChildren<Text>().text, Is.EqualTo("Viết · Đã xem mẫu"));
                yield return CheckAgeReview("Adult", "C2", "Influencing details versus choosing the site",
                    "Delivery delays can erode the response window");
                yield return Click("Luyện theo chặng", placement: true);
                yield return Click("Buổi học 4 kỹ năng", placement: true);
                CheckVisibleTextFits(PlacementPage());
                yield return Click("Về các chặng", placement: true);
                yield return Click("Về bài học", placement: true);
                yield return Click("Ôn nhanh", placement: true);
                CheckVisibleTextFits(PlacementPage());
                CheckIllustration("Minh họa tình huống", 0, 2, "PracticeAdult");
                yield return Click("Về bài học", placement: true);
                yield return Click("Chọn cấp", placement: true);
                yield return Click("B1", placement: true);
                yield return Click("Ôn nhanh", placement: true);
                CheckIllustration("Minh họa tình huống", 0, 0, "PracticeAdult");
                CheckVisibleTextFits(PlacementPage());
                if (WindowsFoundationPlayer.Stage == "save") yield return CaptureScreen("practice-printer");

                yield return OpenDrillForAge("1");
                Assert.That(PlacementPage().Find("Where is the bridge?"), Is.Not.Null);
                yield return Click("Về bài học", placement: true);
                yield return CheckAgeReview("Teen", "A1", "At five", "On Wednesday");
                yield return Click("Ôn nhanh", placement: true);
                yield return OpenDrillForAge("0");
                Assert.That(PlacementPage().Find("Can I borrow the watering can?"), Is.Not.Null);
                yield return Click("Gợi ý", placement: true);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label => label.text.Contains("Can I…?")), Is.True);
                yield return Click("I have a watering can.", placement: true);
                CheckVisibleTextFits(PlacementPage());
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label =>
                    label.text.Contains("đang có") && label.text.Contains("xin phép mượn")), Is.True);
                if (WindowsFoundationPlayer.Stage == "save")
                    yield return CaptureScreen("library-child-drill-review-compact");
                yield return Click("Câu tiếp", placement: true);
                yield return Click("I", placement: true);
                yield return Click("water", placement: true);
                yield return Click("Lùi một cụm", placement: true);
                yield return Click("can", placement: true);
                yield return Click("water", placement: true);
                yield return Click("the plants.", placement: true);
                yield return Click("Kiểm tra", placement: true);
                Assert.That(PlacementPage().Find("Đúng"), Is.Not.Null);
                yield return Click("Câu tiếp", placement: true);
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "on";
                yield return Click("Gợi ý", placement: true);
                Assert.That(PlacementPage().Find("Bài viết").GetComponent<InputField>().text, Is.EqualTo("on"));
                yield return Click("Kiểm tra", placement: true);
                Assert.That(PlacementPage().Find("Sửa câu trả lời"), Is.Not.Null);
                yield return Click("Làm lại", placement: true);
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = " IN ";
                yield return Click("Kiểm tra", placement: true);
                yield return Click("Câu tiếp", placement: true);
                CheckIllustration("Minh họa tình huống", 2, 2, "PracticeChild");
                if (WindowsFoundationPlayer.Stage == "save") yield return CaptureScreen("practice-flowers");
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "Các bông hoa nằm sát cổng.";
                yield return Click("Kiểm tra", placement: true);
                Assert.That(PlacementPage().Find("Bản dịch khớp mẫu"), Is.Not.Null);
                yield return Click("Làm lại", placement: true);
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "Hoa nở bên lối vào.";
                yield return Click("Kiểm tra", placement: true);
                Assert.That(PlacementPage().Find("Đối chiếu bản dịch"), Is.Not.Null);
                yield return Click("Câu tiếp", placement: true);
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "I can waters the plants.";
                yield return Click("Kiểm tra", placement: true);
                Assert.That(PlacementPage().Find("Chỗ cần sửa"), Is.Not.Null);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(t => t.text.Contains("<color=#A21E2B><b>waters</b></color>") && t.text.Contains("<color=#115B41><b>“can water”</b></color>")), Is.True);
                yield return CaptureScreen("writing-correction");
                yield return Click("Làm lại", placement: true);
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "I’m able to water the plants.";
                yield return Click("Kiểm tra", placement: true);
                Assert.That(PlacementPage().Find("Câu viết khớp mẫu"), Is.Not.Null);
                yield return Click("Câu tiếp", placement: true);
                yield return Click("Ôn câu cần xem lại", placement: true);
                Assert.That(PlacementPage().Find("Can I borrow the watering can?"), Is.Not.Null);
                yield return Click("Về bài học", placement: true);
                yield return CheckDailyReview();
                yield return CheckAgeReview("Child", "A1", "Under the chair", "Red");
                yield return Click("Chọn cấp", placement: true);
                yield return Click("B1", placement: true);
                yield return CheckAgeReview("Child", "B1", "The wind moved their paper", "Both light and watering may have mattered");
                yield return Click("Chọn cấp", placement: true);
                yield return Click("A1", placement: true);
                VerifyOpenAnswers();
                VerifyLibraryEvidence();
                yield return CompleteLibraryCourse();
            }
            finally
            {
                foreach (var schedule in schedules)
                {
                    if (string.IsNullOrEmpty(schedule.Value)) PlayerPrefs.DeleteKey(schedule.Key);
                    else PlayerPrefs.SetString(schedule.Key, schedule.Value);
                }
                foreach (string key in keys)
                {
                    if (masks[key] < 0) PlayerPrefs.DeleteKey(key);
                    else PlayerPrefs.SetInt(key, masks[key]);
                    if (drafts[key] == null) PlayerPrefs.DeleteKey(key + ".draft");
                    else PlayerPrefs.SetString(key + ".draft", drafts[key]);
                }
                PlayerPrefs.Save();
            }
        }

        private static void CheckIllustration(string name, int row, int column, string sheet = "LessonScenes")
        {
            var picture = PlacementPage().Find(name).GetComponent<RawImage>();
            Assert.That(picture.texture.name, Is.EqualTo(sheet));
            Assert.That(picture.raycastTarget, Is.False);
            if (name == "Minh họa tình huống")
            {
                var edge = picture.rectTransform;
                var prompt = PlacementPage().GetComponentsInChildren<Text>()
                    .First(t => t.fontSize == 23 && t.rectTransform.sizeDelta.x == 500).rectTransform;
                float gap = prompt.anchoredPosition.x + prompt.rect.xMin - edge.anchoredPosition.x - edge.rect.xMax;
                Assert.That(gap, Is.GreaterThanOrEqualTo(20f));
            }
            Assert.That(picture.uvRect.center.x, Is.EqualTo((column + .5f) / 3).Within(.001f));
            Assert.That(picture.uvRect.center.y, Is.EqualTo((row + .5f) / 3).Within(.001f));
        }

        private static IEnumerator OpenDrillForAge(string age)
        {
            PlayerPrefs.SetString(ProfileKey, age + ":0:2:2:2");
            yield return SceneManager.LoadSceneAsync("StarterVillage");
            yield return WaitForScene("StarterVillage");
            yield return WalkToStudyStop("Vào thư viện", Vector2.left);
            yield return WaitForScene("Learning");
            yield return Click("A1", placement: true);
            yield return Click("Ôn nhanh", placement: true);
            CheckIllustration("Minh họa tình huống", 2, 0, age == "1" ? "PracticeTeen" : "LessonScenes");
            if (age == "1" && WindowsFoundationPlayer.Stage == "save") yield return CaptureScreen("practice-bridge");
        }

        private static void VerifyOpenAnswers()
        {
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance;
            var type = System.Type.GetType("EnglishAdventure.Presentation.DrillItem, Assembly-CSharp", true);
            var matches = type.GetMethod("Matches", flags);
            var known = type.GetMethod("KnownError", flags);
            int count = 0;
            foreach (string resource in new[] { "LibraryDrills", "LibraryCourses" })
            {
                var bank = JsonUtility.FromJson(Resources.Load<TextAsset>(resource).text,
                    type.Assembly.GetType("EnglishAdventure.Presentation.DrillBank"));
                foreach (object set in (System.Array)bank.GetType().GetField("sets").GetValue(bank))
                {
                    var items = (System.Array)set.GetType().GetField("items").GetValue(set);
                    foreach (int index in resource == "LibraryDrills" ? new[] { 3, 4 } : new[] { 6 })
                    {
                        object item = items.GetValue(index);
                        var answers = (string[])type.GetField("accepted").GetValue(item);
                        Assert.That(answers.Length, Is.GreaterThanOrEqualTo(3));
                        foreach (string valid in answers)
                        {
                            Assert.That(matches.Invoke(item, new object[] { valid }), Is.True, valid);
                            Assert.That(known.Invoke(item, new object[] { valid }), Is.False, valid);
                        }
                        var contrast = type.GetField("contrast").GetValue(item);
                        var invalid = contrast.GetType().GetField("example").GetValue(contrast);
                        Assert.That(matches.Invoke(item, new[] { invalid }), Is.False, invalid.ToString());
                        Assert.That(known.Invoke(item, new[] { invalid }), Is.True);
                        count++;
                    }
                }
            }
            Assert.That(count, Is.EqualTo(54));
        }

        private static void VerifyLibraryEvidence()
        {
            const System.Reflection.BindingFlags flags =
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            var type = System.Type.GetType("EnglishAdventure.Presentation.LibraryLesson, Assembly-CSharp", true);
            object lesson = System.Activator.CreateInstance(type, true);
            type.GetField("level").SetValue(lesson, "QA-Evidence");
            const string key = "EnglishAdventure.Library.v1.QA-Evidence";
            var review = type.GetMethod("NoteReview", flags);
            var complete = type.GetProperty("Complete", flags);
            var ctor = review.GetParameters()[2].ParameterType.GetConstructors(flags).Single();
            object Skill(string name) => System.Enum.Parse(review.GetParameters()[0].ParameterType, name);
            void Submit(string name, string text, bool pass, bool assessed, string expected)
            {
                var result = ctor.Invoke(new object[] { "", "", text, pass, assessed });
                review.Invoke(lesson, new object[] { Skill(name), null, result });
                object[] args = { Skill(name), null, false };
                Assert.That(type.GetMethod("Status", flags).Invoke(lesson, args), Is.EqualTo(expected));
                Assert.That(args[2], Is.EqualTo(pass));
            }
            try
            {
                PlayerPrefs.SetInt(key, 15);
                Assert.That(complete.GetValue(lesson), Is.False);
                Submit("Speaking", "", false, false, "Lịch sử cũ");
                Submit("Speaking", "Hello", false, false, "Chưa chấm");
                Submit("Speaking", "I is here.", false, true, "Cần sửa");
                Submit("Speaking", "I am here.", true, true, "Đã đạt");
                Assert.That(complete.GetValue(lesson), Is.False);
                Submit("Writing", "I am here.", true, true, "Đã đạt");
                Assert.That(complete.GetValue(lesson), Is.True);
            }
            finally { PlayerPrefs.DeleteKey(key); }
        }

        private static IEnumerator CompleteLibraryCourse()
        {
            const string key = "EnglishAdventure.Library.Course.v1.Child.A1";
            int previous = PlayerPrefs.GetInt(key, -1);
            int previousFocus = PlayerPrefs.GetInt(key + ".focus", -1);
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.DeleteKey(key + ".focus");
            try
            {
                yield return Click("Luyện theo chặng", placement: true);
                Assert.That(PlacementPage().Find("Ôn câu đã lưu (0)").GetComponent<Button>().interactable, Is.False);
                yield return Click("Luyện tổng hợp", placement: true);
                CheckVisibleTextFits(PlacementPage());
                yield return Click("basket", placement: true);
                yield return Click("cạnh cổng", placement: true);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label => label.text.Contains("không khớp")), Is.True);
                yield return Click("cái giỏ", placement: true);
                yield return Click("seed", placement: true);
                yield return Click("hạt giống", placement: true);
                yield return Click("by the gate", placement: true);
                yield return Click("cạnh cổng", placement: true);
                Assert.That(PlacementPage().Find("Đã ghép đủ cặp"), Is.Not.Null);
                yield return Click("Câu tiếp", placement: true);
                CheckVisibleTextFits(PlacementPage());
                yield return CheckAudio("Nghe đoạn ghi âm", "CourseChildA1Listen");
                yield return Click("On the bench", placement: true);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label => label.text.Contains("yellow bag")), Is.True);
                yield return Click("Câu tiếp", placement: true);
                yield return Click("Yes, of course.", placement: true);
                yield return Click("Câu tiếp", placement: true);
                yield return Click("In the basket", placement: true);
                yield return Click("Câu tiếp", placement: true);
                yield return CheckAudio("Nghe đoạn ghi âm", "CourseChildA1Echo");
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "The big bag is on the bench.";
                yield return Click("Kiểm tra", placement: true);
                Assert.That(PlacementPage().Find("Thử lại câu này"), Is.Not.Null);
                yield return Click("Câu tiếp", placement: true);
                yield return Click("The seeds are in the basket.", placement: true);
                yield return Click("Câu tiếp", placement: true);
                yield return CheckAudio("Nghe câu mẫu", "CourseChildA1Echo");
                yield return Click("Nói qua micro", placement: true);
                Assert.That(PlacementPage().Find("Bắt đầu thu"), Is.Not.Null);
                yield return Click("Chưa thu âm", placement: true);
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "I have two seed.";
                yield return Click("Kiểm tra", placement: true);
                Assert.That(PlacementPage().Find("Chỗ cần sửa"), Is.Not.Null);
                yield return Click("Luyện lại", placement: true);
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "I have got two seeds.";
                yield return Click("Kiểm tra", placement: true);
                Assert.That(PlacementPage().Find("Đúng"), Is.Not.Null);
                yield return Click("Tổng kết", placement: true);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label => label.text.Contains("Còn 3 dạng")), Is.True);
                yield return Click("Về các chặng", placement: true);
                yield return Click("Về bài học", placement: true);
                yield return Click("Luyện theo chặng", placement: true);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label =>
                    label.text == "Đã khớp mẫu ở 5/8 dạng"), Is.True);
                if (WindowsFoundationPlayer.Stage == "save")
                    yield return CaptureScreen("library-course-compact");
                yield return Click("Ôn câu đã lưu (3)", placement: true);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label =>
                    label.text == "A1 · Ghép nghĩa · 1/3"), Is.True);
                yield return Click("Về các chặng", placement: true);
                yield return CompleteGuidedCourse(key);
            }
            finally
            {
                if (previous < 0) PlayerPrefs.DeleteKey(key);
                else PlayerPrefs.SetInt(key, previous);
                if (previousFocus < 0) PlayerPrefs.DeleteKey(key + ".focus");
                else PlayerPrefs.SetInt(key + ".focus", previousFocus);
                PlayerPrefs.Save();
            }
        }

        private static IEnumerator CheckSoundPractice(string folder)
        {
            var clips = new[] { "008130282-PLACE", "000750106-BUS", "F16_stress38_word1",
                "F16_stress38_word2", "F16_stress30_word1", "F16_stress30_word2",
                "ex3b1banana", "ex1b1lemon" };
            yield return Click("Luyện âm", true);
            for (int step = 0; step < clips.Length; step++)
            {
                CheckPracticeTextFits();
                var panel = PlacementPage();
                Assert.IsTrue(panel.GetComponentsInChildren<Text>().Any(t => t.text.Contains($"Luyện âm · {step+1}/8")));
                if (step == 2) yield return CaptureScreen("human-stress-prompt");
                var mic = panel.GetComponents<MonoBehaviour>().First(b => b.GetType().Name=="MicrophonePractice");
                var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
                // Inject after capture. Never start a Windows microphone in unattended tests.
                byte[] recording=File.ReadAllBytes(Path.Combine(folder,step==1 ? "holdout" : "pcm",clips[step]+".wav"));
                mic.GetType().GetField("wav",flags).SetValue(mic,recording);
                mic.GetType().GetMethod("SetButtons",flags).Invoke(mic,new object[]{false,true});
                yield return Click("Kiểm tra",true);
                CheckPracticeTextFits();
                Assert.IsTrue(PlacementPage().GetComponentsInChildren<Text>().Any(t=>t.text.Contains("không chấm nội dung")));
                if(step==2) yield return CaptureScreen("human-stress-feedback");
                if(step==6) yield return CaptureScreen("human-pitch-feedback");
                if(step==0) yield return Click("Thu lại",true);
                yield return Click("Mẫu tiếp",true);
            }
            yield return Click("Quay lại",true);
            Assert.IsNotNull(PlacementPage().Find("Luyện âm"));
            Debug.Log("Eight recorded sound exercises passed.");
        }

        private static IEnumerator CompleteGuidedCourse(string key)
        {
            yield return Click("Buổi học 4 kỹ năng", placement: true);
            CheckVisibleTextFits(PlacementPage());
            CheckIllustration("Bối cảnh buổi học", 2, 0);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label => label.text.Contains("Lend là cho mượn")), Is.True);
            if (WindowsFoundationPlayer.Stage == "save") yield return CaptureScreen("library-guided-compact");
            yield return Click("Bắt đầu buổi học", placement: true);
            yield return CheckAudio("Nghe đoạn ghi âm", "CourseChildA1Listen");
            yield return Click("On the bench", placement: true);
            yield return Click("Câu tiếp", placement: true);
            yield return Click("In the basket", placement: true);
            yield return Click("Câu tiếp", placement: true);
            yield return Click("Nói qua micro", placement: true);
            Assert.That(PlacementPage().Find("Bắt đầu thu"), Is.Not.Null);
            yield return Click("Chưa thu âm", placement: true);
            PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "...!";
            Assert.That(PlacementPage().Find("Đối chiếu bài viết").GetComponent<Button>().interactable, Is.False);
            PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "The bag is on the bench, and the basket is by the gate.";
            yield return Click("Đối chiếu bài viết", placement: true);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label => label.text.Contains("Túi ở trên ghế.")), Is.True);
            yield return Click("Tổng kết", placement: true);
            Assert.That(PlacementPage().Find("Viết · Có bài, chưa chấm"), Is.Not.Null);
            CheckVisibleTextFits(PlacementPage());
            yield return Click("Nói · Cần luyện thêm", placement: true);
            Assert.That(PlayerPrefs.GetInt(key + ".focus"), Is.EqualTo(2));
            yield return Click("Về các chặng", placement: true);
            yield return Click("Về bài học", placement: true);
            yield return Click("Luyện theo chặng", placement: true);
            yield return Click("Buổi học 4 kỹ năng", placement: true);
            yield return Click("Về các chặng", placement: true);
            yield return Click("Về bài học", placement: true);
            const string listen = "EnglishAdventure.SkillReview.v1.Child.A1.Listening";
            const string read = "EnglishAdventure.SkillReview.v1.Child.A1.Reading";
            int today = (System.DateTime.Today - new System.DateTime(2020, 1, 1)).Days;
            const string open = "EnglishAdventure.OpenReview.v1.Child.A1.";
            Assert.That(PlayerPrefs.HasKey(open + "3"), Is.False, "Unrecognised translations are not errors.");
            Assert.That(PlayerPrefs.GetString(open + "4"), Does.Contain($"\"day\":{today + 1}"));
            Assert.That(PlayerPrefs.GetString(open + "6"), Does.Contain($"\"day\":{today + 1}"));
            PlayerPrefs.SetString(open + "4", $"{{\"day\":{today}}}");
            yield return Click("Ôn hôm nay", placement: true);
            yield return Click("Ôn viết lại câu", placement: true);
            PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "I can water the plants.";
            yield return Click("Kiểm tra", placement: true);
            Assert.That(PlayerPrefs.GetString(open + "4"), Does.Contain($"\"day\":{today + 3}"));
            PlayerPrefs.SetString(open + "6", $"{{\"day\":{today}}}");
            yield return Click("Về lịch ôn", placement: true);
            yield return Click("Ôn dịch Việt–Anh", placement: true);
            yield return Click("Gợi ý", placement: true);
            yield return Click("Ẩn gợi ý", placement: true);
            PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "I have two seeds.";
            yield return Click("Kiểm tra", placement: true);
            Assert.That(PlayerPrefs.GetString(open + "6"), Does.Contain($"\"day\":{today + 1}"));
            PlayerPrefs.SetString(open + "4", $"{{\"day\":{today},\"streak\":1}}");
            yield return Click("Về lịch ôn", placement: true);
            yield return Click("Ôn viết lại câu", placement: true);
            PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "I'm able to water the plants.";
            yield return Click("Kiểm tra", placement: true);
            Assert.That(PlayerPrefs.GetString(open + "4"), Does.Contain($"\"day\":{today + 7}"));
            yield return Click("Về lịch ôn", placement: true);
            yield return Click("Về bài học", placement: true);
            yield return Click("Đọc", placement: true);
            yield return Click("At 10:00", placement: true);
            Assert.That(PlayerPrefs.GetString(read), Does.Contain($"\"day\":{today + 1}"));
            yield return Click("Về bài học", placement: true);
            Assert.That(PlayerPrefs.GetString(read), Does.Contain("\"rotation\":1"));
            PlayerPrefs.SetString(read, $"{{\"day\":{today},\"continuation\":true}}");
            PlayerPrefs.SetString(listen, $"{{\"day\":{today - 1},\"continuation\":true}}");
            yield return Click("Ôn hôm nay", placement: true);
            CheckVisibleTextFits(PlacementPage());
            if (WindowsFoundationPlayer.Stage == "save") yield return CaptureScreen("skill-review-compact");
            yield return Click("Ôn nghe", placement: true);
            yield return CheckAudio("Nghe bài", "LibraryPracticeA1");
            yield return Click("On the blue desk", placement: true);
            Assert.That(PlayerPrefs.GetString(listen), Does.Contain($"\"day\":{today + 3}"));
            yield return Click("Về lịch ôn", placement: true);
            yield return Click("Ôn đọc", placement: true);
            yield return Click("Two books", placement: true);
            Assert.That(PlayerPrefs.GetString(read), Does.Contain($"\"day\":{today + 1}"));
            PlayerPrefs.SetString(listen, $"{{\"day\":{today},\"streak\":1}}");
            yield return Click("Về lịch ôn", placement: true);
            yield return Click("Ôn nghe", placement: true);
            yield return CheckAudio("Nghe bài", "LibraryA1");
            yield return Click("Xem lời thoại", placement: true);
            yield return Click("Ẩn lời thoại", placement: true);
            yield return Click("On foot", placement: true);
            Assert.That(PlayerPrefs.GetString(listen), Does.Contain($"\"day\":{today + 1}"));
            PlayerPrefs.SetString(listen, $"{{\"day\":{today},\"streak\":1,\"continuation\":true}}");
            yield return Click("Về lịch ôn", placement: true);
            yield return Click("Ôn nghe", placement: true);
            yield return CheckAudio("Nghe bài", "LibraryPracticeA1");
            yield return Click("On the blue desk", placement: true);
            Assert.That(PlayerPrefs.GetString(listen), Does.Contain($"\"day\":{today + 7}"));
            yield return Click("Về lịch ôn", placement: true);
            yield return Click("Luyện nói", placement: true);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label => label.text == "A1 · Nói · 1/1"), Is.True);
        }

        private static IEnumerator CheckAgeReview(string age, string level, string heard, string read)
        {
            int today = (System.DateTime.Today - new System.DateTime(2020, 1, 1)).Days;
            foreach (bool listening in new[] { true, false })
            {
                string prefix = $"EnglishAdventure.SkillReview.v1.{age}.{level}.";
                string key = prefix + (listening ? "Listening" : "Reading");
                PlayerPrefs.DeleteKey(prefix + (listening ? "Reading" : "Listening"));
                PlayerPrefs.SetString(key, $"{{\"day\":{today},\"rotation\":1,\"continuation\":true}}");
                yield return Click("Ôn hôm nay", placement: true);
                yield return Click(listening ? "Ôn nghe" : "Ôn đọc", placement: true);
                CheckVisibleTextFits(PlacementPage());
                if (!listening)
                {
                    var options = PlacementPage().GetComponentsInChildren<Button>();
                    options[0].Select();
                    ExecuteEvents.Execute(options[0].gameObject, new AxisEventData(EventSystem.current)
                        { moveDir = MoveDirection.Down, moveVector = Vector2.down }, ExecuteEvents.moveHandler);
                    Assert.That(EventSystem.current.currentSelectedGameObject, Is.EqualTo(options[1].gameObject));
                    Assert.That(options[0].GetComponent<Shadow>().effectDistance.x, Is.Zero);
                    Assert.That(options[1].GetComponent<Shadow>().effectDistance.x, Is.LessThan(0));
                }
                if (listening) yield return CheckAudio("Nghe bài", "Review" + age + level);
                if (WindowsFoundationPlayer.Stage == "save" && !listening)
                    yield return CaptureScreen("review-" + age + level + "-reading");
                yield return Click(listening ? heard : read, placement: true);
                if (listening && level == "C2")
                {
                    Canvas.ForceUpdateCanvases();
                    var scroll = PlacementPage().GetComponentInChildren<ScrollRect>();
                    Assert.That(scroll.verticalScrollbar, Is.Not.Null);
                    if (WindowsFoundationPlayer.Stage == "save") yield return CaptureScreen("review-scroll");
                    scroll.verticalScrollbar.value = 0;
                    Canvas.ForceUpdateCanvases();
                    Assert.That(scroll.content.anchoredPosition.y, Is.GreaterThan(0));
                }
                Assert.That(PlayerPrefs.GetString(key), Does.Contain($"\"day\":{today + 3}"));
                Assert.That(PlayerPrefs.GetString(key), Does.Contain("\"rotation\":2"));
                yield return Click("Về lịch ôn", placement: true);
                yield return Click("Về bài học", placement: true);
                if (level == "B1" && listening)
                {
                    foreach (string clip in new[] { "LibraryPracticeB1", "LibraryB1", "ReviewChildB1" })
                    {
                        string pending = PlayerPrefs.GetString(key);
                        PlayerPrefs.SetString(key, pending.Replace($"\"day\":{today + 3}", $"\"day\":{today}")
                            .Replace($"\"day\":{today + 7}", $"\"day\":{today}"));
                        yield return Click("Ôn hôm nay", placement: true);
                        yield return Click("Ôn nghe", placement: true);
                        yield return CheckAudio("Nghe bài", clip);
                        if (clip != "ReviewChildB1")
                        {
                            string answer = clip == "LibraryPracticeB1" ? "Give two volunteers different jobs" :
                                "Admit visitors in timed groups";
                            yield return Click(answer, placement: true);
                        }
                        yield return Click("Về lịch ôn", placement: true);
                        yield return Click("Về bài học", placement: true);
                    }
                }
                PlayerPrefs.DeleteKey(key);
            }
        }

        private static IEnumerator CheckDailyReview()
        {
            const string key = "EnglishAdventure.DailyReview.v1.Child.A1";
            string saved = PlayerPrefs.GetString(key);
            var today = (System.DateTime.Today - new System.DateTime(2020, 1, 1)).Days;
            try
            {
                yield return Click("Ôn hôm nay", placement: true);
                if (!string.IsNullOrEmpty(saved) && saved.Contains($"\"day\":{today + 1}"))
                    Assert.That(PlacementPage().Find("Bắt đầu ôn"), Is.Null);
                yield return Click("Về bài học", placement: true);
                PlayerPrefs.SetString(key, $"{{\"day\":{today},\"stage\":0,\"variant\":0}}");
                yield return Click("Ôn hôm nay", placement: true);
                yield return Click("Bắt đầu ôn", placement: true);
                CheckVisibleTextFits(PlacementPage());
                yield return Click("in", placement: true);
                Assert.That(PlayerPrefs.GetString(key), Does.Contain($"\"day\":{today + 3}"));
                Assert.That(PlayerPrefs.GetString(key), Does.Contain("\"variant\":1"));
                yield return Click("Về lịch ôn", placement: true);
                Assert.That(PlacementPage().Find("Bắt đầu ôn"), Is.Null);
                yield return Click("Về bài học", placement: true);
            }
            finally
            {
                if (string.IsNullOrEmpty(saved)) PlayerPrefs.DeleteKey(key);
                else PlayerPrefs.SetString(key, saved);
                PlayerPrefs.Save();
            }
        }

        private static IEnumerator WalkToStudyStop(string action, Vector2 direction)
        {
            FoundationInput input = InstallTestInput(out _);
            Transform explorer = GameObject.Find("Explorer").transform;
            var button = GameObject.Find("Interface/Safe Area").transform.Find(action).GetComponent<Button>();
            Assert.That(button.gameObject.activeSelf, Is.False);
            float deadline = Time.realtimeSinceStartup + 10f;
            input.Movement = Vector2.up;
            while (explorer.position.y < .40f && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(explorer.position.y, Is.GreaterThanOrEqualTo(.40f), $"Approach to {action}: {explorer.position}");
            deadline = Time.realtimeSinceStartup + 10f;
            input.Movement = direction;
            while (!button.gameObject.activeSelf && Time.realtimeSinceStartup < deadline)
                yield return null;
            input.Movement = Vector2.zero;
            Assert.That(button.gameObject.activeSelf, Is.True, $"{action} from {explorer.position}");
            yield return Click(action);
        }

        private static void CheckPracticeTextFits() => CheckVisibleTextFits(PlacementPage());

        private static void CheckVisibleTextFits(Transform page)
        {
            Canvas.ForceUpdateCanvases();
            foreach (Text text in page.GetComponentsInChildren<Text>())
            {
                Assert.That(text.preferredHeight, Is.LessThanOrEqualTo(text.rectTransform.rect.height), text.text);
            }
        }

        [UnityTest]
        public IEnumerator PlacementUsesAgeGoalAndSelectedOrSuggestedLevel()
        {
            yield return SceneManager.LoadSceneAsync("Bootstrap");
            yield return WaitForScene("Bootstrap");
            yield return Click("Dưới 13 tuổi", placement: true);
            Assert.That(PlacementPage().Find("Công việc"), Is.Null);
            yield return Click("Du lịch", placement: true);
            yield return Click("Làm bài đánh giá", placement: true);
            yield return CheckAudio("Nghe đoạn ghi âm", "PlacementChildA11");
            yield return Click("In the green box", placement: true);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label => label.text.Contains("toy or game")), Is.True);
            yield return Click("Chưa thu âm", placement: true);
            yield return Click("On his bed", placement: true);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label => label.text.Contains("bring one thing")), Is.True);
            const string placementDraft = "Hi Jo, please bring your ball. We can play after school.";
            PlacementPage().Find("Bài viết").GetComponent<InputField>().text = placementDraft;
            SubmitPlacementWritingFeedback(placementDraft);
            yield return Click("Xem nhận xét", placement: true);
            yield return Click("Xem nhận xét viết", placement: true);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label =>
                label.text.Contains("Bổ sung nơi gặp")), Is.True);
            yield return Click("Sửa bài viết", placement: true);
            Assert.That(PlacementPage().Find("Bài viết").GetComponent<InputField>().text, Is.EqualTo(placementDraft));
            yield return Click("Chưa nộp bài", placement: true);
            yield return Click("Xem nhận xét", placement: true);
            yield return Click("Xem nhận xét nghe", placement: true);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label => label.text.Contains("Đáp án: In the green box")), Is.True);
            yield return Click("Về nhận xét", placement: true);
            yield return Click("Về kết quả", placement: true);
            for (int i = 0; i < 7; i++) yield return Click("Quay lại", placement: true);
            yield return Click("13–17 tuổi", placement: true);
            yield return Click("Học ở trường", placement: true);
            yield return Click("Làm bài đánh giá", placement: true);
            yield return CheckAudio("Nghe đoạn ghi âm", "PlacementTeenA11");
            yield return Click("Your school card", placement: true);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label => label.text.Contains("about a hobby")), Is.True);
            for (int i = 0; i < 4; i++) yield return Click("Quay lại", placement: true);
            yield return Click("Dưới 13 tuổi", placement: true);
            yield return Click("Du lịch", placement: true);
            PlayerPrefs.SetInt(PlacementFormKey + ".Child.C2", 1);
            yield return Click("C2", placement: true);
            Assert.That(PlacementPage().Find("Tới menu chính"), Is.Null);
            Assert.That(PlacementPage().Find("Chưa trả lời"), Is.Null);
            Assert.That(PlayerPrefs.HasKey(ProfileKey), Is.False);
            yield return CheckAudio("Nghe đoạn ghi âm", "PlacementChildC22");
            yield return Click("The views of children who stopped are missing.", placement: true);
            yield return Click("Chưa thu âm", placement: true);
            Assert.That(PlacementPage().Find("Chưa trả lời"), Is.Null);
            yield return Click("The children meant different things by the same word.", placement: true);
            yield return Click("Chưa nộp bài", placement: true);
            Assert.That(PlacementPage().Find("Chưa xác nhận cấp C2"), Is.Not.Null);
            Assert.That(PlacementPage().Find("Tới menu chính"), Is.Null);
            Assert.That(PlacementPage().Find("Thử đề C1"), Is.Not.Null);
            Assert.That(PlacementPage().Find("Thử đề A1"), Is.Not.Null);
            Assert.That(PlayerPrefs.HasKey(ProfileKey), Is.False);
            CheckPracticeTextFits();
            if (WindowsFoundationPlayer.Stage == "save") yield return CaptureScreen("placement-pending-c2");
            yield return Click("Xem nhận xét", placement: true);
            yield return Click("Về kết quả", placement: true);
            Assert.That(PlacementPage().Find("Tới menu chính"), Is.Null);
            for (int i = 0; i < 3; i++) yield return Click("Quay lại", placement: true);
            SubmitPlacementMark("MeetsTask");
            yield return Click("The children meant different things by the same word.", placement: true);
            SubmitPlacementMark("MeetsTask");
            Assert.That(PlacementPage().Find("Gợi ý bắt đầu ở C2"), Is.Not.Null);
            Assert.That(PlacementPage().Find("Đi tham quan bảo tàng"), Is.Not.Null);
            Assert.That(PlacementPage().Find("Thử cấp cao hơn"), Is.Null);
            CheckPracticeTextFits();
            if (WindowsFoundationPlayer.Stage == "save")
                yield return CaptureScreen("personalized-placement");
            yield return Click("Tới menu chính", placement: true);
            yield return WaitForScene("MainMenu");
            Assert.That(PlayerPrefs.GetString(ProfileKey), Is.EqualTo("0:2:2:2:2:5:1:5:3333"));
            yield return Click("Bắt đầu chơi");
            yield return WaitForScene("StarterVillage");
            CheckVillageObjective("Đến thư viện để vào bài");
            yield return WalkToStudyStop("Vào thư viện", Vector2.left);
            yield return WaitForScene("Learning");
            yield return Click("Bài của bạn", placement: true);
            Assert.That(PlacementPage().Find("C2 · Đi tham quan bảo tàng"), Is.Not.Null);
            yield return Click("Nói", placement: true);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label =>
                label.text.Contains("museum visit with your family") && label.text.Contains("group organiser")), Is.True);
            CheckPracticeTextFits();
            if (WindowsFoundationPlayer.Stage == "save")
                yield return CaptureScreen("personalized-speaking");
            yield return Click("Về bài học", placement: true);
            yield return Click("Viết", placement: true);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label =>
                label.text.Contains("museum visit with your family") && label.text.Contains("Write two recommendations")), Is.True);
            CheckPracticeTextFits();
            if (WindowsFoundationPlayer.Stage == "save")
                yield return CaptureScreen("personalized-writing");
            yield return Click("Về bài học", placement: true);
            yield return Click("Chọn cấp", placement: true);
            yield return Click("Về làng", placement: true);
            yield return WaitForScene("StarterVillage");
            yield return Click("Về menu");
            yield return WaitForScene("MainMenu");
            var retakeMenu = SceneManager.GetActiveScene().handle;
            yield return Click("Đánh giá lại");
            yield return Click("Từ 18 tuổi", placement: true);
            yield return Click("Công việc", placement: true);
            PlayerPrefs.SetInt(PlacementFormKey, 1);
            yield return Click("Làm bài đánh giá", placement: true);
            yield return CheckAudio("Nghe đoạn ghi âm", "PlacementA12");
            yield return Click("On the chair", placement: true);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Select(label => label.text), Does.Contain("A1 · Nói (2/4)"));
            SubmitPlacementMark("MeetsTask");
            yield return Click("One piece", placement: true);
            SubmitPlacementMark("MeetsTask");
            string[] bands = { "A2", "B1", "B2", "C1", "C2" };
            string[] listening = { "The lake", "The drums made the words difficult to hear.",
                "Live opportunities for discussion", "Between obtaining instructions and understanding them",
                "Readers may mistake gaps in the data for real absences." };
            string[] reading = { "She wanted to ride home in daylight.", "Care for their children",
                "Keep the reform and address a local problem.", "People unable to plan at short notice still face a barrier.",
                "Applicants still bear a burden controlled by the museum." };
            for (int i = 0; i < bands.Length; i++)
            {
                string band = bands[i];
                yield return Click("Thử cấp cao hơn", placement: true);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Select(label => label.text), Does.Contain(band + " · Nghe (1/4)"));
                yield return CheckAudio("Nghe đoạn ghi âm", "Placement" + band + "2");
                yield return Click(listening[i], placement: true);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Select(label => label.text), Does.Contain(band + " · Nói (2/4)"));
                if (i == bands.Length - 1) yield return Click("Chưa thu âm", placement: true);
                else SubmitPlacementMark("MeetsTask");
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Select(label => label.text), Does.Contain(band + " · Đọc (3/4)"));
                yield return Click(reading[i], placement: true);
                Assert.That(PlacementPage().Find("Nộp bài viết").GetComponent<Button>().interactable, Is.False);
                if (i == bands.Length - 1) yield return Click("Chưa nộp bài", placement: true);
                else SubmitPlacementMark("MeetsTask");
            }
            Assert.That(PlacementPage().Find("Gợi ý bắt đầu ở C1"), Is.Not.Null);
            Assert.That(PlacementPage().Find("Kết quả bài C2"), Is.Not.Null);
            Assert.That(PlacementPage().Find("Nói · Chưa đánh giá"), Is.Not.Null);
            Assert.That(PlacementPage().Find("Viết · Chưa đánh giá"), Is.Not.Null);
            Assert.That(PlacementPage().Find("Thử cấp cao hơn"), Is.Null);
            yield return Click("Tới menu chính", placement: true);
            yield return WaitForSceneChange("MainMenu", retakeMenu);
            Assert.That(PlayerPrefs.GetString(ProfileKey), Is.EqualTo("2:3:0:0:2:4:1:5:3131"));
        }

        private static void SubmitPlacementMark(string value)
        {
            object onboarding = GetPlacementController();
            var submit = onboarding.GetType().GetMethod("Submit", System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);
            submit.Invoke(onboarding, new[] { System.Enum.Parse(submit.GetParameters()[0].ParameterType, value) });
        }

        private static void SubmitPlacementWritingFeedback(string draft)
        {
            const System.Reflection.BindingFlags fields =
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            object onboarding = GetPlacementController();
            var submit = onboarding.GetType().GetMethod("SubmitReview", fields);
            var result = submit.GetParameters()[0].ParameterType.GetConstructors(fields).Single()
                .Invoke(new object[] { "Nhận xét bài viết", "Bổ sung nơi gặp.", draft, false, true });
            submit.Invoke(onboarding, new[] { result });
        }

        private static object GetPlacementController()
        {
            var entryType = System.Type.GetType("EnglishAdventure.Bootstrap.SceneEntry, Assembly-CSharp", true);
            var entry = Object.FindAnyObjectByType(entryType);
            return entryType.GetField("onboarding", System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance).GetValue(entry);
        }

        [UnityTest]
        public IEnumerator MiraBreakfastContinuesFromPreA1AndReviewsANewSentence()
        {
            const string unitKey = "EnglishAdventure.Unit.mira-breakfast.1";
            bool hadUnit = PlayerPrefs.HasKey(unitKey);
            string previousUnit = PlayerPrefs.GetString(unitKey);
            PlayerPrefs.DeleteKey(unitKey);
            try
            {
                yield return SceneManager.LoadSceneAsync("Bootstrap");
                yield return WaitForScene("Bootstrap");
                yield return Click("13–17 tuổi", true);
                yield return Click("Học ở trường", true);
                yield return Click("Pre-A1", true);
                Assert.That(PlacementPage().Find("Tới menu chính"), Is.Null);
                yield return CheckAudio("Nghe đoạn ghi âm", "PlacementTeenA11");
                yield return Click("Your school card", true);
                yield return Click("Chưa thu âm", true);
                yield return Click("Thursday at four", true);
                yield return Click("Chưa nộp bài", true);
                Assert.That(PlacementPage().Find("Tạm bắt đầu ở Pre-A1"), Is.Not.Null);
                Assert.That(PlacementPage().Find("Thử cấp cao hơn"), Is.Null);
                Assert.That(PlayerPrefs.HasKey(ProfileKey), Is.False);
                yield return Click("Tới menu chính", true);
                yield return WaitForScene("MainMenu");
                StringAssert.EndsWith(":pre-a1", PlayerPrefs.GetString(ProfileKey));
                yield return Click("Bắt đầu chơi");
                yield return WaitForScene("StarterVillage");
                yield return WalkToMira();
                yield return Click("Gặp Mira");
                yield return WaitForScene("Learning");
                yield return CheckAudio("Nghe câu mẫu", "MiraBreakfastWord");
                yield return Click("Tiếp tục", true);
                yield return CheckAudio("Nghe câu mẫu", "MiraBreakfastListen");
                yield return Click("Uống", true);
                Assert.That(PlayerPrefs.GetString(unitKey), Is.EqualTo("1:0"));
                yield return Click("Quay lại bài", true);
                yield return Click("Về làng", true);
                yield return WaitForScene("StarterVillage");
                yield return WalkToMira();
                yield return Click("Gặp Mira");
                yield return WaitForScene("Learning");
                yield return CheckAudio("Nghe câu mẫu", "MiraBreakfastListen");
                yield return Click("Ăn", true);
                yield return Click("Tiếp tục", true);
                yield return Click("eats", true);
                yield return Click("Tiếp tục", true);
                yield return CheckAudio("Nghe câu mẫu", "MiraBreakfastAsk");
                yield return Click("Nói qua micro", true);
                Assert.That(PlacementPage().Find("Bắt đầu thu"), Is.Not.Null);
                yield return Click("Quay lại", true);
                yield return Click("Đã tự luyện", true);
                yield return Click("Tiếp tục", true);
                yield return Click("Mira eats bread.", true);
                yield return Click("Tiếp tục", true);
                yield return CheckAudio("Nghe câu mẫu", "MiraBreakfastCheck");
                yield return Click("Trứng", true);
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "For breakfast, she eats bread.";
                yield return Click("Nộp câu", true);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Select(label => label.text),
                    Does.Contain("Kiểm tra: 2/2 câu đúng"));
                if (WindowsFoundationPlayer.Stage == "save")
                    yield return CaptureScreen("mira-breakfast-result");
                yield return Click("Xem đáp án", true);
                yield return Click("Về kết quả", true);
                yield return Click("Ôn một câu", true);
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "They eats eggs for breakfast.";
                yield return Click("Nộp câu", true);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label =>
                    label.text.Contains("They đi với động từ nguyên mẫu eat.")), Is.True);
                yield return Click("Quay lại bài", true);
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "They eat eggs for breakfast.";
                yield return Click("Nộp câu", true);
                yield return Click("Về kết quả", true);
                Assert.That(PlayerPrefs.GetString(unitKey), Is.EqualTo("8:2"));
                yield return Click("Học tiếp A1", true);
                Assert.That(GameObject.Find("Interface/Safe Area/Bắt đầu bài học"), Is.Not.Null);
            }
            finally
            {
                if (hadUnit) PlayerPrefs.SetString(unitKey, previousUnit);
                else PlayerPrefs.DeleteKey(unitKey);
                PlayerPrefs.Save();
            }
        }

        [UnityTest]
        public IEnumerator ExplorerWalksWithDistinctFramesAndUsesGardenPractice()
        {
            PlayerPrefs.SetString(ProfileKey, "1:0:0:0:0:1:0");
            yield return SceneManager.LoadSceneAsync("StarterVillage");
            yield return WaitForScene("StarterVillage");
            var plaza = SceneManager.GetActiveScene().handle;
            yield return MoveToGardenAction("Ra vườn học", Vector2.down);
            yield return WaitForSceneChange("StarterVillage", plaza);
            var garden = SceneManager.GetActiveScene().handle;
            Assert.That(GameObject.Find("Village Map").GetComponent<SpriteRenderer>().sprite.texture.name,
                Is.EqualTo("VillageGarden2D"));
            if (WindowsFoundationPlayer.Stage == "save")
                yield return CaptureScreen("study-garden", "Village Camera");

            FoundationInput input = InstallTestInput(out _);
            var explorer = GameObject.Find("Explorer").transform;
            var figure = explorer.Find("Sprite").GetComponent<SpriteRenderer>();
            input.Movement = Vector2.down;
            var frontFrames = new HashSet<Rect>();
            float deadline = Time.realtimeSinceStartup + 6f;
            while (explorer.position.y > -1.60f && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
                if (figure.sprite.texture.name == "ExplorerWalk") frontFrames.Add(figure.sprite.rect);
            }
            Assert.That(frontFrames.Count, Is.EqualTo(4));
            if (WindowsFoundationPlayer.Stage == "save")
                yield return CaptureScreen("explorer-walking", "Village Camera");
            input.Movement = Vector2.zero;
            yield return null;
            yield return null;
            Assert.That(figure.sprite.texture.name, Is.EqualTo("Explorer2D"));
            Assert.That(figure.sprite.rect.x, Is.EqualTo(0f));
            yield return MoveToGardenAction("Luyện nói", Vector2.left);
            yield return WaitForScene("Learning");
            Assert.That(PlacementPage().Find("A2 · Nói"), Is.Not.Null);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label =>
                label.text.Contains("meet a friend after school")), Is.True);
            yield return Click("Về bài học", placement: true);
            yield return Click("Chọn cấp", placement: true);
            yield return Click("Về làng", placement: true);
            yield return WaitForSceneChange("StarterVillage", garden);
            garden = SceneManager.GetActiveScene().handle;
            input = InstallTestInput(out _);
            explorer = GameObject.Find("Explorer").transform;
            input.Movement = Vector2.down;
            deadline = Time.realtimeSinceStartup + 6f;
            while (explorer.position.y > -1.60f && Time.realtimeSinceStartup < deadline)
                yield return null;
            input.Movement = Vector2.zero;
            yield return MoveToGardenAction("Luyện viết", Vector2.right);
            yield return WaitForScene("Learning");
            Assert.That(PlacementPage().Find("A2 · Viết"), Is.Not.Null);
            Assert.That(PlacementPage().Find("Bài viết"), Is.Not.Null);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label =>
                label.text.Contains("Write to the other person")), Is.True);
            yield return Click("Về bài học", placement: true);
            yield return Click("Chọn cấp", placement: true);
            yield return Click("Về làng", placement: true);
            yield return WaitForSceneChange("StarterVillage", garden);
            garden = SceneManager.GetActiveScene().handle;
            yield return MoveToGardenAction("Về quảng trường", Vector2.up, checkRear: true);
            yield return WaitForSceneChange("StarterVillage", garden);
            Assert.That(GameObject.Find("Mira"), Is.Not.Null);
        }

        private static IEnumerator MoveToGardenAction(string label, Vector2 direction, bool checkRear = false)
        {
            FoundationInput input = InstallTestInput(out _);
            Button button = GameObject.Find("Interface/Safe Area").transform.Find(label).GetComponent<Button>();
            var figure = GameObject.Find("Explorer").transform.Find("Sprite").GetComponent<SpriteRenderer>();
            input.Movement = direction;
            float deadline = Time.realtimeSinceStartup + 7f;
            bool sawRear = false;
            while (!button.gameObject.activeSelf && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
                if (figure.sprite.texture.name == "ExplorerWalk" && figure.sprite.rect.y == 0f) sawRear = true;
            }
            input.Movement = Vector2.zero;
            Assert.That(button.gameObject.activeSelf, Is.True, label);
            if (checkRear) Assert.That(sawRear, Is.True);
            yield return Click(label);
        }

        [UnityTest]
        public IEnumerator AdventureOpensThreeRegionsAndKeepsWardProgressAfterRetreat()
        {
            int player = WindowsFoundationPlayer.Stage switch { "resume" => 1, "completed" => 2, _ => 0 };
            string prefix = player == 0 ? "" : $"Learner{player}.";
            string profile = prefix + ProfileKey;
            string prior = PlayerPrefs.GetString(profile);
            PlayerPrefs.SetInt(ActiveLearnerKey, player);
            string[] keys = { "EnglishAdventure.Adventure.v1.Forest.A1", "EnglishAdventure.Adventure.v1.Dungeon.A1",
                "EnglishAdventure.Adventure.v1.Battlefield.A1" };
            keys = keys.Select(k => prefix + k).ToArray();
            var previous = keys.ToDictionary(key => key, key => PlayerPrefs.GetInt(key, -1));
            foreach (string key in keys)
                PlayerPrefs.DeleteKey(key);
            string duel = prefix + "EnglishAdventure.Duel.v1.Teen.A1";
            string scheduleKey = prefix + "EnglishAdventure.SkillReview.v1.Teen.A1.Listening";
            string savedSchedule = PlayerPrefs.GetString(scheduleKey);
            PlayerPrefs.DeleteKey(scheduleKey);
            string mainTurn = keys[2] + ".turn";
            string practiceTurn = duel + ".turn";
            string rewards = prefix + "EnglishAdventure.Guardian.v1.A1.";
            string[] turns = { mainTurn, practiceTurn };
            var badges = new[] { "Forest", "Dungeon", "Battlefield" }
                .SelectMany(area => new[] { rewards + area, prefix + "EnglishAdventure.GuardianPractice.v1.A1." + area })
                .ToDictionary(key => key, key => PlayerPrefs.GetInt(key, -1));
            foreach (string key in badges.Keys) PlayerPrefs.DeleteKey(key);
            var originals = turns.ToDictionary(k => k, k => PlayerPrefs.GetString(k));
            foreach (string k in turns) PlayerPrefs.DeleteKey(k);
            PlayerPrefs.SetString(mainTurn, "{\"version\":1,\"life\":99}");
            int savedDuel = PlayerPrefs.GetInt(duel, -1);
            PlayerPrefs.DeleteKey(duel);
            string daily = prefix + "EnglishAdventure.DailyReview.v1.Teen.A1";
            string previousDaily = PlayerPrefs.GetString(daily);
            try
            {
                PlayerPrefs.SetString(profile, "1:0:0:0:0:0:0");
                PlayerPrefs.SetString(daily, "{\"day\":5000,\"stage\":1,\"variant\":1}");
                yield return SceneManager.LoadSceneAsync("StarterVillage");
                yield return WaitForScene("StarterVillage");
                var before = SceneManager.GetActiveScene().handle;
                yield return MoveToGardenAction("Ra vườn học", Vector2.down);
                yield return WaitForSceneChange("StarterVillage", before);
                yield return EnterAdventureFromGarden();
                yield return Click("Chỉ dẫn của Mira");
                yield return WaitForForest(() => GameObject.Find("Placement"), "Đi tới chỗ Mira gửi chỉ dẫn");
                yield return Click("Meet by the wooden bridge at three.", placement: true);
                yield return Click("Đi theo chỉ dẫn", placement: true);
                yield return WaitForForest(() => PlayerPrefs.GetString(daily).Contains("\"forest\":true"), "Đi tới cầu gỗ");
                yield return Click("Tiếp tục đi", placement: true);
                Assert.That(GameObject.Find("Chỉ dẫn của Mira"), Is.Null);

                if (WindowsFoundationPlayer.Stage == "save")
                {
                    yield return ResizeToCompactWindow();
                    yield return CaptureScreen("adventure-forest", "Village Camera");
                }
                Assert.That(GameObject.Find("Hầm ngục"), Is.Null);
                Assert.That(DungeonBarrier("Forest Gate").enabled, Is.True);
                Transform safeArea = GameObject.Find("Interface/Safe Area").transform;
                var paths = GameObject.Find("Adventure trail").GetComponents<PolygonCollider2D>();
                Assert.That(paths.Any(path => path.OverlapPoint(AdventureMapPoint(new Vector2(.50f, .56f)))), Is.False);
                var clue = safeArea.Find("Forest directions");
                yield return Click("Biển chỉ đường");
                yield return WaitForForest(() => clue.gameObject.activeSelf, "Bấm biển chỉ đường");
                Assert.That(clue.GetComponentsInChildren<Text>().Select(label => label.text),
                    Does.Contain("Find the stone arch. Walk under it."));
                yield return Click("Forest directions/Bản dịch");
                Assert.That(clue.GetComponentsInChildren<Text>().Select(label => label.text),
                    Does.Contain("Hãy tìm vòm đá và đi qua bên dưới."));
                CheckVisibleTextFits(clue);
                yield return Click("Forest directions/Bản dịch");
                if (WindowsFoundationPlayer.Stage == "save")
                    yield return CaptureScreen("adventure-forest-directions", "Village Camera");
                yield return Click("Cầu gỗ");
                yield return WaitForForest(() => clue.GetComponentsInChildren<Text>().Any(label =>
                    label.text == "Tìm công trình làm bằng đá."), "Đi tới cầu gỗ và thử lối");
                Assert.That(PlayerPrefs.GetInt(keys[0]), Is.Zero);
                Assert.That(clue.GetComponentsInChildren<Text>().Select(label => label.text),
                    Does.Contain("Tìm công trình làm bằng đá."));
                Assert.That(safeArea.Find("Thách đấu").gameObject.activeSelf, Is.False);
                yield return Click("Vòm đá");
                yield return WaitForForest(() => PlayerPrefs.GetInt(keys[0]) == 1, "Đi tới vòm đá và lưu dấu đường");
                Assert.That(PlayerPrefs.GetInt(keys[0]), Is.EqualTo(1));
                Assert.That(safeArea.Find("Forest trail found").gameObject.activeSelf, Is.True);
                var forest = SceneManager.GetActiveScene().handle;
                yield return Click("Về vườn");
                yield return WaitForSceneChange("StarterVillage", forest);
                yield return EnterAdventureFromGarden();
                Assert.That(GameObject.Find("Biển chỉ đường"), Is.Null);
                Assert.That(GameObject.Find("Quái Rêu"), Is.Not.Null);
                yield return WalkAdventureMap(new Vector2(.491f, .78f));
                yield return WalkForestToArch();
                yield return WalkAdventureMap(new Vector2(.239f, .345f), new Vector2(.27f, .28f),
                    new Vector2(.31f, .264f), new Vector2(.39f, .248f));
                yield return ApproachAdventureAction("Thách đấu", Vector2.right, keyboard: true);
                CheckAdventureWard("Quái Rêu · Dấu đường");
                yield return Click("Bản dịch", placement: true);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label =>
                    label.text == "Đi qua vòm đá. Hãy tìm hai trụ đá cạnh cổng."), Is.True);
                yield return Click("A wooden bridge", placement: true);
                Assert.That(PlayerPrefs.GetInt(keys[0]), Is.EqualTo(1));
                Assert.That(PlacementPage().Find("Chưa đúng"), Is.Not.Null);
                yield return Click("Rút lui", placement: true);
                yield return Click("Quái Rêu");
                yield return WaitForForest(() => GameObject.Find("Placement") != null, "Bấm Quái Rêu để gặp lại");
                yield return Click("Two stone pillars", placement: true);
                Assert.That(PlacementPage().Find("Đã mở đường tới Hầm ngục"), Is.Not.Null);
                yield return Click("Tiếp tục đi", placement: true);
                Assert.That(GameObject.Find("Adventure monster"), Is.Null);
                Assert.That(DungeonBarrier("Forest Gate").enabled, Is.False);
                yield return Click("Nhiệm vụ");
                yield return Click("I like my hat.", placement: true);
                Assert.That(PlayerPrefs.GetInt(rewards + "Forest"), Is.Zero);
                yield return Click("Thử lại", placement: true);
                yield return Click("I'll look for it.", placement: true);
                yield return Click("Để sau", placement: true);
                Assert.That(PlayerPrefs.GetInt(rewards + "Forest"), Is.EqualTo(1));
                yield return Click("Nhiệm vụ");
                CheckPracticeTextFits();
                if (WindowsFoundationPlayer.Stage == "save") yield return CaptureScreen("guardian-forest", "Village Camera");
                yield return Click("Look under the tree.", placement: true);
                CheckAdventureWard("Nhận huy hiệu · Lá Rừng");
                CheckAdventureWard("Đá Vọng Âm · Chưa có");
                CheckVisibleTextFits(PlacementPage());
                yield return Click("Xem lời thoại", placement: true);
                CheckAdventureWard("Lời thoại · A1");
                yield return Click("Về bộ huy hiệu", placement: true);
                yield return Click("Quay lại", placement: true);
                yield return Click("Nhiệm vụ");
                CheckAdventureWard("Huy hiệu · Lá Rừng");
                yield return Click("Quay lại", placement: true);
                Assert.That(PlayerPrefs.GetInt(rewards + "Forest"), Is.EqualTo(2));
                before = SceneManager.GetActiveScene().handle;
                yield return Click("Hầm ngục");
                yield return WaitForSceneChange("StarterVillage", before);
                CheckAdventureMap("AdventureDungeonPassages");
                if (WindowsFoundationPlayer.Stage == "save")
                    yield return CaptureScreen("adventure-dungeon", "Village Camera");
                yield return WalkAdventureMap(new Vector2(.5f, .866f));
                yield return CheckAudio("Nghe chỉ dẫn", "DungeonPassageA1", placement: false);
                if (WindowsFoundationPlayer.Stage == "save")
                    yield return CaptureScreen("adventure-dungeon-directions", "Village Camera");
                yield return WalkAdventureMap(new Vector2(.501f, .622f));
                yield return Click("Thử mở cửa");
                Assert.That(PlayerPrefs.GetInt(keys[1]), Is.Zero);
                Assert.That(DungeonBarrier("Flame Door").enabled, Is.True);
                yield return WalkAdventureMap(new Vector2(.501f, .709f), new Vector2(.224f, .708f), new Vector2(.224f, .619f));
                yield return Click("Thử mở cửa");
                Assert.That(PlayerPrefs.GetInt(keys[1]), Is.EqualTo(1));
                Assert.That(DungeonBarrier("Crystal Door").enabled, Is.False);
                Assert.That(DungeonBarrier("Flame Door").enabled, Is.True);
                Assert.That(DungeonBarrier("Pillar Door").enabled, Is.True);
                yield return WalkAdventureMap(new Vector2(.224f, .48f), new Vector2(.224f, .270f), new Vector2(.36f, .270f));
                yield return ApproachAdventureAction("Mở cổng đá", Vector2.right);
                Assert.That(DungeonBarrier("Rune Gate").enabled, Is.True);
                yield return Click("Moon", placement: true);
                Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label => label.text == "Nghe mật lệnh để biết thứ tự."),
                    Is.True);
                yield return CheckAudio("Nghe mật lệnh", "DungeonSealA1");
                if (WindowsFoundationPlayer.Stage == "save")
                    yield return CaptureScreen("adventure-dungeon-seal", "Village Camera");
                yield return Click("Star", placement: true);
                yield return Click("Moon", placement: true);
                Assert.That(PlayerPrefs.GetInt(keys[1]), Is.EqualTo(1));
                Assert.That(DungeonBarrier("Rune Gate").enabled, Is.True);
                yield return Click("Moon", placement: true);
                yield return Click("Star", placement: true);
                Assert.That(PlacementPage().Find("Cổng đá đã mở"), Is.Not.Null);
                yield return Click("Tiếp tục đi", placement: true);
                yield return Click("Nhiệm vụ");
                yield return Click("Here is a lamp.", placement: true);
                yield return Click("Beside the door.", placement: true);
                CheckAdventureWard("Nhận huy hiệu · Đá Vọng Âm");
                yield return Click("Quay lại", placement: true);
                before = SceneManager.GetActiveScene().handle;
                yield return WalkAdventureMap(new Vector2(.501f, .269f), new Vector2(.501f, .141f));
                yield return Click("Ra chiến trường");
                yield return WaitForSceneChange("StarterVillage", before);
                CheckAdventureMap("AdventureBattlefield");
                yield return Click("Nhiệm vụ");
                Assert.That(PlayerPrefs.GetInt(rewards + "Battlefield"), Is.Zero);
                yield return Click("Quay lại", placement: true);
                if (WindowsFoundationPlayer.Stage == "save")
                    yield return CaptureScreen("adventure-battlefield", "Village Camera");
                yield return ApproachAdventureAction("Thách đấu");
                CheckAdventureWard("Giáp Cổ · Khiên 1/2");
                if (WindowsFoundationPlayer.Stage == "save")
                    yield return CaptureScreen("adventure-ward", "Village Camera");
                CheckPracticeTextFits();
                Assert.That(PlayerPrefs.HasKey(mainTurn), Is.False);
                yield return Click("Đỡ đòn · 1", placement: true);
                yield return Click("Rút lui", placement: true);
                yield return ApproachAdventureAction("Thách đấu");
                CheckAdventureWard("Đang đỡ đòn");
                yield return Click("On the line", placement: true);
                CheckAdventureWard("Đã đỡ đòn");
                CheckAdventureWard("Máu 3/3");
                yield return Click("Thử lại", placement: true);
                Assert.That(PlacementPage().Find("Đỡ đòn · 1"), Is.Null);
                for (int health = 2; health >= 0; health--)
                {
                    yield return Click("In front of the line", placement: true);
                    CheckAdventureWard($"Máu {health}/3");
                    Assert.That(PlayerPrefs.GetInt(keys[2]), Is.Zero);
                    if (health != 1)
                    {
                        yield return Click("Rút lui", placement: true);
                        yield return ApproachAdventureAction("Thách đấu");
                        if (health == 0) CheckAdventureWard("Hết máu");
                        else
                        {
                            CheckAdventureWard("Máu 2/3");
                            CheckAdventureWard("Đã dùng đỡ đòn");
                            continue;
                        }
                    }
                    yield return Click(health == 0 ? "Đấu lại" : "Thử lại", placement: true);
                }
                CheckAdventureWard("Máu 3/3");
                yield return Click("Behind the line", placement: true);
                CheckAdventureWard("Khiên 1/2");
                yield return new WaitForSecondsRealtime(.75f);
                yield return Click("Rút lui", placement: true);
                yield return ApproachAdventureAction("Thách đấu");
                CheckAdventureWard("Giáp Cổ · Khiên 2/2");
                yield return Click("On the left", placement: true);
                Assert.That(PlayerPrefs.HasKey(mainTurn), Is.False);
                Assert.That(PlacementPage().Find("Chiến thắng"), Is.Not.Null);
                yield return Click("Tiếp tục đi", placement: true);
                yield return Click("Nhiệm vụ");
                yield return Click("Yes, I can.", placement: true);
                yield return Click("The blue tent.", placement: true);
                CheckAdventureWard("Nhận huy hiệu · Khiên Cổ");
                if (WindowsFoundationPlayer.Stage == "save") yield return CaptureScreen("guardian-reward", "Village Camera");
                yield return Click("Quay lại", placement: true);
                yield return Click("Đấu luyện");
                Assert.That(PlacementPage().Find("At five").GetComponent<Button>().interactable, Is.False);
                yield return CheckAudio("Nghe đoạn ghi âm", "ReviewTeenA1");
                yield return Click("At six", placement: true);
                CheckAdventureWard("Máu 2/3");
                Assert.That(PlayerPrefs.GetString(scheduleKey), Does.Contain("\"rotation\":2"));
                yield return Click("Thử lại", placement: true);
                yield return CheckAudio("Nghe đoạn ghi âm", "ReviewTeenA1");
                yield return Click("At five", placement: true);
                yield return Click("Rút lui", placement: true);
                yield return Click("Đấu luyện");
                CheckAdventureWard("Đấu luyện · A1 · Đọc");
                CheckAdventureWard("Máu 2/3");
                CheckAdventureWard("Khiên 1/2");
                if (WindowsFoundationPlayer.Stage == "save") yield return CaptureScreen("duel-resume", "Village Camera");
                yield return Click("Hồi 1 máu · 3", placement: true);
                CheckAdventureWard("Máu 3/3");
                Assert.That(PlacementPage().Find("Hồi 1 máu · 2"), Is.Null);
                yield return Click("Rút lui", placement: true);
                yield return Click("Đấu luyện");
                CheckAdventureWard("Máu 3/3");
                Assert.That(PlayerPrefs.GetString(practiceTurn), Does.Contain("\"heals\":1"));
                yield return Click("On Wednesday", placement: true);
                CheckAdventureWard("Chiến thắng");
                Assert.That(PlayerPrefs.GetInt(duel), Is.EqualTo(1));
                Assert.That(PlayerPrefs.HasKey(practiceTurn), Is.False);
                yield return Click("Tiếp tục đi", placement: true);
                yield return Click("Đấu luyện");
                yield return CheckAudio("Nghe đoạn ghi âm", "LibraryA1");
                yield return Click("Rút lui", placement: true);
                Assert.That(keys.All(key => PlayerPrefs.GetInt(key) == 2), Is.True);
                Assert.That(PlayerPrefs.HasKey(prefix + "EnglishAdventure.Adventure.v1.Forest.C2"), Is.False);
                before = SceneManager.GetActiveScene().handle;
                yield return Click("Về vườn");
                yield return WaitForSceneChange("StarterVillage", before);
                CheckAdventureMap("VillageGarden2D");
                Debug.Log($"Full A1 guardian route passed for player {player + 1}");
            }
            finally
            {
                PlayerPrefs.DeleteKey(ActiveLearnerKey);
                if (prior.Length == 0) PlayerPrefs.DeleteKey(profile);
                else PlayerPrefs.SetString(profile, prior);
                if (string.IsNullOrEmpty(savedSchedule)) PlayerPrefs.DeleteKey(scheduleKey);
                else PlayerPrefs.SetString(scheduleKey, savedSchedule);
                foreach (var badge in badges)
                    if (badge.Value < 0) PlayerPrefs.DeleteKey(badge.Key);
                    else PlayerPrefs.SetInt(badge.Key, badge.Value);
                foreach (var entry in originals)
                    if (string.IsNullOrEmpty(entry.Value)) PlayerPrefs.DeleteKey(entry.Key);
                    else PlayerPrefs.SetString(entry.Key, entry.Value);
                if (savedDuel < 0) PlayerPrefs.DeleteKey(duel);
                else PlayerPrefs.SetInt(duel, savedDuel);
                if (string.IsNullOrEmpty(previousDaily)) PlayerPrefs.DeleteKey(daily);
                else PlayerPrefs.SetString(daily, previousDaily);
                foreach (string key in keys)
                {
                    if (previous[key] < 0) PlayerPrefs.DeleteKey(key);
                    else PlayerPrefs.SetInt(key, previous[key]);
                }
                PlayerPrefs.Save();
            }
        }

        [UnityTest]
        public IEnumerator DungeonUsesTwoListeningCluesAndLocksAtEveryLevel()
        {
            string[] levels = { "A1", "A2", "B1", "B2", "C1", "C2" };
            string[] doors = { "Crystal Door", "Flame Door", "Pillar Door" };
            float[] doorX = { .224f, .501f, .775f };
            int[] route = { 0, 1, 2, 0, 1, 2 };
            string[] first = { "Moon", "Star", "Sun", "Moon", "Sun", "Star" };
            string[] second = { "Star", "Sun", "Moon", "Sun", "Star", "Moon" };
            string[] keys = levels.Select(level => "EnglishAdventure.Adventure.v1.Dungeon." + level).ToArray();
            var previous = keys.ToDictionary(key => key, key => PlayerPrefs.GetInt(key, -1));
            var entry = System.Type.GetType("EnglishAdventure.Bootstrap.SceneEntry, Assembly-CSharp", throwOnError: true);
            var next = entry.GetField("nextAdventure",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var region = System.Nullable.GetUnderlyingType(next.FieldType);
            try
            {
                for (int i = 0; i < levels.Length; ++i)
                {
                    PlayerPrefs.SetString(ProfileKey, $"2:0:0:0:0:{i}:0");
                    PlayerPrefs.DeleteKey(keys[i]);
                    next.SetValue(null, System.Enum.Parse(region, "Dungeon"));
                    yield return SceneManager.LoadSceneAsync("StarterVillage");
                    yield return WaitForScene("StarterVillage");
                    CheckAdventureMap("AdventureDungeonPassages");
                    Transform explorer = GameObject.Find("Explorer").transform;
                    explorer.position = AdventureMapPoint(new Vector2(.5f, .86f));
                    yield return null;
                    yield return CheckAudio("Nghe chỉ dẫn", "DungeonPassage" + levels[i], placement: false);
                    Assert.That(GameObject.Find("Nghe chỉ dẫn"), Is.Null);
                    yield return Click("Dungeon directions/Lời thoại");
                    CheckVisibleTextFits(GameObject.Find("Dungeon directions").transform);
                    explorer.position = AdventureMapPoint(new Vector2(doorX[route[i]], .612f));
                    yield return null;
                    yield return Click("Thử mở cửa");
                    Assert.That(PlayerPrefs.GetInt(keys[i]), Is.EqualTo(1), levels[i]);
                    for (int gate = 0; gate < doors.Length; ++gate)
                        Assert.That(DungeonBarrier(doors[gate]).enabled, Is.EqualTo(gate != route[i]), levels[i]);

                    // Reopening the scene loads the correct gate from the saved listening checkpoint.
                    next.SetValue(null, System.Enum.Parse(region, "Dungeon"));
                    yield return SceneManager.LoadSceneAsync("StarterVillage");
                    yield return WaitForScene("StarterVillage");
                    Assert.That(DungeonBarrier(doors[route[i]]).enabled, Is.False, levels[i]);
                    Assert.That(DungeonBarrier("Rune Gate").enabled, Is.True, levels[i]);
                    explorer = GameObject.Find("Explorer").transform;
                    explorer.position = AdventureMapPoint(new Vector2(.5f, .277f));
                    yield return null;
                    yield return Click("Mở cổng đá");
                    yield return CheckAudio("Nghe mật lệnh", "DungeonSeal" + levels[i]);
                    Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label =>
                        label.text == "Chọn biểu tượng thứ nhất."), Is.True);
                    yield return Click("Lời thoại", placement: true);
                    CheckPracticeTextFits();
                    yield return Click(first[i], placement: true);
                    yield return Click(second[i], placement: true);
                    Assert.That(PlayerPrefs.GetInt(keys[i]), Is.EqualTo(2), levels[i]);
                    Assert.That(DungeonBarrier("Rune Gate").enabled, Is.False, levels[i]);
                    yield return Click("Tiếp tục đi", placement: true);
                }
                const string armorKey = "EnglishAdventure.Adventure.v1.Battlefield.C2";
                const string rotation = "EnglishAdventure.Duel.v1.Adult.C2";
                int oldArmor = PlayerPrefs.GetInt(armorKey, -1);
                int oldRotation = PlayerPrefs.GetInt(rotation, -1);
                string oldTurn = PlayerPrefs.GetString(rotation + ".turn");
                PlayerPrefs.DeleteKey(rotation + ".turn");
                try
                {
                    PlayerPrefs.SetInt(armorKey, 2);
                    PlayerPrefs.SetInt(rotation, 1);
                    next.SetValue(null, System.Enum.Parse(region, "Battlefield"));
                    yield return SceneManager.LoadSceneAsync("StarterVillage");
                    yield return WaitForScene("StarterVillage");
                    yield return Click("Đấu luyện");
                    yield return CheckAudio("Nghe đoạn ghi âm", "LibraryC2");
                    yield return Click("Administrative savings versus costs shifted to users", placement: true);
                    yield return Click("Tiếp tục", placement: true);
                    Canvas.ForceUpdateCanvases();
                    var passage = PlacementPage().GetComponentInChildren<ScrollRect>();
                    Assert.That(passage, Is.Not.Null);
                    Assert.That(passage.verticalScrollbar, Is.Not.Null);
                    if (WindowsFoundationPlayer.Stage == "save") yield return CaptureScreen("duel-c2", "Village Camera");
                    passage.verticalScrollbar.value = 0;
                    Canvas.ForceUpdateCanvases();
                    Assert.That(passage.content.anchoredPosition.y, Is.GreaterThan(0));
                    yield return Click("Access and interpretation can change in different directions", placement: true);
                    CheckAdventureWard("Chiến thắng");
                    Assert.That(PlayerPrefs.GetInt(rotation), Is.EqualTo(2));
                    yield return Click("Tiếp tục đi", placement: true);
                }
                finally
                {
                    if (oldArmor < 0) PlayerPrefs.DeleteKey(armorKey);
                    else PlayerPrefs.SetInt(armorKey, oldArmor);
                    if (string.IsNullOrEmpty(oldTurn)) PlayerPrefs.DeleteKey(rotation + ".turn");
                    else PlayerPrefs.SetString(rotation + ".turn", oldTurn);
                    if (oldRotation < 0) PlayerPrefs.DeleteKey(rotation);
                    else PlayerPrefs.SetInt(rotation, oldRotation);
                }
            }
            finally
            {
                next.SetValue(null, null);
                foreach (string key in keys)
                {
                    if (previous[key] < 0) PlayerPrefs.DeleteKey(key);
                    else PlayerPrefs.SetInt(key, previous[key]);
                }
                PlayerPrefs.Save();
            }
        }

        private static BoxCollider2D DungeonBarrier(string door) => GameObject.Find(door + " lock").GetComponent<BoxCollider2D>();

        private static IEnumerator EnterAdventureFromGarden()
        {
            var before = SceneManager.GetActiveScene().handle;
            yield return MoveToGardenAction("Vào rừng", Vector2.down);
            yield return WaitForSceneChange("StarterVillage", before);
            CheckAdventureMap("AdventureForestFork");
        }

        private static IEnumerator WalkForestToArch() => WalkAdventureMap(new Vector2(.439f, .753f),
            new Vector2(.357f, .705f), new Vector2(.279f, .664f), new Vector2(.238f, .621f),
            new Vector2(.237f, .558f), new Vector2(.239f, .48f));

        private static IEnumerator WaitForForest(System.Func<bool> ready, string action)
        {
            float deadline = Time.realtimeSinceStartup + 12f;
            while (!ready() && Time.realtimeSinceStartup < deadline) yield return null;
            Transform explorer = GameObject.Find("Explorer").transform;
            Assert.That(ready(), Is.True, action + " · Explorer " + explorer.position);
        }

        private static IEnumerator WalkAdventureMap(params Vector2[] waypoints)
        {
            FoundationInput input = InstallTestInput(out _);
            Transform explorer = GameObject.Find("Explorer").transform;
            foreach (Vector2 waypoint in waypoints)
            {
                Vector2 target = AdventureMapPoint(waypoint);
                float deadline = Time.realtimeSinceStartup + 3f;
                while (Vector2.Distance(explorer.position, target) > .12f && Time.realtimeSinceStartup < deadline)
                {
                    input.Movement = (target - (Vector2)explorer.position).normalized;
                    yield return null;
                }
                input.Movement = Vector2.zero;
                Assert.That(Vector2.Distance(explorer.position, target), Is.LessThanOrEqualTo(.12f), waypoint.ToString());
            }
            yield return null;
        }

        private static Vector2 AdventureMapPoint(Vector2 normalized)
        {
            Texture2D map = GameObject.Find("Village Map").GetComponent<SpriteRenderer>().sprite.texture;
            return new Vector2((normalized.x - .5f) * 10f * map.width / map.height, (.5f - normalized.y) * 10f);
        }

        private static void CheckAdventureMap(string texture)
        {
            Assert.That(GameObject.Find("Village Map").GetComponent<SpriteRenderer>().sprite.texture.name, Is.EqualTo(texture));
            CheckNoDesktopPad();
        }

        private static void CheckAdventureWard(string title)
        {
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Select(label => label.text), Does.Contain(title));
        }

        private static IEnumerator ApproachAdventureAction(string label, Vector2? direction = null, bool keyboard = false)
        {
            FoundationInput input = InstallTestInput(out _);
            Button button = GameObject.Find("Interface/Safe Area").transform.Find(label).GetComponent<Button>();
            float deadline = Time.realtimeSinceStartup + 7f;
            input.Movement = direction ?? Vector2.up;
            while (!button.gameObject.activeSelf && Time.realtimeSinceStartup < deadline)
                yield return null;
            input.Movement = Vector2.zero;
            Assert.That(button.gameObject.activeSelf, Is.True, label);
            if (keyboard)
            {
                input.TalkPressed = true;
                yield return null;
                input.TalkPressed = false;
            }
            else yield return Click(label);
        }

        private static IEnumerator WaitForSceneChange(string name, SceneHandle previousHandle)
        {
            float deadline = Time.realtimeSinceStartup + 10f;
            while ((SceneManager.GetActiveScene().name != name ||
                    SceneManager.GetActiveScene().handle == previousHandle) && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(name));
            Assert.That(SceneManager.GetActiveScene().handle, Is.Not.EqualTo(previousHandle));
            yield return null;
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
            Assert.That(EventSystem.current.currentInputModule, Is.SameAs(module), label);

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

        [System.Serializable] private sealed class QuestCases { public QuestCase[] items; }
        [System.Serializable] private sealed class QuestCase
        {
            public string region, level, speaking;
            public string[] lines, answers, others;
        }

        [UnityTest]
        public IEnumerator GuardianQuestsAcrossPlayerProfiles()
        {
            string stage = WindowsFoundationPlayer.Stage;
            if (stage == null) Assert.Ignore("Requires three launches of the isolated Windows QA player.");
            int step = stage == "save" ? 0 : stage == "resume" ? 1 : 2;
            string[] levels = { "A1", "A2", "B1", "B2", "C1", "C2" };
            string[] areas = { "Forest", "Dungeon", "Battlefield" };
            string[] badges = { "Lá Rừng", "Đá Vọng Âm", "Khiên Cổ" };
            string[] prefixes = { "", "Learner1.", "Learner2." };
            var quests = JsonUtility.FromJson<QuestCases>(Resources.Load<TextAsset>("GuardianQuests").text).items;
            Assert.That(quests.Length, Is.EqualTo(18));
            var entry = System.Type.GetType("EnglishAdventure.Bootstrap.SceneEntry, Assembly-CSharp", true);
            var next = entry.GetField("nextAdventure", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var region = System.Nullable.GetUnderlyingType(next.FieldType);
            string report = Path.Combine(Path.GetDirectoryName(System.Environment.GetEnvironmentVariable("ENGLISH_FOUNDATION_RESULTS")),
                "guardians-" + stage + ".csv");
            File.WriteAllText(report, "player,level,area,before,after,expectedBadges\n");
            int count = 0;
            if (step == 0)
                foreach (var prefix in prefixes)
                foreach (var q in quests)
                {
                    PlayerPrefs.DeleteKey(prefix + $"EnglishAdventure.Guardian.v1.{q.level}.{q.region}");
                    PlayerPrefs.DeleteKey(prefix + $"EnglishAdventure.GuardianPractice.v1.{q.level}.{q.region}");
                }
            for (int slot = 0; slot < 3; slot++)
            {
                string prefix = prefixes[slot];
                PlayerPrefs.SetInt(ActiveLearnerKey, slot);
                for (int band = 0; band < levels.Length; band++)
                for (int area = 0; area < areas.Length; area++)
                {
                    string level = levels[band];
                    string place = areas[area];
                    var q = quests.Single(x => x.region == place && x.level == level);
                    string key = $"EnglishAdventure.Guardian.v1.{level}.{place}";
                    string practice = prefix + $"EnglishAdventure.GuardianPractice.v1.{level}.{place}";
                    string trial = prefix + $"EnglishAdventure.Adventure.v1.{place}.{level}";
                    int oldTrial = PlayerPrefs.GetInt(trial, -1);
                    string profile = prefix + ProfileKey;
                    bool had = PlayerPrefs.HasKey(profile);
                    string oldProfile = PlayerPrefs.GetString(profile);
                    Debug.Log($"Guardian QA {stage} player {slot + 1} {level} {place}");
                    try
                    {
                        Assert.That(PlayerPrefs.GetInt(prefix + key), Is.EqualTo(step));
                        Assert.That(PlayerPrefs.GetInt(practice), Is.EqualTo((1 << step) - 1));
                        PlayerPrefs.SetString(profile, $"{slot}:0:0:0:0:{band}:0");
                        PlayerPrefs.SetInt(trial, 2);
                        next.SetValue(null, System.Enum.Parse(region, place));
                        yield return SceneManager.LoadSceneAsync("StarterVillage");
                        yield return WaitForScene("StarterVillage");
                        yield return Click("Nhiệm vụ");
                        if (step < 2)
                        {
                            CheckAdventureWard(q.lines[step]);
                            CheckPracticeTextFits();
                            yield return Click(q.others[step], true);
                            Assert.That(PlayerPrefs.GetInt(prefix + key), Is.EqualTo(step));
                            yield return Click("Thử lại", true);
                            yield return Click(q.answers[step], true);
                        }
                        int total = step == 0 ? 0 : step == 1 ? area + 1 : 3;
                        if (step == 0)
                        {
                            CheckAdventureWard(q.lines[1]);
                            yield return Click("Để sau", true);
                        }
                        else
                        {
                            CheckAdventureWard((step == 1 ? "Nhận huy hiệu · " : "Huy hiệu · ") + badges[area]);
                            CheckPracticeTextFits();
                            Assert.That(PlacementPage().GetComponentsInChildren<Text>()
                                .Any(x => x.text.StartsWith($"Bộ huy hiệu {level} · {total}/3")), Is.True);
                            yield return Click("Xem lời thoại", true);
                            CheckAdventureWard("Lời thoại · " + level);
                            string review = string.Join(" ", PlacementPage().GetComponentsInChildren<Text>().Select(x => x.text));
                            foreach (string line in q.lines.Concat(q.answers)) Assert.That(review, Does.Contain(line));
                            yield return Click("Về bộ huy hiệu", true);
                            if (step == 2)
                            {
                                yield return Click("Luyện nói", true);
                                CheckPracticeTextFits();
                                CheckAdventureWard("Bạn từng chọn sai câu 1. Hãy đọc lại lời đáp này.");
                                if (slot == 2 && level == "C2" && area == 2)
                                    yield return CaptureScreen("guardian-speaking", "Village Camera");
                                yield return Click("Đọc câu " + (slot % 2 + 1), true);
                                CheckAdventureWard(q.answers[slot % 2]);
                                yield return Click("Quay lại", true);
                                yield return Click("Tự trả lời", true);
                                CheckAdventureWard(q.speaking);
                                Assert.That(PlacementPage().Find("Bắt đầu thu"), Is.Not.Null);
                                if (slot == 2 && level == "C2" && area == 2)
                                    yield return CaptureScreen("guardian-free-reply", "Village Camera");
                                yield return Click("Quay lại", true);
                                yield return Click("Về bộ huy hiệu", true);
                            }
                            yield return Click("Quay lại", true);
                        }
                        int after = Mathf.Min(2, step + 1);
                        Assert.That(PlayerPrefs.GetInt(practice), Is.EqualTo((1 << after) - 1));
                        for (int other = 0; other < 3; other++)
                            Assert.That(PlayerPrefs.GetInt(prefixes[other] + key), Is.EqualTo(other <= slot ? after : step));
                        File.AppendAllText(report, $"{slot + 1},{level},{place},{step},{after},{total}\n");
                        count++;
                    }
                    finally
                    {
                        next.SetValue(null, null);
                        if (oldTrial < 0) PlayerPrefs.DeleteKey(trial);
                        else PlayerPrefs.SetInt(trial, oldTrial);
                        if (had) PlayerPrefs.SetString(profile, oldProfile);
                        else PlayerPrefs.DeleteKey(profile);
                    }
                }
            }
            Assert.That(count, Is.EqualTo(54));
            PlayerPrefs.Save();
        }

        private static IEnumerator VerifyGuardianPublication(string source)
        {
            string path = Path.Combine(Application.persistentDataPath, "StudioGuardians.json");
            byte[] original = File.Exists(path) ? File.ReadAllBytes(path) : null;
            string oldProfile = PlayerPrefs.GetString(ProfileKey);
            const string trial = "EnglishAdventure.Adventure.v1.Forest.A1";
            const string reward = "EnglishAdventure.Guardian.v1.A1.Forest";
            int oldTrial = PlayerPrefs.GetInt(trial, -1), oldReward = PlayerPrefs.GetInt(reward, -1);
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;
            var entry = System.Type.GetType("EnglishAdventure.Bootstrap.SceneEntry, Assembly-CSharp", true);
            var next = entry.GetField("nextAdventure", flags);
            var reset = entry.Assembly.GetType("EnglishAdventure.Presentation.GuardianQuest").GetMethod("Reload", flags);
            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                PlayerPrefs.SetString(ProfileKey, "2:0:0:0:0:0:0");
                PlayerPrefs.SetInt(trial, 2);
                PlayerPrefs.DeleteKey(reward);
                foreach (bool valid in new[] { true, false })
                {
                    if (valid) File.Copy(source, path, true);
                    else File.WriteAllText(path, "{\"items\":[]}");
                    reset.Invoke(null, null);
                    next.SetValue(null, System.Enum.Parse(System.Nullable.GetUnderlyingType(next.FieldType), "Forest"));
                    yield return SceneManager.LoadSceneAsync("StarterVillage");
                    yield return WaitForScene("StarterVillage");
                    yield return Click("Nhiệm vụ");
                    CheckAdventureWard((valid ? "Thần Cây" : "Quái Rêu") + " · A1 · 1/2");
                    CheckAdventureWard("Huy hiệu · " + (valid ? "Mầm Non" : "Lá Rừng"));
                    CheckAdventureWard(valid ? "I lost a red scarf. Can you help me find it?" : "I lost my red scarf. Can you help me?");
                    if (valid && WindowsFoundationPlayer.Stage == "save")
                        yield return CaptureScreen("guardian-published", "Village Camera");
                    yield return Click("Để sau", true);
                }
            }
            finally
            {
                if (original == null) File.Delete(path);
                else File.WriteAllBytes(path, original);
                reset.Invoke(null, null);
                if (oldProfile == "") PlayerPrefs.DeleteKey(ProfileKey); else PlayerPrefs.SetString(ProfileKey, oldProfile);
                if (oldTrial < 0) PlayerPrefs.DeleteKey(trial); else PlayerPrefs.SetInt(trial, oldTrial);
                if (oldReward < 0) PlayerPrefs.DeleteKey(reward); else PlayerPrefs.SetInt(reward, oldReward);
                next.SetValue(null, null);
            }
        }

        private static IEnumerator CheckPlayerProfiles()
        {
            const string second = "Learner1." + ProfileKey;
            const string cursor = "Learner1." + PlacementFormKey + ".Child.A1";
            string original = PlayerPrefs.GetString(ProfileKey);
            string savedSecond = PlayerPrefs.GetString(second);
            bool hadSecond = PlayerPrefs.HasKey(second);
            int previous = PlayerPrefs.GetInt(cursor, -1);
            try
            {
                PlayerPrefs.DeleteKey(second);
                PlayerPrefs.DeleteKey(cursor);
                yield return Click("Đổi hồ sơ · 1");
                if (WindowsFoundationPlayer.Stage == "save") yield return CaptureScreen("local-profiles");
                yield return Click("Hồ sơ 2", true);
                yield return WaitForScene("Bootstrap");
                Assert.That(PlayerPrefs.GetInt(ActiveLearnerKey), Is.EqualTo(1));
                Assert.That(GameObject.Find("Interface/Safe Area/Bắt đầu chơi"), Is.Null);
                yield return Click("Dưới 13 tuổi", true);
                yield return Click("Học ở trường", true);
                yield return Click("A1", true);
                Assert.That(PlayerPrefs.GetInt(cursor), Is.EqualTo(1));
                Assert.That(PlayerPrefs.HasKey(PlacementFormKey + ".Child.A1"), Is.False);
                yield return SceneManager.LoadSceneAsync("Bootstrap");
                yield return null;
                yield return Click("Đổi hồ sơ · 2", true);
                yield return Click("Hồ sơ 1", true);
                yield return WaitForScene("MainMenu");
                Assert.That(PlayerPrefs.GetInt(ActiveLearnerKey), Is.Zero);
                Assert.That(PlayerPrefs.GetString(ProfileKey), Is.EqualTo(original));
                Assert.That(PlayerPrefs.HasKey(second), Is.False);
            }
            finally
            {
                PlayerPrefs.DeleteKey(ActiveLearnerKey);
                if (hadSecond) PlayerPrefs.SetString(second, savedSecond);
                else PlayerPrefs.DeleteKey(second);
                if (previous < 0) PlayerPrefs.DeleteKey(cursor);
                else PlayerPrefs.SetInt(cursor, previous);
                PlayerPrefs.Save();
            }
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
