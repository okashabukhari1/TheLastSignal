using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastSignal.Player
{
    public sealed class PlayerInputHandler : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;

        InputActionMap map;
        InputAction move, look, run, crouch, interact, save, load, journal;
        readonly InputAction[] choices = new InputAction[3];

        /// <summary>Freezes movement and camera while a full-screen view is open.</summary>
        public bool Locked { get; set; }

        public Vector2 Move => Locked ? Vector2.zero : move.ReadValue<Vector2>();
        public Vector2 Look => Locked ? Vector2.zero : look.ReadValue<Vector2>();
        public bool Run => !Locked && run.IsPressed();
        public bool Crouch => crouch.IsPressed();
        public bool InteractPressed => interact.WasPressedThisFrame();
        public bool SavePressed => save.WasPressedThisFrame();
        public bool LoadPressed => load.WasPressedThisFrame();
        public bool JournalPressed => journal.WasPressedThisFrame();

        /// <summary>Zero-based index of the dialogue choice key pressed this frame, or -1.</summary>
        public int ChoicePressed
        {
            get
            {
                for (var i = 0; i < choices.Length; i++)
                    if (choices[i].WasPressedThisFrame()) return i;
                return -1;
            }
        }

        void Awake()
        {
            map = actions.FindActionMap("Player", true);
            move = map.FindAction("Move", true);
            look = map.FindAction("Look", true);
            run = map.FindAction("Run", true);
            crouch = map.FindAction("Crouch", true);
            interact = map.FindAction("Interact", true);
            save = map.FindAction("Save", true);
            load = map.FindAction("Load", true);
            journal = map.FindAction("Journal", true);
            for (var i = 0; i < choices.Length; i++) choices[i] = map.FindAction("Choice" + (i + 1), true);
        }

        void OnEnable() => map.Enable();
        void OnDisable() => map.Disable();
    }
}
