namespace TheLastSignal.Interaction
{
    public interface IInteractable
    {
        /// <summary>Text shown while the player targets this object.</summary>
        string Prompt { get; }

        /// <summary>Performs the action and returns feedback for the player, or null.</summary>
        string Interact(KeyRing keys);
    }
}
