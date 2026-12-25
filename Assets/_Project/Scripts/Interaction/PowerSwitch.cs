using UnityEngine;

namespace TheLastSignal.Interaction
{
    public sealed class PowerSwitch : MonoBehaviour, IInteractable, ISaveable
    {
        [SerializeField] Light[] lights;
        [SerializeField, Tooltip("Optional visual, turned when the power is on")] Transform lever;

        [SerializeField] Vector3 leverTurn = new Vector3(-70f, 0f, 0f);

        Quaternion leverRest;

        public bool IsOn { get; private set; }
        public string Prompt => IsOn ? "Cut power" : "Restore power";

        public string SaveId => name;
        public bool SaveState => IsOn;

        public void Restore(bool on)
        {
            IsOn = on;
            Apply();
        }

        void Awake()
        {
            if (lever != null) leverRest = lever.localRotation;
            Apply();
        }

        public string Interact(KeyRing keys)
        {
            IsOn = !IsOn;
            Apply();
            return IsOn ? "Power restored." : "Power off.";
        }

        void Apply()
        {
            foreach (var target in lights) target.enabled = IsOn;
            if (lever != null) lever.localRotation = IsOn ? leverRest * Quaternion.Euler(leverTurn) : leverRest;
        }
    }
}
