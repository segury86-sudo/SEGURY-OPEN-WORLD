using UnityEngine;

namespace SeguryOpenWorld
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0, 3, -6);
        [SerializeField] private float smoothSpeed = 8f;
        [SerializeField] private float sensitivity = 0.15f;

        private float yaw;
        private float pitch = 15f;

        private void Start()
        {
            if (target != null)
                yaw = target.eulerAngles.y;
        }

        public void AddLookInput(Vector2 delta)
        {
            yaw += delta.x * sensitivity;
            pitch -= delta.y * sensitivity;
            pitch = Mathf.Clamp(pitch, -10f, 65f);
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            Quaternion rotation =
                Quaternion.Euler(pitch, yaw, 0);

            Vector3 desiredPosition =
                target.position + rotation * offset;

            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                smoothSpeed * Time.deltaTime
            );

            transform.LookAt(
                target.position + Vector3.up * 1.5f
            );
        }
    }
}
