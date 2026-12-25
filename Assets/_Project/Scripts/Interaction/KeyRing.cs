using System.Collections.Generic;
using UnityEngine;

namespace TheLastSignal.Interaction
{
    /// <summary>Access cards the player carries. A full inventory is a later phase.</summary>
    public sealed class KeyRing : MonoBehaviour
    {
        readonly HashSet<string> cards = new HashSet<string>();

        public IEnumerable<string> Cards => cards;
        public void Clear() => cards.Clear();
        public void Add(string cardId) => cards.Add(cardId);
        public bool Has(string cardId) => cards.Contains(cardId);
    }
}
