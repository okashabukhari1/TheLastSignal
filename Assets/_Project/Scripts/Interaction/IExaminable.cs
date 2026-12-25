namespace TheLastSignal.Interaction
{
    /// <summary>Interacting with one of these opens the examine view.</summary>
    public interface IExaminable : IInteractable
    {
        string Title { get; }
        string Body { get; }
    }
}
