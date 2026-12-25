using UnityEngine;

namespace TheLastSignal.Interaction
{
    public sealed class AccessCardPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] string cardId = "echo7-maintenance";
        [SerializeField] string displayName = "Maintenance Access Card";

        public string Prompt => "Take " + displayName;

        public string Interact(KeyRing keys)
        {
            keys.Add(cardId);
            gameObject.SetActive(false);
            return displayName + " taken.";
        }
    }
}
