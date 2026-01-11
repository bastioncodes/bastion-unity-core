using UnityEngine;

namespace Bastion.Core.Utilities
{
    public sealed class DebugOverlayRenderer : MonoBehaviour
    {
        private GUIStyle _style;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void OnGUI()
        {
            // Create lazily when GUI is guaranteed to exist
            _style ??= new GUIStyle(GUIStyle.none)
            {
                fontSize = 24,
                alignment = TextAnchor.UpperRight,
            };

            const float padding = 10f;
            const float width = 400f;
            const float lineHeight = 20f;

            float y = padding;

            foreach (var entry in DebugOverlay.Entries)
            {
                GUI.Label(
                    new Rect(Screen.width - width - padding, y, width, lineHeight),
                    $"{entry.Key}: {entry.Value}",
                    _style
                );

                y += lineHeight;
            }
        }
    }
}