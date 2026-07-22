using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
    public sealed class CameraFollow : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField]
        private Transform target;


        [Header("Follow")]
        [SerializeField]
        private float smoothTime = 0.15f;


        [Header("Offset")]
        [SerializeField]
        private Vector3 offset = new(0f, 0f, -10f);


        [Header("Movement")]
        [SerializeField]
        private float moveSpeed = 10f;


        [Header("Mouse Drag")]
        [SerializeField]
        private float dragSpeed = 0.02f;

        private Vector3 velocity;

        private Vector2 lastMousePosition;

        private bool isDragging;

        private void LateUpdate()
        {
            HandleKeyboardMovement();
            HandleMouseDrag();

            FollowTarget();
        }

        private void HandleKeyboardMovement()
        {
            if (Keyboard.current == null)
                return;


            Vector2 input = Vector2.zero;


            if (Keyboard.current.wKey.isPressed)
                input.y += 1f;

            if (Keyboard.current.sKey.isPressed)
                input.y -= 1f;

            if (Keyboard.current.dKey.isPressed)
                input.x += 1f;

            if (Keyboard.current.aKey.isPressed)
                input.x -= 1f;


            if (input == Vector2.zero)
                return;


            Vector3 movement = new(
                input.x,
                input.y,
                0f
            );


            transform.position +=
                movement.normalized *
                (moveSpeed * Time.deltaTime);


            DisableFollow();
        }
        private void HandleMouseDrag()
        {
            if (Mouse.current == null)
                return;


            Vector2 mousePosition =
                Mouse.current.position.ReadValue();


            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                isDragging = true;
                lastMousePosition = mousePosition;
            }


            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                isDragging = false;
            }


            if (!isDragging)
                return;


            Vector2 delta =
                lastMousePosition -
                mousePosition;


            transform.position +=
                new Vector3(
                    delta.x,
                    delta.y,
                    0f
                ) *
                dragSpeed;


            lastMousePosition = mousePosition;

            DisableFollow();
        }
        private void FollowTarget()
        {
            if (target == null)
                return;


            Vector3 targetPosition =
                target.position + offset;


            transform.position =
                Vector3.SmoothDamp(
                    transform.position,
                    targetPosition,
                    ref velocity,
                    smoothTime
                );
        }


        private void DisableFollow()
        {
            target = null;
        }

        /// <summary>
        /// 카메라 추적 대상 변경
        /// </summary>
        public void SetTarget(Transform target)
        {
            this.target = target;
        }


        /// <summary>
        /// 카메라 추적 해제
        /// </summary>
        public void ClearTarget()
        {
            target = null;
        }

    }
}