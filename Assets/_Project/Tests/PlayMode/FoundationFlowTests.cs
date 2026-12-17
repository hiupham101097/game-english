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
        private const string AssessedTravelProfile = "2:2:2:2:2:0:1:0:3333";
        private const string PlacementFormKey = "EnglishAdventure.Placement.Form";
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

        [Test]
        public void VoiceReviewSeparatesReadingMatchGrammarAndMeaning()
        {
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
            object blended = reviewWithRubric.Invoke(null, new[] { flatteringReview, answer, "Suggest a place and time.", (object)false, missing });
            Assert.That(status.GetValue(blended), Is.False);
            StringAssert.Contains("Thiếu ý — Name a time", (string)details.GetValue(blended));

            var catalog = System.Type.GetType("EnglishAdventure.Presentation.PlacementRubrics, Assembly-CSharp", true);
            var find = catalog.GetMethod("Find", methods);
            Assert.That((string[])find.Invoke(null, new object[]
            {
                "Should a community centre make some classes free? Weigh a benefit and a cost, then defend a policy.",
            }), Has.Length.EqualTo(3));
        }

        [UnityTest]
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
            foreach (var lesson in cases)
            {
                byte[] audio = File.ReadAllBytes(Path.Combine(fixtures, lesson.name + ".wav"));
                var job = (System.Threading.Tasks.Task)check.Invoke(assessor, new object[]
                {
                    audio, "A1", lesson.prompt, lesson.read, System.Threading.CancellationToken.None,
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

        [UnityTest]
        public IEnumerator PublishedStudioContentMatchesTheProfileAndOpensFromTheLibrary()
        {
            if (WindowsFoundationPlayer.Stage == null)
                Assert.Ignore("Uses the isolated Windows acceptance player and a published Studio fixture.");
            string source = System.Environment.GetEnvironmentVariable("ENGLISH_STUDIO_QA_CONTENT");
            if (string.IsNullOrEmpty(source))
                Assert.Ignore("Set ENGLISH_STUDIO_QA_CONTENT to the published browser test fixture.");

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
                        yield return Click("Quay lại", placement: true);
                    }
                    CheckPracticeTextFits();
                    if (i == 5 && WindowsFoundationPlayer.Stage == "save")
                        yield return CaptureScreen("library-c2-reading-compact");
                    yield return Click(reading[i], placement: true);
                    yield return Click("Về bài học", placement: true);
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
                    yield return Click("Đã luyện", placement: true);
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
                    Assert.That(PlayerPrefs.GetInt(keys[i]), Is.EqualTo(15));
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
                    yield return Click("Đã luyện", placement: true);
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
                    Assert.That(PlayerPrefs.GetInt(practiceKey), Is.EqualTo(15));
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
                Assert.That(PlacementPage().Find("Viết").GetComponentInChildren<Text>().text, Is.EqualTo("Viết · Đã luyện"));
                yield return CheckAgeReview("Adult", "C2", "Influencing details versus choosing the site",
                    "Delivery delays can erode the response window");
                yield return Click("Luyện theo chặng", placement: true);
                yield return Click("Buổi học 4 kỹ năng", placement: true);
                CheckVisibleTextFits(PlacementPage());
                yield return Click("Về các chặng", placement: true);
                yield return Click("Về bài học", placement: true);
                yield return Click("Ôn nhanh", placement: true);
                CheckVisibleTextFits(PlacementPage());
                Assert.That(PlacementPage().Find("Minh họa tình huống").GetComponent<RawImage>().texture.name,
                    Is.EqualTo("VillageMap2D"));

                yield return OpenDrillForAge("1", "AdventureForestFork");
                Assert.That(PlacementPage().Find("Where is the bridge?"), Is.Not.Null);
                yield return Click("Về bài học", placement: true);
                yield return CheckAgeReview("Teen", "A1", "At five", "On Wednesday");
                yield return Click("Ôn nhanh", placement: true);
                yield return OpenDrillForAge("0", "VillageGarden2D");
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
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "Các bông hoa nằm sát cổng.";
                yield return Click("Kiểm tra", placement: true);
                Assert.That(PlacementPage().Find("Đối chiếu bản dịch"), Is.Not.Null);
                yield return Click("Câu tiếp", placement: true);
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "I can water the plants.";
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

        private static IEnumerator OpenDrillForAge(string age, string art)
        {
            PlayerPrefs.SetString(ProfileKey, age + ":0:2:2:2");
            yield return SceneManager.LoadSceneAsync("StarterVillage");
            yield return WaitForScene("StarterVillage");
            yield return WalkToStudyStop("Vào thư viện", Vector2.left);
            yield return WaitForScene("Learning");
            yield return Click("A1", placement: true);
            yield return Click("Ôn nhanh", placement: true);
            Assert.That(PlacementPage().Find("Minh họa tình huống").GetComponent<RawImage>().texture.name, Is.EqualTo(art));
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
                Assert.That(PlacementPage().Find("Ôn lỗi đã lưu (0)").GetComponent<Button>().interactable, Is.False);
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
                PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "I’ve got two seeds.";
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
                yield return Click("Ôn lỗi đã lưu (3)", placement: true);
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

        private static IEnumerator CompleteGuidedCourse(string key)
        {
            yield return Click("Buổi học 4 kỹ năng", placement: true);
            CheckVisibleTextFits(PlacementPage());
            Assert.That(PlacementPage().Find("Bối cảnh buổi học").GetComponent<RawImage>().texture.name, Is.EqualTo("VillageGarden2D"));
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
            PlacementPage().Find("Bài viết").GetComponent<InputField>().text = "The bag is on the bench, and the basket is by the gate.";
            yield return Click("Đối chiếu bài viết", placement: true);
            Assert.That(PlacementPage().GetComponentsInChildren<Text>().Any(label => label.text.Contains("Túi ở trên ghế.")), Is.True);
            yield return Click("Tổng kết", placement: true);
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
            yield return Click("C2", placement: true);
            Assert.That(PlacementPage().Find("Bắt đầu ở C2"), Is.Not.Null);
            Assert.That(PlacementPage().Find("Đi tham quan bảo tàng"), Is.Not.Null);
            Assert.That(PlacementPage().Find("Thử cấp cao hơn"), Is.Null);
            CheckPracticeTextFits();
            if (WindowsFoundationPlayer.Stage == "save")
                yield return CaptureScreen("personalized-placement");
            yield return Click("Tới menu chính", placement: true);
            yield return WaitForScene("MainMenu");
            Assert.That(PlayerPrefs.GetString(ProfileKey), Is.EqualTo("0:2:0:0:0:5:0"));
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
                Assert.That(PlacementPage().Find("Bắt đầu ở Pre-A1"), Is.Not.Null);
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
            string[] keys = { "EnglishAdventure.Adventure.v1.Forest.A1", "EnglishAdventure.Adventure.v1.Dungeon.A1",
                "EnglishAdventure.Adventure.v1.Battlefield.A1" };
            var previous = keys.ToDictionary(key => key, key => PlayerPrefs.GetInt(key, -1));
            foreach (string key in keys)
                PlayerPrefs.DeleteKey(key);
            const string daily = "EnglishAdventure.DailyReview.v1.Teen.A1";
            string previousDaily = PlayerPrefs.GetString(daily);
            try
            {
                PlayerPrefs.SetString(ProfileKey, "1:0:0:0:0:0:0");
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
                before = SceneManager.GetActiveScene().handle;
                yield return WalkAdventureMap(new Vector2(.501f, .269f), new Vector2(.501f, .141f));
                yield return Click("Ra chiến trường");
                yield return WaitForSceneChange("StarterVillage", before);
                CheckAdventureMap("AdventureBattlefield");
                if (WindowsFoundationPlayer.Stage == "save")
                    yield return CaptureScreen("adventure-battlefield", "Village Camera");
                yield return ApproachAdventureAction("Thách đấu");
                CheckAdventureWard("Giáp Cổ · Khiên 1/2");
                if (WindowsFoundationPlayer.Stage == "save")
                    yield return CaptureScreen("adventure-ward", "Village Camera");
                CheckPracticeTextFits();
                yield return Click("Behind the line", placement: true);
                yield return Click("Tiếp tục", placement: true);
                yield return Click("On the left", placement: true);
                Assert.That(PlacementPage().Find("Chiến thắng"), Is.Not.Null);
                yield return Click("Tiếp tục đi", placement: true);
                Assert.That(keys.All(key => PlayerPrefs.GetInt(key) == 2), Is.True);
                Assert.That(PlayerPrefs.HasKey("EnglishAdventure.Adventure.v1.Forest.C2"), Is.False);
                before = SceneManager.GetActiveScene().handle;
                yield return Click("Về vườn");
                yield return WaitForSceneChange("StarterVillage", before);
                CheckAdventureMap("VillageGarden2D");
            }
            finally
            {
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
