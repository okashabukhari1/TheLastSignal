using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheLastSignal.CameraSystem;
using TheLastSignal.Dialogue;
using TheLastSignal.Investigation;
using TheLastSignal.Player;
using UnityEngine;

namespace TheLastSignal.Interaction
{
    /// <summary>One save slot: player position, view direction, cards and world states. F5 saves, F9 loads.</summary>
    [RequireComponent(typeof(PlayerInputHandler), typeof(KeyRing))]
    public sealed class SaveSystem : MonoBehaviour
    {
        [Serializable] class Entry { public string id; public bool state; }

        [Serializable] class Data
        {
            public int version = 1;
            public Vector3 position;
            public float yaw, pitch;
            public List<string> cards = new List<string>();
            public List<Entry> world = new List<Entry>();
            public List<Clue> clues = new List<Clue>();
        }

        PlayerInputHandler input;
        KeyRing keys;

        public string FilePath { get; set; }

        void Awake()
        {
            input = GetComponent<PlayerInputHandler>();
            keys = GetComponent<KeyRing>();
            FilePath = Path.Combine(Application.persistentDataPath, "save.json");
        }

        void Update()
        {
            if (input.SavePressed) Save();
            else if (input.LoadPressed) Load();
        }

        public void Save()
        {
            var view = FindAnyObjectByType<ThirdPersonCameraController>();
            var data = new Data { position = transform.position, yaw = view.Yaw, pitch = view.Pitch };
            data.cards.AddRange(keys.Cards);
            if (TryGetComponent<Journal>(out var journal)) data.clues.AddRange(journal.Clues);
            data.world.AddRange(Saveables().Select(s => new Entry { id = s.SaveId, state = s.SaveState }));

            // Write beside the old file first, so a crash cannot leave a half-written save.
            var temporary = FilePath + ".tmp";
            File.WriteAllText(temporary, JsonUtility.ToJson(data));
            File.Delete(FilePath);
            File.Move(temporary, FilePath);
        }

        public bool Load()
        {
            if (!File.Exists(FilePath)) return false;

            Data data;
            try { data = JsonUtility.FromJson<Data>(File.ReadAllText(FilePath)); }
            catch (ArgumentException e)
            {
                Debug.Log("Save file ignored, not readable: " + e.Message);
                return false;
            }
            if (data == null || data.version != 1) return false;

            var body = GetComponent<CharacterController>();
            body.enabled = false;
            transform.position = data.position;
            body.enabled = true;
            FindAnyObjectByType<ThirdPersonCameraController>().SetLook(data.yaw, data.pitch);

            keys.Clear();
            data.cards.ForEach(keys.Add);

            if (TryGetComponent<Journal>(out var journal))
            {
                journal.Clear();
                data.clues.ForEach(c => journal.Add(c));
            }

            var states = data.world.ToDictionary(e => e.id, e => e.state);
            foreach (var target in Saveables())
                if (states.TryGetValue(target.SaveId, out var state)) target.Restore(state);

            if (TryGetComponent<ExamineViewer>(out var viewer) && viewer.IsOpen) viewer.Close();
            if (TryGetComponent<DialogueRunner>(out var dialogue)) dialogue.Stop();
            if (TryGetComponent<JournalView>(out var journalView)) journalView.Close();
            return true;
        }

        // Includes inactive objects: a taken card is disabled.
        static IEnumerable<ISaveable> Saveables() =>
            FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include).OfType<ISaveable>();
    }
}
