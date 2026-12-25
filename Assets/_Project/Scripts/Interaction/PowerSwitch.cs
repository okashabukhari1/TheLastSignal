using UnityEngine;

namespace TheLastSignal.Interaction
{
    public sealed class PowerSwitch : MonoBehaviour, IInteractable
    {
        [SerializeField] Light[] lights;

        public bool IsOn { get; private set; }
        public string Prompt => IsOn ? "Cut power" : "Restore power";

        void Awake() => Apply();

        public string Interact(KeyRing keys)
        {
            IsOn = !IsOn;
            Apply();
            return IsOn ? "Power restored." : "Power off.";
        }

        void Apply()
        {
            foreach (var target in lights) target.enabled = IsOn;
        }
    }
}
