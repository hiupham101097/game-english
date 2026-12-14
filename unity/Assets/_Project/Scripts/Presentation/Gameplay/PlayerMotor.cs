using UnityEngine;

namespace EnglishAdventure.Presentation
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        private const float Speed = 4.4f;
        private CharacterController controller;
        private float verticalVelocity;

        private void Awake() => controller = GetComponent<CharacterController>();

        public void Move(Vector2 input, float deltaTime)
        {
            Vector3 direction = new Vector3(input.x, 0f, input.y);
            direction = Vector3.ClampMagnitude(direction, 1f);
            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(direction);

            verticalVelocity = controller.isGrounded ? -2f : verticalVelocity + Physics.gravity.y * deltaTime;
            controller.Move((direction * Speed + Vector3.up * verticalVelocity) * deltaTime);
        }
    }
}
