using System;
using TheLastSignal.Interaction;
using TheLastSignal.Investigation;
using UnityEngine;

namespace TheLastSignal.Dialogue
{
    [Serializable]
    public class Choice
    {
        public string text;
        public int next = -1;
        [Tooltip("Hidden until this clue is in the journal")] public string requiredClue;
    }

    [Serializable]
    public class Line
    {
        public string speaker;
        [TextArea(2, 5)] public string text;
        [Tooltip("Next line when there are no choices; -1 ends")] public int next = -1;
        public Choice[] choices = Array.Empty<Choice>();
        public Clue clue = new Clue();
    }

    /// <summary>A character or terminal to talk to. Plays from line 0 once, then from repeatStart.</summary>
    public sealed class Conversation : MonoBehaviour, IInteractable, ISaveable
    {
        [SerializeField] string displayName = "ARIA";
        [SerializeField] Line[] lines = Array.Empty<Line>();
        [SerializeField] int repeatStart;

        public bool Heard { get; set; }
        public Line[] Lines => lines;
        public int Start => Heard ? repeatStart : 0;

        public string Prompt => "Talk to " + displayName;
        public string Interact(KeyRing keys) => null;
        public string SaveId => name;
        public bool SaveState => Heard;
        public void Restore(bool heard) => Heard = heard;
    }
}
