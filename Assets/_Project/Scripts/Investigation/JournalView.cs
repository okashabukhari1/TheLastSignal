using TheLastSignal.Dialogue;
using TheLastSignal.Interaction;
using TheLastSignal.Player;
using UnityEngine;

namespace TheLastSignal.Investigation
{
    /// <summary>Placeholder journal screen, toggled with Tab. Freezes the player while open.</summary>
    [RequireComponent(typeof(PlayerInputHandler), typeof(Journal))]
    public sealed class JournalView : MonoBehaviour
    {
        PlayerInputHandler input;
        Journal journal;
        ExamineViewer viewer;
        DialogueRunner dialogue;
        Vector2 scroll;
        GUIStyle titleStyle, textStyle;

        public bool IsOpen { get; private set; }

        void Awake()
        {
            input = GetComponent<PlayerInputHandler>();
            journal = GetComponent<Journal>();
            viewer = GetComponent<ExamineViewer>();
            dialogue = GetComponent<DialogueRunner>();
        }

        void Update()
        {
            if (!input.JournalPressed) return;
            if (IsOpen) Close();
            else if (!viewer.IsOpen && !dialogue.IsRunning) IsOpen = input.Locked = true;
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = input.Locked = false;
        }

        void OnGUI()
        {
            if (!IsOpen) return;

            var size = Mathf.Max(16, Screen.height / 32);
            titleStyle ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, wordWrap = true };
            textStyle ??= new GUIStyle(GUI.skin.label) { wordWrap = true };
            titleStyle.fontSize = textStyle.fontSize = size;

            var panel = new Rect(Screen.width * 0.15f, Screen.height * 0.1f, Screen.width * 0.7f, Screen.height * 0.8f);
            GUI.Box(panel, GUIContent.none);
            GUILayout.BeginArea(new Rect(panel.x + 24f, panel.y + 16f, panel.width - 48f, panel.height - 32f));
            GUILayout.Label("Investigation Journal   [Tab] Close", titleStyle);
            scroll = GUILayout.BeginScrollView(scroll);
            if (journal.Clues.Count == 0) GUILayout.Label("No clues yet.", textStyle);
            foreach (var clue in journal.Clues)
            {
                GUILayout.Space(size * 0.6f);
                GUILayout.Label(clue.title, titleStyle);
                GUILayout.Label(clue.text, textStyle);
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
