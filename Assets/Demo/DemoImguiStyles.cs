using UnityEngine;

namespace SaveLayout.Demo
{
    /// <summary>
    /// Shared IMGUI styles for demo/playground overlays (F1 panels, etc.).
    /// Uses GUI.skin fonts — not OsOrBuiltinFont (that is uGUI Text only).
    /// For reliable KO in IMGUI, assign an embedded Font to these styles after Ensure.
    /// </summary>
    public sealed class DemoImguiStyles
    {
        public GUIStyle Title;
        public GUIStyle Content;
        public GUIStyle Sub;
        public GUIStyle Button;
        public GUIStyle Box;

        public void Ensure()
        {
            if (Title != null)
                return;

            Title = new GUIStyle(GUI.skin.label)
            {
                fontStyle = FontStyle.Bold,
                fontSize = 14,
                richText = true,
                wordWrap = true
            };
            Content = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                richText = true,
                wordWrap = true
            };
            Sub = new GUIStyle(GUI.skin.label)
            {
                fontStyle = FontStyle.Italic,
                fontSize = 11,
                richText = true,
                wordWrap = true
            };
            Button = new GUIStyle(GUI.skin.button)
            {
                fontStyle = FontStyle.Bold,
                fontSize = 14,
                alignment = TextAnchor.MiddleCenter
            };
            Box = new GUIStyle(GUI.skin.box)
            {
                fontStyle = FontStyle.Bold,
                fontSize = 14,
                richText = true
            };
        }
    }
}
