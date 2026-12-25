namespace TheLastSignal.Interaction
{
    /// <summary>A world object with one remembered on/off state. SaveId must be unique in the scene.</summary>
    public interface ISaveable
    {
        string SaveId { get; }
        bool SaveState { get; }
        void Restore(bool state);
    }
}
