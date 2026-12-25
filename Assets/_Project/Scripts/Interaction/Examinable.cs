using TheLastSignal.Investigation;
using UnityEngine;

namespace TheLastSignal.Interaction
{
    public sealed class Examinable : MonoBehaviour, IExaminable, IClueSource
    {
        [SerializeField] string title = "Station Log";
        [SerializeField, TextArea(3, 10)] string body = "";
        [SerializeField] Clue clue = new Clue();
        [SerializeField, Tooltip("Optional: dead until this switch is on")] PowerSwitch requiredPower;

        /// <summary>Nothing to record or show while unpowered.</summary>
        public Clue Clue => Dead ? null : clue;

        public string Prompt => "Read " + title;
        bool Dead => requiredPower != null && !requiredPower.IsOn;
        public string Title => title;
        public string Body => Dead ? null : body;
        public string Interact(KeyRing keys) => Dead ? "No power." : null;
    }
}
