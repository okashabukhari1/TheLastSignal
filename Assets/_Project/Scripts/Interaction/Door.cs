using UnityEngine;

namespace TheLastSignal.Interaction
{
    public sealed class Door : MonoBehaviour, IInteractable, ISaveable
    {
        [SerializeField] Transform panel;
        [SerializeField] string requiredCardId = "echo7-maintenance";
        [SerializeField] string requiredCardName = "Maintenance Access Card";
        [SerializeField] float openHeight = 2.4f;
        [SerializeField] float openSpeed = 2f;

        float raised;
        Vector3 closedPosition;

        public bool IsOpen { get; private set; }

        /// <summary>Empty once open, so the door stops being targeted.</summary>
        public string Prompt => IsOpen ? null : "Open door";

        public string SaveId => name;
        public bool SaveState => IsOpen;

        /// <summary>Jumps straight to the saved position, without the sliding motion.</summary>
        public void Restore(bool open)
        {
            IsOpen = open;
            raised = open ? openHeight : 0f;
            panel.localPosition = closedPosition + Vector3.up * raised;
        }

        void Awake() => closedPosition = panel.localPosition;

        public string Interact(KeyRing keys)
        {
            if (!string.IsNullOrEmpty(requiredCardId) && !keys.Has(requiredCardId))
                return "Locked. Requires: " + requiredCardName;

            IsOpen = true;
            return null;
        }

        void Update()
        {
            if (!IsOpen || raised >= openHeight) return;
            raised = Mathf.MoveTowards(raised, openHeight, openSpeed * Time.deltaTime);
            panel.localPosition = closedPosition + Vector3.up * raised;
        }
    }
}
