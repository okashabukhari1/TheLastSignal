using UnityEngine;

namespace TheLastSignal.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [Header("Speed (m/s)")]
        [SerializeField] float walkSpeed = 1.8f;
        [SerializeField] float runSpeed = 3.8f;
        [SerializeField] float crouchSpeed = 1f;

        [Header("Feel")]
        [SerializeField] float acceleration = 8f;
        [SerializeField] float deceleration = 10f;
        [SerializeField] float rotationSpeed = 540f;
        [SerializeField] float gravity = -15f;

        [Header("Crouch")]
        [SerializeField] float standingHeight = 1.8f;
        [SerializeField] float crouchingHeight = 1.1f;
        [SerializeField] LayerMask obstacleMask = ~0;

        CharacterController body;
        Vector3 planarVelocity;
        float verticalVelocity;

        public bool IsGrounded { get; private set; }
        public bool IsCrouching { get; private set; }
        public float CurrentSpeed { get; private set; }

        void Awake() => body = GetComponent<CharacterController>();

        public void Tick(Vector2 input, bool run, bool crouch, float cameraYaw, float deltaTime)
        {
            if (deltaTime <= 0f) return;
            UpdateCrouch(crouch);

            var direction = MovementMath.CameraRelative(input, cameraYaw);
            var speed = MovementMath.TargetSpeed(input, run, IsCrouching, walkSpeed, runSpeed, crouchSpeed);
            var target = direction.normalized * (speed * Mathf.Min(1f, direction.magnitude));
            var rate = target.sqrMagnitude > planarVelocity.sqrMagnitude ? acceleration : deceleration;
            planarVelocity = Vector3.MoveTowards(planarVelocity, target, rate * deltaTime);

            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), rotationSpeed * deltaTime);

            if (IsGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * deltaTime;

            var flags = body.Move((planarVelocity + Vector3.up * verticalVelocity) * deltaTime);
            IsGrounded = (flags & CollisionFlags.Below) != 0;

            var actual = body.velocity;
            actual.y = 0f;
            CurrentSpeed = actual.magnitude;
        }

        void UpdateCrouch(bool wanted)
        {
            if (wanted == IsCrouching) return;
            if (!wanted && !HasHeadroom()) return;

            IsCrouching = wanted;
            body.height = wanted ? crouchingHeight : standingHeight;
            body.center = Vector3.up * (body.height * 0.5f);
        }

        bool HasHeadroom()
        {
            var radius = body.radius * 0.95f;
            var bottom = transform.position + Vector3.up * crouchingHeight;
            var top = transform.position + Vector3.up * (standingHeight - radius);
            return !Physics.CheckCapsule(bottom, top, radius, obstacleMask, QueryTriggerInteraction.Ignore);
        }
    }
}
