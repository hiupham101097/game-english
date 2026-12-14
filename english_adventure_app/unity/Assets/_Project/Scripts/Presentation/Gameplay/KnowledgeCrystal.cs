using UnityEngine;

namespace EnglishAdventure.Presentation
{
    public sealed class KnowledgeCrystal : MonoBehaviour
    {
        private const int FacetCount = 6;
        private Mesh crystalMesh;

        public void Initialize(Material material)
        {
            // The bottom tip sits on the plinth. Dimensions are in Unity meters.
            var vertices = new Vector3[FacetCount * 12];
            var triangles = new int[vertices.Length];
            int index = 0;
            for (int facet = 0; facet < FacetCount; facet++)
            {
                float angle = Mathf.PI * 2f * facet / FacetCount;
                float nextAngle = Mathf.PI * 2f * (facet + 1) / FacetCount;
                Vector3 lower = Point(angle, .24f, .26f);
                Vector3 nextLower = Point(nextAngle, .24f, .26f);
                Vector3 upper = Point(angle, .38f, .83f);
                Vector3 nextUpper = Point(nextAngle, .38f, .83f);

                AddFace(Vector3.zero, lower, nextLower);
                AddFace(lower, upper, nextUpper);
                AddFace(lower, nextUpper, nextLower);
                AddFace(upper, Vector3.up * 1.24f, nextUpper);
            }

            crystalMesh = new Mesh { name = "Faceted Knowledge Crystal" };
            crystalMesh.vertices = vertices;
            crystalMesh.triangles = triangles;
            crystalMesh.RecalculateNormals();
            crystalMesh.RecalculateBounds();

            gameObject.AddComponent<MeshFilter>().sharedMesh = crystalMesh;
            gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;

            void AddFace(Vector3 a, Vector3 b, Vector3 c)
            {
                vertices[index] = a;
                vertices[index + 1] = b;
                vertices[index + 2] = c;
                triangles[index] = index;
                triangles[index + 1] = index + 1;
                triangles[index + 2] = index + 2;
                index += 3;
            }
        }

        private static Vector3 Point(float angle, float radius, float height)
        {
            return new Vector3(Mathf.Cos(angle) * radius, height, Mathf.Sin(angle) * radius);
        }

        private void OnDestroy()
        {
            if (crystalMesh != null)
                Destroy(crystalMesh);
        }
    }
}
