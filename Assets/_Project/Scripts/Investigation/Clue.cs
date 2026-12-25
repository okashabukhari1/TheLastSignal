using System;

namespace TheLastSignal.Investigation
{
    [Serializable]
    public class Clue
    {
        public string id;
        public string title;
        [UnityEngine.TextArea(2, 6)] public string text;

        public bool IsEmpty => string.IsNullOrEmpty(id);
    }

    /// <summary>Something that records a clue when the player interacts with it.</summary>
    public interface IClueSource
    {
        Clue Clue { get; }
    }
}
