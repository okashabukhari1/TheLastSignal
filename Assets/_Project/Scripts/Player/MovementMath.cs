using UnityEngine;

namespace TheLastSignal.Player
{
    public static class MovementMath
    {
        public static Vector3 CameraRelative(Vector2 input, float cameraYaw)
        {
            var clamped = Vector2.ClampMagnitude(input, 1f);
            return Quaternion.Euler(0f, cameraYaw, 0f) * new Vector3(clamped.x, 0f, clamped.y);
        }

        public static float TargetSpeed(Vector2 input, bool run, bool crouch, float walk, float runSpeed, float crouchSpeed)
        {
            if (input.sqrMagnitude < 0.0001f) return 0f;
            if (crouch) return crouchSpeed;
            return run ? runSpeed : walk;
        }

        public static float ClampPitch(float pitch, float min, float max) => Mathf.Clamp(pitch, min, max);
    }
}
