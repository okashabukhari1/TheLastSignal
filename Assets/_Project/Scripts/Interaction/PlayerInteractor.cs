using TheLastSignal.Dialogue;
using TheLastSignal.Investigation;
using TheLastSignal.Player;
using UnityEngine;

namespace TheLastSignal.Interaction
{
    /// <summary>Targets the nearest interactable in front of the player and runs it on the Interact key.</summary>
    [RequireComponent(typeof(PlayerInputHandler), typeof(KeyRing), typeof(ExamineViewer))]
    [RequireComponent(typeof(DialogueRunner), typeof(Journal), typeof(JournalView))]
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] float reach = 1.6f;
        [SerializeField, Range(-1f, 1f)] float facingThreshold = 0.5f;
        [SerializeField] float messageSeconds = 3f;

        readonly Collider[] nearby = new Collider[16];
        PlayerInputHandler input;
        KeyRing keys;
        ExamineViewer viewer;
        DialogueRunner dialogue;
        Journal journal;
        JournalView journalView;
        string message;
        float messageUntil;

        public IInteractable Current { get; private set; }
        public string Message => Time.time < messageUntil ? message : null;

        void Awake()
        {
            input = GetComponent<PlayerInputHandler>();
            keys = GetComponent<KeyRing>();
            viewer = GetComponent<ExamineViewer>();
            dialogue = GetComponent<DialogueRunner>();
            journal = GetComponent<Journal>();
            journalView = GetComponent<JournalView>();
        }

        void Update()
        {
            if (journalView.IsOpen)
            {
                Current = null;
                return;
            }

            if (dialogue.IsRunning)
            {
                Current = null;
                if (input.InteractPressed) dialogue.Advance();
                return;
            }

            if (viewer.IsOpen)
            {
                Current = null;
                if (input.InteractPressed) viewer.Close();
                return;
            }

            Current = FindTarget();
            if (Current == null || !input.InteractPressed) return;

            var feedback = Current.Interact(keys);
            if (Current is IExaminable subject && subject.Body != null) viewer.Show(subject.Title, subject.Body);
            if (Current is IClueSource source) journal.Add(source.Clue);
            if (Current is Conversation talk) dialogue.Begin(talk);
            if (string.IsNullOrEmpty(feedback)) return;
            message = feedback;
            messageUntil = Time.time + messageSeconds;
        }

        IInteractable FindTarget()
        {
            var mask = ~(1 << gameObject.layer);
            var origin = transform.position + Vector3.up;
            var eye = transform.position + Vector3.up * 1.4f;
            var count = Physics.OverlapSphereNonAlloc(origin, reach, nearby, mask, QueryTriggerInteraction.Collide);

            IInteractable best = null;
            var bestDistance = float.MaxValue;
            for (var i = 0; i < count; i++)
            {
                var candidate = nearby[i].GetComponentInParent<IInteractable>();
                if (candidate == null || string.IsNullOrEmpty(candidate.Prompt)) continue;

                var centre = nearby[i].bounds.center;
                var direction = centre - transform.position;
                direction.y = 0f;
                if (Vector3.Dot(transform.forward, direction.normalized) < facingThreshold) continue;

                if (Physics.Linecast(eye, centre, out var hit, mask, QueryTriggerInteraction.Ignore) &&
                    hit.collider.GetComponentInParent<IInteractable>() != candidate) continue;

                var distance = (centre - origin).sqrMagnitude;
                if (distance >= bestDistance) continue;
                best = candidate;
                bestDistance = distance;
            }
            return best;
        }
    }
}
