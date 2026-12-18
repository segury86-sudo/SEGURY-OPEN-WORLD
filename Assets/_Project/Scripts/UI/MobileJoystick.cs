using UnityEngine;
using UnityEngine.EventSystems;

namespace SeguryOpenWorld
{
    public class MobileJoystick : MonoBehaviour,
        IPointerDownHandler,
        IDragHandler,
        IPointerUpHandler
    {
        [Header("Joystick")]
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private float handleRange = 65f;

        public Vector2 Input { get; private set; }

        private int activePointerId = int.MinValue;

        public void Setup(RectTransform baseRect, RectTransform handleRect)
        {
            background = baseRect;
            handle = handleRect;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue)
                return;

            activePointerId = eventData.pointerId;
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId)
                return;

            if (background == null || handle == null)
                return;

            Vector2 localPoint;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background,
                eventData.position,
                eventData.pressEventCamera,
                out localPoint))
                return;

            Vector2 radius = background.rect.size * 0.5f;

            if (radius.x <= 0 || radius.y <= 0)
                return;

            Input = new Vector2(
                localPoint.x / radius.x,
                localPoint.y / radius.y
            );

            Input = Vector2.ClampMagnitude(Input, 1f);

            handle.anchoredPosition = Input * handleRange;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId)
                return;

            Input = Vector2.zero;
            activePointerId = int.MinValue;

            if (handle != null)
                handle.anchoredPosition = Vector2.zero;
        }

        private void OnDisable()
        {
            Input = Vector2.zero;
            activePointerId = int.MinValue;

            if (handle != null)
                handle.anchoredPosition = Vector2.zero;
        }
    }
}
