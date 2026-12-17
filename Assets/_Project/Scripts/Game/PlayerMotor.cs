using System;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    public sealed class PlayerMotor : MonoBehaviour
    {
        private const float Speed = 3.85f;
        private SpriteRenderer figure;
        private Sprite front;
        private Sprite rear;
        private Sprite[][] walk;
        private Func<Vector2, bool> canStand;
        private float strideTime;
        private int facing;

        internal void Initialize(SpriteRenderer figure, Sprite rear, Sprite[][] walk, Func<Vector2, bool> canStand)
        {
            this.figure = figure;
            front = figure.sprite;
            this.rear = rear;
            this.walk = walk;
            this.canStand = canStand;
        }

        public void Move(Vector2 input, float deltaTime)
        {
            Vector2 start = transform.position;
            Vector2 step = Vector2.ClampMagnitude(input, 1f) * (Speed * Mathf.Min(deltaTime, .05f));
            Vector2 position = start;
            Vector2 horizontal = position + Vector2.right * step.x;
            if (step.x != 0f && canStand(horizontal))
                position = horizontal;
            Vector2 vertical = position + Vector2.up * step.y;
            if (step.y != 0f && canStand(vertical))
                position = vertical;

            Vector2 movement = position - start;
            bool moving = movement.sqrMagnitude > .00000001f;
            if (moving)
            {
                strideTime += movement.magnitude / Speed;
                facing = movement.y > 0f ? 1 : 0;
                if (movement.x != 0f)
                    figure.flipX = movement.x < 0f;
                if (walk != null)
                {
                    int pose = Mathf.FloorToInt(strideTime * 9f) % walk[facing].Length;
                    figure.sprite = walk[facing][pose];
                }
            }
            else
            {
                strideTime = 0f;
            }
            if (!moving || walk == null)
                figure.sprite = facing == 0 ? front : rear;

            transform.position = position;
            figure.sortingOrder = Mathf.RoundToInt(-100 * position.y);
        }
    }
}
