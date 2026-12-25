using UnityEngine;

namespace TheLastSignal.Interaction
{
    public sealed class Examinable : MonoBehaviour, IExaminable
    {
        [SerializeField] string title = "Station Log";
        [SerializeField, TextArea(3, 10)] string body = "";

        public string Prompt => "Read " + title;
        public string Title => title;
        public string Body => body;
        public string Interact(KeyRing keys) => null;
    }
}
