using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastSignal.Player
{
    public sealed class PlayerInputHandler : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;

        InputActionMap map;
        InputAction move, look, run, crouch, interact;

        public Vector2 Move => move.ReadValue<Vector2>();
        public Vector2 Look => look.ReadValue<Vector2>();
        public bool Run => run.IsPressed();
        public bool Crouch => crouch.IsPressed();
        public bool InteractPressed => interact.WasPressedThisFrame();

        void Awake()
        {
            map = actions.FindActionMap("Player", true);
            move = map.FindAction("Move", true);
            look = map.FindAction("Look", true);
            run = map.FindAction("Run", true);
            crouch = map.FindAction("Crouch", true);
            interact = map.FindAction("Interact", true);
        }

        void OnEnable() => map.Enable();
        void OnDisable() => map.Disable();
    }
}
