using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGWindowOverlay
    {
        public enum WindowState
        {
            None,
            EnteringPlayMode,
            EnteringEditMode,
            BuildingPlayer,
            Loading,
            Saving
        }
        
        private WindowState state;
        private readonly EditorWindow window;

        private static Texture2D overlayTexture;

        private static Texture2D OverlayTexture => BGEditorUtility.Texture1X1(ref overlayTexture, () => new Color(0, 0, 0, .5f));

        public WindowState State
        {
            get => state;
            set => state = value;
        }

        public BGWindowOverlay(EditorWindow window) => this.window = window;

        public bool BeforeGui()
        {
            switch (state)
            {
                case WindowState.EnteringPlayMode:
                    ShowOverlay("Entering playmode...");
                    return true;
                case WindowState.EnteringEditMode:
                    ShowOverlay("Exiting playmode...");
                    return true;
                case WindowState.BuildingPlayer:
                    ShowOverlay("Building player...");
                    return true;
            }
            return false;
        }
        
        private void ShowOverlay(string message)
        {
            var pos = window.position;
            GUI.DrawTexture(new Rect(0, 0, pos.width, pos.height), OverlayTexture);
            var style = new GUIStyle { fontSize = 60, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            var size = style.CalcSize(new GUIContent(message));
            Vector2 origin;
            if (pos.width <= size.x) origin.x = 0;
            else origin.x = (pos.width - size.x) * .5f;
            if (pos.height <= size.y) origin.y = 0;
            else origin.y = (pos.height - size.y) * .5f;
            GUI.Label(new Rect(origin, size), message, style);
        }

        public void ShowSaveLoadState()
        {
            switch (state)
            {
                case WindowState.Loading:
                    ShowOverlay("Loading...");
                    break;
                case WindowState.Saving:
                    ShowOverlay("Saving...");
                    break;
            }
        }
    }
}