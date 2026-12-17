using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EnglishAdventure.Presentation
{
    // Reuse the button shadow so the focus cue never changes the layout or hit area.
    internal sealed class FocusEdge : MonoBehaviour, ISelectHandler, IDeselectHandler
    {
        private Shadow edge;
        private Color original, focus;
        private Vector2 offset;

        internal void Bind(Shadow shadow, Color color)
        {
            edge = shadow;
            original = edge.effectColor;
            offset = edge.effectDistance;
            focus = color;
        }

        public void OnSelect(BaseEventData data)
        {
            edge.effectColor = focus;
            edge.effectDistance = new Vector2(-4, 0);
        }

        public void OnDeselect(BaseEventData data) => Restore();
        private void OnDisable() => Restore();

        private void Restore()
        {
            if (edge == null) return;
            edge.effectColor = original;
            edge.effectDistance = offset;
        }
    }
}
