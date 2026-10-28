using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace UltimaChamada.EditorTools
{
    // PAINEL-01/05: two buttons over PlazaPresentation; works in the Scene outside Play Mode, never saves or opens scenes.
    public sealed class PlazaPresentationWindow : EditorWindow
    {
        Label status;
        Button beforeButton, afterButton;

        [MenuItem("Aurora/Mapa/Before e After")]
        public static void Open()
        {
            var window = GetWindow<PlazaPresentationWindow>();
            window.titleContent = new GUIContent("Before / After");
            window.minSize = new Vector2(240, 110);
        }

        public void CreateGUI()
        {
            var root = rootVisualElement;
            root.style.paddingLeft = root.style.paddingRight = root.style.paddingTop = root.style.paddingBottom = 8;
            status = new Label { style = { whiteSpace = WhiteSpace.Normal, marginBottom = 6 } };
            var row = new VisualElement { style = { flexDirection = FlexDirection.Row } };
            beforeButton = new Button(() => Switch(false)) { text = "Before", style = { flexGrow = 1, height = 28 } };
            afterButton = new Button(() => Switch(true)) { text = "After", style = { flexGrow = 1, height = 28 } };
            row.Add(beforeButton); row.Add(afterButton);
            root.Add(status); root.Add(row);
            Refresh();
        }

        void OnEnable()
        {
            EditorApplication.playModeStateChanged += OnPlayMode;
            EditorApplication.hierarchyChanged += Refresh;
            Undo.undoRedoPerformed += Refresh;
        }

        void OnDisable()
        {
            EditorApplication.playModeStateChanged -= OnPlayMode;
            EditorApplication.hierarchyChanged -= Refresh;
            Undo.undoRedoPerformed -= Refresh;
        }

        void OnFocus() => Refresh();
        void OnPlayMode(PlayModeStateChange _) => Refresh();

        void Switch(bool after)
        {
            try
            {
                PlazaPresentation.Apply(PlazaPresentation.FindOpenScene(), after);
                SceneView.RepaintAll();
            }
            catch (InvalidOperationException error) { Debug.LogWarning(error.Message); }
            Refresh();
        }

        void Refresh()
        {
            if (status == null) return;
            string message; bool usable = false; string state = null;
            if (EditorApplication.isPlayingOrWillChangePlaymode) message = "Saia do Play Mode para trocar a apresentação.";
            else
            {
                var scene = PlazaPresentation.FindOpenScene();
                if (!scene.IsValid()) message = "Abra Assets/Scenes/PlazaTerrainV2Prototype.unity para usar o painel.";
                else
                {
                    try { state = PlazaPresentation.GetState(scene); usable = true; message = "Estado atual: " + state + ". Salve com Ctrl+S se quiser manter."; }
                    catch (InvalidOperationException error) { message = error.Message; }
                }
            }
            status.text = message;
            beforeButton.SetEnabled(usable && state != "Before");
            afterButton.SetEnabled(usable && state != "After");
        }
    }
}
