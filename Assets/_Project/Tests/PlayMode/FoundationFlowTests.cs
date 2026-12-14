using System.Collections;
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
        private const string LessonKey = "EnglishAdventure.Mira.Introduction.v1";
        private const string WordMatchKey = "EnglishAdventure.Mira.WordMatch.v1";
        private bool hadProfile;
        private string previousProfile;
        private bool hadLesson;
        private int previousLesson;
        private bool hadWordMatch;
        private string previousWordMatch;

        [SetUp]
        public void IsolatePlacement()
        {
            hadProfile = PlayerPrefs.HasKey(ProfileKey);
            previousProfile = PlayerPrefs.GetString(ProfileKey);
            PlayerPrefs.DeleteKey(ProfileKey);
            hadLesson = PlayerPrefs.HasKey(LessonKey);
            previousLesson = PlayerPrefs.GetInt(LessonKey);
            PlayerPrefs.DeleteKey(LessonKey);
            hadWordMatch = PlayerPrefs.HasKey(WordMatchKey);
            previousWordMatch = PlayerPrefs.GetString(WordMatchKey);
            PlayerPrefs.DeleteKey(WordMatchKey);
        }

        [TearDown]
        public void RestorePlacement()
        {
            if (hadProfile) PlayerPrefs.SetString(ProfileKey, previousProfile);
            else PlayerPrefs.DeleteKey(ProfileKey);
            if (hadLesson) PlayerPrefs.SetInt(LessonKey, previousLesson);
            else PlayerPrefs.DeleteKey(LessonKey);
            if (hadWordMatch) PlayerPrefs.SetString(WordMatchKey, previousWordMatch);
            else PlayerPrefs.DeleteKey(WordMatchKey);
            PlayerPrefs.Save();
        }

        [UnityTest]
        public IEnumerator BootstrapOpensVillageAndOnlyOffersMiraWhenNearby()
        {
            yield return SceneManager.LoadSceneAsync("Bootstrap");
            yield return WaitForScene("Bootstrap");
            Assert.That(GameObject.Find("Interface/Safe Area/Bắt đầu chơi"), Is.Null);
            Click("Từ 18 tuổi", placement: true);
            Click("Du lịch", placement: true);
            Click("Quả táo", placement: true);
            Click("am", placement: true);
            Click("Xanh dương", placement: true);
            Click("Bữa sáng", placement: true);
            Click("goes", placement: true);
            Click("8 giờ", placement: true);
            Assert.That(GameObject.Find("Interface/Safe Area/Placement/Luyện vận dụng A1"), Is.Not.Null);
            Assert.That(PlayerPrefs.HasKey(ProfileKey), Is.False);
            Click("Tới menu chính", placement: true);
            yield return WaitForScene("MainMenu");
            Assert.That(GameObject.Find("Explorer"), Is.Null);
            Click("Bắt đầu chơi");
            yield return WaitForScene("StarterVillage");
            Assert.That(PlayerPrefs.HasKey(ProfileKey), Is.True);

            Assert.That(GameObject.Find("Interface/Safe Area/Gặp Mira"), Is.Null);
            GameObject explorer = GameObject.Find("Explorer");
            Assert.That(explorer, Is.Not.Null);
            Assert.That(GameObject.Find("Village Camera"), Is.Not.Null);
            CheckCrystal();

            GameObject mira = GameObject.Find("Mira");
            Assert.That(mira, Is.Not.Null);
            CharacterController controller = explorer.GetComponent<CharacterController>();
            controller.enabled = false;
            explorer.transform.position = mira.transform.position + Vector3.back * 1.7f;
            controller.enabled = true;
            yield return null;

            Click("Gặp Mira");
            yield return WaitForScene("Learning");
            Click("Bắt đầu bài học");
            Assert.That(Resources.Load<AudioClip>("LearningAudio/LibraryAtNine"), Is.Not.Null);
            Assert.That(Resources.Load<AudioClip>("LearningAudio/IntroduceYourself"), Is.Not.Null);
            Click("Nghe câu mẫu", placement: true);
            Click("8 giờ", placement: true);
            Click("Thử lại", placement: true);
            Click("9 giờ", placement: true);
            Click("Tiếp tục", placement: true);
            Click("Nghe Mira hỏi", placement: true);
            Click("Đã luyện nói", placement: true);
            Click("Tiếp tục", placement: true);
            Click("Thứ Sáu", placement: true);
            Click("Tiếp tục", placement: true);
            foreach (string word in new[] { "I", "am", "here", "to", "learn" })
                Click(word, placement: true);
            Click("Tiếp tục", placement: true);
            Assert.That(PlayerPrefs.GetInt(LessonKey), Is.EqualTo(15));
            Click("Hiệu sách", placement: true);
            Assert.That(GameObject.Find("Interface/Safe Area/Placement/Ở đây, bạn có thể mượn sách về đọc."), Is.Not.Null);
            foreach (Text label in GameObject.Find("Interface/Safe Area/Placement").GetComponentsInChildren<Text>())
                StringAssert.DoesNotContain("Thư viện", label.text);
            Click("Thử lại", placement: true);
            Click("Thư viện", placement: true);
            Click("Về làng", placement: true);
            yield return WaitForScene("StarterVillage");
            // The saved round must resume at the next word after leaving Learning.
            yield return SceneManager.LoadSceneAsync("Learning");
            yield return WaitForScene("Learning");
            Click("Luyện tiếp");
            Assert.That(GameObject.Find("Interface/Safe Area/Placement/book"), Is.Not.Null);
            Click("Quyển sách", placement: true);
            Click("Tiếp tục", placement: true);
            Click("Trường học", placement: true);
            Click("Tiếp tục", placement: true);
            Assert.That(GameObject.Find("Interface/Safe Area/Placement/Đã hoàn thành buổi luyện với Mira"), Is.Not.Null);
            StringAssert.Contains("\"attempts\":[2,1,1]", PlayerPrefs.GetString(WordMatchKey));
            Click("Về làng", placement: true);
            yield return WaitForScene("StarterVillage");
            Assert.That(GameObject.Find("Interface/Safe Area/Gặp Mira"), Is.Null);
            Click("Về menu");
            yield return WaitForScene("MainMenu");
            Assert.That(GameObject.Find("Interface/Safe Area/Đánh giá lại"), Is.Not.Null);
            Click("Bắt đầu chơi");
            yield return WaitForScene("StarterVillage");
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

        private static void Click(string label, bool placement = false)
        {
            string parent = placement ? "Interface/Safe Area/Placement/" : "Interface/Safe Area/";
            GameObject target = GameObject.Find(parent + label);
            Assert.That(target, Is.Not.Null, label);
            Assert.That(target.GetComponent<Button>().IsInteractable(), Is.True, label);
            var click = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
            Assert.That(ExecuteEvents.Execute(target, click, ExecuteEvents.pointerClickHandler), Is.True, label);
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
