using UnityEngine;

namespace TheLastSignal.Interaction
{
    /// <summary>Placeholder on-screen prompt. Replaced by the real UI in a later phase.</summary>
    [RequireComponent(typeof(PlayerInteractor))]
    public sealed class InteractionPromptUI : MonoBehaviour
    {
        PlayerInteractor interactor;
        GUIStyle style;

        void Awake() => interactor = GetComponent<PlayerInteractor>();

        void OnGUI()
        {
            if (GetComponent<TheLastSignal.Dialogue.DialogueRunner>().IsRunning) return;
            var text = interactor.Message ?? (interactor.Current != null ? "[E] " + interactor.Current.Prompt : null);
            if (text == null) return;

            style ??= new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Max(16, Screen.height / 32),
                normal = { textColor = new Color(0.8f, 0.95f, 1f) }
            };
            GUI.Label(new Rect(0f, Screen.height * 0.78f, Screen.width, 50f), text, style);
        }
    }
}
