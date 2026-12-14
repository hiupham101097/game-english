using UnityEngine;
using UnityEngine.EventSystems;

namespace EnglishAdventure.Presentation
{
    public sealed class HoldDirection : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private int? pointerId;
        private Vector2 direction;

        public Vector2 Movement => pointerId.HasValue ? direction : Vector2.zero;

        public void SetDirection(Vector2 value) => direction = value;

        public void OnPointerDown(PointerEventData data)
        {
            if (data.button == PointerEventData.InputButton.Left && !pointerId.HasValue)
                pointerId = data.pointerId;
        }

        public void OnPointerUp(PointerEventData data) => Release(data);
        public void OnPointerExit(PointerEventData data) => Release(data);

        private void OnDisable() => pointerId = null;

        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
                pointerId = null;
        }

        private void Release(PointerEventData data)
        {
            if (pointerId == data.pointerId)
                pointerId = null;
        }
    }
}
