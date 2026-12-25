using TheLastSignal.Player;
using UnityEngine;

namespace TheLastSignal.Interaction
{
    /// <summary>Placeholder reading panel. Freezes the player while open.</summary>
    [RequireComponent(typeof(PlayerInputHandler))]
    public sealed class ExamineViewer : MonoBehaviour
    {
        PlayerInputHandler input;
        GUIStyle titleStyle, bodyStyle;

        public bool IsOpen { get; private set; }
        public string Title { get; private set; }
        public string Body { get; private set; }

        void Awake() => input = GetComponent<PlayerInputHandler>();

        public void Show(string title, string body)
        {
            Title = title;
            Body = body;
            IsOpen = input.Locked = true;
        }

        public void Close() => IsOpen = input.Locked = false;

        void OnGUI()
        {
            if (!IsOpen) return;

            var size = Mathf.Max(16, Screen.height / 30);
            titleStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperCenter, fontStyle = FontStyle.Bold };
            bodyStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperCenter, wordWrap = true };
            titleStyle.fontSize = size + 6;
            bodyStyle.fontSize = size;

            var panel = new Rect(Screen.width * 0.2f, Screen.height * 0.2f, Screen.width * 0.6f, Screen.height * 0.6f);
            GUI.Box(panel, GUIContent.none);
            GUI.Label(new Rect(panel.x, panel.y + 20f, panel.width, size * 2f), Title, titleStyle);
            GUI.Label(new Rect(panel.x + 24f, panel.y + size * 2f + 30f, panel.width - 48f, panel.height), Body, bodyStyle);
            GUI.Label(new Rect(panel.x, panel.yMax - size * 2f, panel.width, size * 2f), "[E] Close", bodyStyle);
        }
    }
}
