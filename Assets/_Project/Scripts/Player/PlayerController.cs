using UnityEngine;

namespace SeguryOpenWorld
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float rotationSpeed = 12f;
        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private float jumpHeight = 1.5f;

        private CharacterController controller;
        private Transform cameraTransform;

        private Vector3 verticalVelocity;
        private Vector2 mobileInput;
        private bool jumpRequested;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        public void SetCameraTransform(Transform cameraRef)
        {
            cameraTransform = cameraRef;
        }

        private void Update()
        {
            Vector2 keyboardInput = ReadKeyboardInput();

            Vector2 input = keyboardInput.sqrMagnitude > 0.01f
                ? keyboardInput
                : mobileInput;

            input = Vector2.ClampMagnitude(input, 1f);

            Vector3 forward = cameraTransform != null
                ? cameraTransform.forward
                : transform.forward;

            forward.y = 0;

            if (forward.sqrMagnitude < 0.001f)
                forward = transform.forward;

            forward.Normalize();

            Vector3 right = Vector3.Cross(
                Vector3.up,
                forward
            ).normalized;

            Vector3 movement =
                right * input.x + forward * input.y;

            if (movement.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation =
                    Quaternion.LookRotation(movement);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
            }

            controller.Move(
                movement * moveSpeed * Time.deltaTime
            );

            if (controller.isGrounded && verticalVelocity.y < 0)
                verticalVelocity.y = -2f;

            if (jumpRequested && controller.isGrounded)
            {
                verticalVelocity.y =
                    Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            jumpRequested = false;

            verticalVelocity.y += gravity * Time.deltaTime;

            controller.Move(
                verticalVelocity * Time.deltaTime
            );
        }

        private Vector2 ReadKeyboardInput()
        {
            try
            {
                return new Vector2(
                    Input.GetAxis("Horizontal"),
                    Input.GetAxis("Vertical")
                );
            }
            catch (System.InvalidOperationException)
            {
                return Vector2.zero;
            }
        }

        public void SetMobileInput(Vector2 input)
        {
            mobileInput = Vector2.ClampMagnitude(input, 1f);
        }

        public void Jump()
        {
            jumpRequested = true;
        }
    }
}
