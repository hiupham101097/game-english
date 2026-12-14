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
        [UnityTest]
        public IEnumerator BootstrapOpensVillageAndOnlyOffersMiraWhenNearby()
        {
            yield return SceneManager.LoadSceneAsync("Bootstrap");
            yield return WaitForScene("MainMenu");
            Click("Vào làng");
            yield return WaitForScene("StarterVillage");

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
            Click("Về làng");
            yield return WaitForScene("StarterVillage");
            Assert.That(GameObject.Find("Interface/Safe Area/Gặp Mira"), Is.Null);
            Click("Về menu");
            yield return WaitForScene("MainMenu");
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

        private static void Click(string label)
        {
            GameObject target = GameObject.Find("Interface/Safe Area/" + label);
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
