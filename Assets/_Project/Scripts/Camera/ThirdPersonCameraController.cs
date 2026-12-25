using TheLastSignal.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastSignal.CameraSystem
{
    /// <summary>Drives the pivot that the Cinemachine third-person camera follows.</summary>
    public sealed class ThirdPersonCameraController : MonoBehaviour
    {
        [SerializeField] PlayerMovement target;
        [SerializeField, Tooltip("Degrees per pixel of mouse movement")] float sensitivity = 0.1f;
        [SerializeField] bool invertY;
        [SerializeField] float minPitch = -35f;
        [SerializeField] float maxPitch = 60f;
        [SerializeField] float standingPivotHeight = 1.55f;
        [SerializeField] float crouchingPivotHeight = 1f;
        [SerializeField] float heightSmoothing = 10f;
        [SerializeField] bool lockCursor = true;

        float pivotHeight;
        bool cursorReleased;

        public float Yaw { get; private set; }
        public float Pitch { get; private set; }
        public float MinPitch => minPitch;
        public float MaxPitch => maxPitch;

        void Awake()
        {
            pivotHeight = standingPivotHeight;
            SetLook(target.transform.eulerAngles.y, 10f);
        }

        void OnEnable() => SetCursorLocked(lockCursor);
        void OnDisable() => SetCursorLocked(false);

        public void AddLook(Vector2 delta)
        {
            if (cursorReleased) return;
            var vertical = invertY ? delta.y : -delta.y;
            SetLook(Yaw + delta.x * sensitivity, Pitch + vertical * sensitivity);
        }

        public void SetLook(float yaw, float pitch)
        {
            Yaw = Mathf.Repeat(yaw, 360f);
            Pitch = MovementMath.ClampPitch(pitch, minPitch, maxPitch);
        }

        void Update()
        {
            if (!lockCursor) return;
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ReleaseCursor(true);
            else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ReleaseCursor(false);
        }

        void LateUpdate()
        {
            var height = target.IsCrouching ? crouchingPivotHeight : standingPivotHeight;
            pivotHeight = Mathf.Lerp(pivotHeight, height, 1f - Mathf.Exp(-heightSmoothing * Time.deltaTime));
            transform.SetPositionAndRotation(
                target.transform.position + Vector3.up * pivotHeight,
                Quaternion.Euler(Pitch, Yaw, 0f));
        }

        void ReleaseCursor(bool released)
        {
            cursorReleased = released;
            SetCursorLocked(!released);
        }

        static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
