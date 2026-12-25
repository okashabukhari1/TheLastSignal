using System.Collections.Generic;
using UnityEngine;

namespace TheLastSignal.Investigation
{
    /// <summary>Clues found so far, in the order they were found.</summary>
    public sealed class Journal : MonoBehaviour
    {
        readonly List<Clue> clues = new List<Clue>();

        public IReadOnlyList<Clue> Clues => clues;

        public bool Add(Clue clue)
        {
            if (clue == null || clue.IsEmpty || Has(clue.id)) return false;
            clues.Add(clue);
            return true;
        }

        public bool Has(string id) => clues.Exists(c => c.id == id);
        public void Clear() => clues.Clear();
    }
}
