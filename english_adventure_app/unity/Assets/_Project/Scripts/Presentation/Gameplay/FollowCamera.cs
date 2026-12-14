using UnityEngine;

namespace EnglishAdventure.Presentation
{
    public sealed class FollowCamera : MonoBehaviour
    {
        private static readonly Vector3 Offset = new Vector3(0f, 8.2f, -8.5f);
        private Transform target;
        private Vector3 velocity;

        public void Follow(Transform player)
        {
            target = player;
            transform.position = target.position + Offset;
            transform.rotation = Quaternion.LookRotation(-Offset, Vector3.up);
        }

        private void LateUpdate()
        {
            transform.position = Vector3.SmoothDamp(transform.position, target.position + Offset, ref velocity, .14f);
        }
    }
}
