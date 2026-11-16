#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.NPC;
using UltimaChamada.Player;
using UltimaChamada.UI;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    // Shared transient scene for presentation and keyboard integration, never saved as an asset.
    internal sealed class DialogueTestScene : IDisposable
    {
        private readonly List<Object> owned = new List<Object>();
        public readonly GameObject Player, NpcObject, CanvasObject, Panel, PromptPanel;
        public readonly DialogueController Controller;
        public readonly DialogueData Data;
        public readonly PlayerMovement Movement;
        public readonly PlayerInteraction Interaction;
        public readonly NpcInteractable Npc;
        public readonly DialogueView View;
        public readonly TMPro.TMP_Text SpeakerLabel, LineLabel;

        public DialogueTestScene()
        {
            var controllerObject = Own(new GameObject("Dialogue controller"));
            Controller = controllerObject.AddComponent<DialogueController>();
            Data = Own(ScriptableObject.CreateInstance<DialogueData>());
            Data.Initialize("Caio", new[] { "Primeira", "Segunda" });

            CanvasObject = Own(new GameObject("Dialogue UI test", typeof(RectTransform), typeof(Canvas)));
            CanvasObject.SetActive(false);
            CanvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = CanvasObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            Panel = Content("Dialogue panel", new Vector2(700f, 200f));
            SpeakerLabel = Label(Panel, "Speaker", new Vector2(0f, 50f));
            LineLabel = Label(Panel, "Line", new Vector2(0f, -20f));
            View = CanvasObject.AddComponent<DialogueView>();
            Assign(View, "dialogueController", Controller);
            Assign(View, "contentRoot", Panel);
            Assign(View, "speakerLabel", SpeakerLabel);
            Assign(View, "lineLabel", LineLabel);
            var instant = new SerializedObject(View); // UI02-TYPE: instant here; reveal has its own tests
            instant.FindProperty("charactersPerSecond").floatValue = 0f;
            instant.ApplyModifiedPropertiesWithoutUndo();
            PromptPanel = Content("Interaction prompt", new Vector2(400f, 60f));
            var prompt = CanvasObject.AddComponent<InteractionPromptView>();
            Assign(prompt, "contentRoot", PromptPanel);
            Assign(prompt, "label", Label(PromptPanel, "Prompt", Vector2.zero));
            CanvasObject.SetActive(true);
            Assert.That(Panel.activeSelf, Is.False, "The initial dialogue panel must hide before opening a session.");
            Assert.That(PromptPanel.activeSelf, Is.False);

            Player = Own(new GameObject("Dialogue player"));
            Player.SetActive(false);
            Player.transform.position = new Vector3(1000f, 1000f);
            Movement = Player.AddComponent<PlayerMovement>();
            Interaction = Player.AddComponent<PlayerInteraction>();
            Assign(Interaction, "interactionPoint", Player.transform);
            Assign(Interaction, "promptView", prompt);
            var settings = new SerializedObject(Interaction);
            settings.FindProperty("interactionLayers").intValue = 1 << 30;
            settings.ApplyModifiedPropertiesWithoutUndo();
            Player.SetActive(true);

            NpcObject = Own(new GameObject("Caio test"));
            NpcObject.SetActive(false);
            NpcObject.layer = 30;
            NpcObject.transform.position = new Vector3(1001f, 1000f);
            NpcObject.AddComponent<BoxCollider2D>();
            Npc = NpcObject.AddComponent<NpcInteractable>();
            Assign(Npc, "dialogueData", Data);
            Assign(Npc, "dialogueController", Controller);
            NpcObject.SetActive(true);
            Refresh();
        }

        public T Own<T>(T item) where T : Object { owned.Add(item); return item; }
        public void Refresh() { Physics2D.SyncTransforms(); Interaction.RefreshTarget(); }
        public static void Assign(Object component, string field, Object value)
        {
            var serialized = new SerializedObject(component);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private GameObject Content(string name, Vector2 size)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image));
            root.transform.SetParent(CanvasObject.transform, false);
            ((RectTransform)root.transform).sizeDelta = size;
            root.GetComponent<UnityEngine.UI.Image>().color = Color.black;
            root.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
            return root;
        }

        private TMPro.TMP_Text Label(GameObject parent, string name, Vector2 position)
        {
            var labelObject = new GameObject(name, typeof(RectTransform));
            labelObject.transform.SetParent(parent.transform, false);
            var rect = (RectTransform)labelObject.transform;
            rect.sizeDelta = new Vector2(((RectTransform)parent.transform).sizeDelta.x - 32f, 60f);
            rect.anchoredPosition = position;
            var label = labelObject.AddComponent<TMPro.TextMeshProUGUI>();
            label.font = TMPro.TMP_Settings.defaultFontAsset;
            Assert.That(label.font, Is.Not.Null);
            label.color = Color.white;
            label.fontSize = 28f;
            label.raycastTarget = false;
            return label;
        }

        public void Dispose()
        {
            for (var i = owned.Count - 1; i >= 0; i--)
                if (owned[i] != null) Object.DestroyImmediate(owned[i]);
        }
    }

    public class DialoguePresentationTests
    {
        private DialogueTestScene scene;
        [SetUp] public void SetUp() => scene = new DialogueTestScene();
        [TearDown] public void TearDown() => scene?.Dispose();

        [Test]
        public void NpcOpensThroughSharedInteraction()
        {
            Assert.That(scene.Interaction.CurrentTarget, Is.SameAs(scene.Npc));
            Assert.That(scene.Npc.Prompt, Is.EqualTo("Conversar"));
            Assert.That(scene.Interaction.TryInteract(), Is.True);
            Assert.That(scene.Controller.CurrentLine, Is.EqualTo("Primeira"));
            Assert.That(scene.Npc.CanInteract, Is.False);
            scene.Npc.Interact();
            Assert.That(scene.Controller.CurrentLine, Is.EqualTo("Primeira"));
            scene.Controller.Close();
            Assert.That(scene.Npc.CanInteract, Is.True);
        }

        [TestCase("data")] [TestCase("speaker")] [TestCase("controller")]
        [TestCase("controller-disabled")] [TestCase("npc-disabled")]
        public void InvalidNpcConfigurationIsSafe(string missing)
        {
            switch (missing)
            {
                case "data": scene.Data.Initialize("Caio", new string[0]); break;
                case "speaker": scene.Data.Initialize("  ", new[] { "Primeira" }); break;
                case "controller": DialogueTestScene.Assign(scene.Npc, "dialogueController", null); break;
                case "controller-disabled": scene.Controller.enabled = false; break;
                case "npc-disabled": scene.Npc.enabled = false; break;
            }
            Assert.That(scene.Npc.CanInteract, Is.False);
            Assert.DoesNotThrow(scene.Npc.Interact);
            Assert.That(scene.Controller.IsOpen, Is.False);
            scene.Controller.enabled = true;
            scene.Npc.enabled = true;
            scene.Data.Initialize("Caio", new[] { "Primeira", "Segunda" });
            DialogueTestScene.Assign(scene.Npc, "dialogueController", scene.Controller);
            Assert.That(scene.Interaction.TryInteract(), Is.True);
            Assert.That(scene.Controller.IsOpen, Is.True);
        }

        [Test]
        public void ViewPresentsAndHidesCurrentLine()
        {
            scene.Controller.TryOpen(scene.Data);
            Assert.That(scene.Panel.activeSelf, Is.True);
            Assert.That(scene.SpeakerLabel.text, Is.EqualTo("Caio"));
            Assert.That(scene.LineLabel.text, Is.EqualTo("Primeira"));
            scene.Controller.Advance();
            Assert.That(scene.LineLabel.text, Is.EqualTo("Segunda"));
            scene.Controller.Close();
            Assert.That(scene.Panel.activeSelf, Is.False);
            scene.Controller.TryOpen(scene.Data);
            Assert.That(scene.LineLabel.text, Is.EqualTo("Primeira"));
            var unconfigured = scene.CanvasObject.AddComponent<DialogueView>();
            Assert.DoesNotThrow(() => unconfigured.ShowLine("Caio", "Primeira"));
            Assert.DoesNotThrow(unconfigured.Hide);
        }

        [Test]
        public void ViewEnableSynchronizesOpenSession()
        {
            scene.View.enabled = false;
            var calls = 0;
            scene.Controller.LineChanged += (_, __) => calls++;
            scene.Controller.TryOpen(scene.Data);
            scene.Controller.Advance();
            Assert.That(scene.Panel.activeSelf, Is.False);
            for (var i = 0; i < 3; i++)
            {
                scene.View.enabled = true;
                Assert.That(scene.Panel.activeSelf, Is.True);
                Assert.That(scene.LineLabel.text, Is.EqualTo("Segunda"));
                scene.View.enabled = false;
                Assert.That(scene.Controller.IsOpen, Is.True);
                Assert.That(scene.Panel.activeSelf, Is.False);
            }
            scene.View.enabled = true;
            scene.Controller.Advance();
            Assert.That(scene.Panel.activeSelf, Is.False);
            Assert.That(calls, Is.EqualTo(2));
        }

        [TestCase(false)] [TestCase(true)]
        public void NpcOrDataDestroyedAfterOpenDoesNotBreakSession(bool destroyData)
        {
            scene.Npc.Interact();
            Object.DestroyImmediate(destroyData ? (Object)scene.Data : scene.NpcObject);
            scene.Controller.Advance();
            Assert.That(scene.LineLabel.text, Is.EqualTo("Segunda"));
            scene.Controller.Advance();
            Assert.That(scene.Controller.IsOpen, Is.False);
            Assert.That(scene.Panel.activeSelf, Is.False);
        }
    }
}
#endif
