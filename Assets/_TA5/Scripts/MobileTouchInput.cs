using UnityEngine;
using UnityEngine.EventSystems;

namespace TA5
{
    /// <summary>Joystick tactil en pantalla (mover). Valor entre -1 y 1 en X (lateral) e Y (adelante/atras).</summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform background;
        public RectTransform handle;
        public float radius = 90f;
        public Vector2 Value { get; private set; }

        public void OnPointerDown(PointerEventData e) { OnDrag(e); }

        public void OnDrag(PointerEventData e)
        {
            Vector2 local;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(background, e.position, e.pressEventCamera, out local))
            {
                Vector2 v = Vector2.ClampMagnitude(local, radius);
                if (handle != null) handle.anchoredPosition = v;
                Value = v / radius;
            }
        }

        public void OnPointerUp(PointerEventData e)
        {
            Value = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
        }
    }

    /// <summary>Zona tactil para orientar la camara arrastrando el dedo (mitad derecha de la pantalla).</summary>
    public class LookPad : MonoBehaviour, IDragHandler
    {
        Vector2 accumulated;
        public void OnDrag(PointerEventData e) { accumulated += e.delta; }
        public Vector2 ConsumeDelta() { Vector2 d = accumulated; accumulated = Vector2.zero; return d; }
    }
}
