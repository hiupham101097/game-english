using UnityEngine;
using UnityEngine.EventSystems;

namespace EnglishAdventure.Tests
{
    public sealed class FoundationInput : BaseInput
    {
        public Vector2 Position { get; set; }
        public bool Pressed { get; set; }
        public bool Released { get; set; }
        public bool Held { get; set; }
        public Vector2 Movement { get; set; }
        public bool TalkPressed { get; set; }

        public override bool mousePresent => true;
        public override Vector2 mousePosition => Position;
        public override Vector2 mouseScrollDelta => Vector2.zero;
        public override int touchCount => 0;
        public override bool GetMouseButtonDown(int button) => button == 0 && Pressed;
        public override bool GetMouseButtonUp(int button) => button == 0 && Released;
        public override bool GetMouseButton(int button) => button == 0 && Held;
        public override float GetAxisRaw(string axisName) => axisName switch
        {
            "Village Horizontal" => Movement.x,
            "Village Vertical" => Movement.y,
            _ => 0,
        };
        public override bool GetButtonDown(string buttonName) => buttonName == "Talk to Mira" && TalkPressed;
    }
}
