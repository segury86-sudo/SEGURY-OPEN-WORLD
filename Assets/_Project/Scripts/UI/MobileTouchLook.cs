using UnityEngine;
using UnityEngine.EventSystems;

namespace SeguryOpenWorld
{
    public class MobileTouchLook : MonoBehaviour, IDragHandler
    {
        private ThirdPersonCamera cameraController;

        public void Setup(ThirdPersonCamera cameraRef)
        {
            cameraController = cameraRef;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (cameraController != null)
                cameraController.AddLookInput(eventData.delta);
        }
    }
}
