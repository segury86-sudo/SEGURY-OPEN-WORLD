using UnityEngine;
using UnityEngine.EventSystems;

namespace SeguryOpenWorld
{
    public class MobileTouchLook : MonoBehaviour,
        IPointerDownHandler,
        IDragHandler,
        IPointerUpHandler
    {
        private ThirdPersonCamera cameraController;
        private int activePointerId = int.MinValue;

        public void Setup(ThirdPersonCamera cameraRef)
        {
            cameraController = cameraRef;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue)
                return;

            activePointerId = eventData.pointerId;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId)
                return;

            if (cameraController != null)
                cameraController.AddLookInput(eventData.delta);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == activePointerId)
                activePointerId = int.MinValue;
        }

        private void OnDisable()
        {
            activePointerId = int.MinValue;
        }
    }
}
