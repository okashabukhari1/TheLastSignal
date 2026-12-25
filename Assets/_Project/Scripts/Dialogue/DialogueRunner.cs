using System.Collections.Generic;
using System.Linq;
using TheLastSignal.Investigation;
using TheLastSignal.Player;
using UnityEngine;

namespace TheLastSignal.Dialogue
{
    /// <summary>Plays a conversation: E advances, number keys pick a choice. Freezes the player meanwhile.</summary>
    [RequireComponent(typeof(PlayerInputHandler), typeof(Journal))]
    public sealed class DialogueRunner : MonoBehaviour
    {
        PlayerInputHandler input;
        Journal journal;
        Conversation conversation;
        Line line;
        readonly List<Choice> open = new List<Choice>();
        GUIStyle speakerStyle, textStyle;

        public bool IsRunning => line != null;
        public string Speaker => line?.speaker;
        public string Text => line?.text;
        public IReadOnlyList<string> Choices => open.Select(c => c.text).ToList();

        void Awake()
        {
            input = GetComponent<PlayerInputHandler>();
            journal = GetComponent<Journal>();
        }

        void Update()
        {
            if (IsRunning && input.ChoicePressed >= 0) Choose(input.ChoicePressed);
        }

        public void Begin(Conversation target)
        {
            conversation = target;
            input.Locked = true;
            Go(target.Start);
        }

        /// <summary>Moves on from a line without choices. A line with choices waits for a number key.</summary>
        public void Advance()
        {
            if (IsRunning && open.Count == 0) Go(line.next);
        }

        public void Choose(int index)
        {
            if (index >= 0 && index < open.Count) Go(open[index].next);
        }

        public void Stop()
        {
            if (!IsRunning) return;
            line = null;
            open.Clear();
            input.Locked = false;
        }

        void Go(int index)
        {
            if (index < 0 || index >= conversation.Lines.Length)
            {
                conversation.Heard = true;
                Stop();
                return;
            }

            line = conversation.Lines[index];
            journal.Add(line.clue);
            open.Clear();
            open.AddRange(line.choices.Where(c => string.IsNullOrEmpty(c.requiredClue) || journal.Has(c.requiredClue)));
        }

        void OnGUI()
        {
            if (!IsRunning) return;

            var size = Mathf.Max(16, Screen.height / 32);
            speakerStyle ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
            textStyle ??= new GUIStyle(GUI.skin.label) { wordWrap = true };
            speakerStyle.fontSize = textStyle.fontSize = size;

            var panel = new Rect(Screen.width * 0.1f, Screen.height * 0.6f, Screen.width * 0.8f, Screen.height * 0.36f);
            GUI.Box(panel, GUIContent.none);
            GUILayout.BeginArea(new Rect(panel.x + 20f, panel.y + 10f, panel.width - 40f, panel.height - 20f));
            GUILayout.Label(line.speaker, speakerStyle);
            GUILayout.Label(line.text, textStyle);
            for (var i = 0; i < open.Count; i++) GUILayout.Label((i + 1) + ". " + open[i].text, textStyle);
            if (open.Count == 0) GUILayout.Label("[E] Continue", textStyle);
            GUILayout.EndArea();
        }
    }
}
