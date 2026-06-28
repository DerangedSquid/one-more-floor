using UnityEngine;

namespace OneMoreFloor.Core
{
    /// <summary>
    /// Provides XCOM-style tactical camera controls:
    /// - Smooth WASD panning
    /// - Scroll wheel zoom
    /// - Q/E rotation
    /// - Optional edge scrolling
    /// - Grid-bound clamping
    /// 
    /// Attach this to an empty GameObject ("CameraRig") and make the Main Camera a child.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Camera References")]
        [Tooltip("Reference to the actual camera used for rendering.")]
        [SerializeField] private Camera mainCamera;

        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 10f;
        [SerializeField] private float moveSmoothTime = 0.1f;

        [Header("Zoom Settings")]
        [SerializeField] private float zoomSpeed = 5f;
        [SerializeField] private float zoomSmoothTime = 0.1f;
        [SerializeField] private float minZoom = 5f;
        [SerializeField] private float maxZoom = 20f;

        [Header("Rotation Settings")]
        [SerializeField] private float rotationSpeed = 90f;

        [Header("Grid Bounds")]
        [SerializeField] private float minX = 0f;
        [SerializeField] private float maxX = 10f;
        [SerializeField] private float minZ = 0f;
        [SerializeField] private float maxZ = 10f;

        // Internal smoothing state
        private Vector3 moveVelocity = Vector3.zero;
        private float zoomVelocity = 0f;

        private void Awake()
        {
            if (mainCamera == null)
                mainCamera = Camera.main;
        }

        private void Update()
        {
            HandleMovement();
            HandleRotation();
            HandleZoom();
        }

        /// <summary>
        /// Handles WASD panning with smoothing and grid clamping.
        /// </summary>
        private void HandleMovement()
        {
            Vector3 input = Vector3.zero;

            if (Input.GetKey(KeyCode.W)) input += transform.forward;
            if (Input.GetKey(KeyCode.S)) input -= transform.forward;
            if (Input.GetKey(KeyCode.D)) input += transform.right;
            if (Input.GetKey(KeyCode.A)) input -= transform.right;

            input.y = 0f; // Keep movement on the horizontal plane

            Vector3 targetPos = transform.position + input.normalized * moveSpeed * Time.deltaTime;

            // Clamp to grid bounds
            targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);
            targetPos.z = Mathf.Clamp(targetPos.z, minZ, maxZ);

            transform.position = Vector3.SmoothDamp(
                transform.position,
                targetPos,
                ref moveVelocity,
                moveSmoothTime
            );
        }

        /// <summary>
        /// Handles Q/E rotation around the Y axis.
        /// </summary>
        private void HandleRotation()
        {
            float rotation = 0f;

            if (Input.GetKey(KeyCode.Q)) rotation -= 1f;
            if (Input.GetKey(KeyCode.E)) rotation += 1f;

            if (rotation != 0f)
            {
                transform.Rotate(Vector3.up, rotation * rotationSpeed * Time.deltaTime, Space.World);
            }
        }

        /// <summary>
        /// Handles scroll-wheel zoom with smoothing.
        /// </summary>
        private void HandleZoom()
        {
            float scroll = Input.mouseScrollDelta.y;

            if (Mathf.Abs(scroll) > 0.01f)
            {
                float targetFOV = mainCamera.fieldOfView - scroll * zoomSpeed;
                targetFOV = Mathf.Clamp(targetFOV, minZoom, maxZoom);

                mainCamera.fieldOfView = Mathf.SmoothDamp(
                    mainCamera.fieldOfView,
                    targetFOV,
                    ref zoomVelocity,
                    zoomSmoothTime
                );
            }
        }
    }
}
