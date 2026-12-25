using UnityEngine;

namespace TheLastSignal.Interaction
{
    public sealed class AccessCardPickup : MonoBehaviour, IExaminable, ISaveable
    {
        [SerializeField] string cardId = "echo7-maintenance";
        [SerializeField] string displayName = "Maintenance Access Card";

        [SerializeField, TextArea(3, 10)] string description =
            "NEXUS Research Corporation\nECHO-7 Security Access\nOrbital Research Station\nIssued 2047";

        public string Prompt => "Take " + displayName;
        public string Title => displayName;
        public string Body => description;
        public string SaveId => name;
        public bool SaveState => !gameObject.activeSelf;
        public void Restore(bool taken) => gameObject.SetActive(!taken);

        public string Interact(KeyRing keys)
        {
            keys.Add(cardId);
            gameObject.SetActive(false);
            return displayName + " taken.";
        }
    }
}
