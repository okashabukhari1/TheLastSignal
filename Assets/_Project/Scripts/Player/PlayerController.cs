using TheLastSignal.CameraSystem;
using UnityEngine;

namespace TheLastSignal.Player
{
    [RequireComponent(typeof(PlayerInputHandler), typeof(PlayerMovement), typeof(PlayerAnimationController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] ThirdPersonCameraController cameraController;

        PlayerInputHandler input;
        PlayerMovement movement;
        PlayerAnimationController animationController;

        public bool IsGrounded => movement.IsGrounded;
        public bool IsCrouching => movement.IsCrouching;
        public float CurrentSpeed => movement.CurrentSpeed;

        void Awake()
        {
            input = GetComponent<PlayerInputHandler>();
            movement = GetComponent<PlayerMovement>();
            animationController = GetComponent<PlayerAnimationController>();
        }

        void Update()
        {
            cameraController.AddLook(input.Look);
            movement.Tick(input.Move, input.Run, input.Crouch, cameraController.Yaw, Time.deltaTime);
            animationController.Apply(movement.CurrentSpeed, movement.IsCrouching);
        }
    }
}
