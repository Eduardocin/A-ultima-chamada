#if UNITY_EDITOR
using System;
using NUnit.Framework;
using UltimaChamada.Player;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    public class PlazaNarrativeFoundationTests
    {
        [Test]
        public void DialogueSessionLocksPlayerAndCancellationReleasesControls()
        {
            var assembly = typeof(PlayerMovement).Assembly;
            var controllerType = assembly.GetType("UltimaChamada.Dialogue.DialogueController");
            var dataType = assembly.GetType("UltimaChamada.Dialogue.DialogueData");
            Assert.That(controllerType, Is.Not.Null, "NAR-03: dialogue module is not integrated");
            Assert.That(dataType, Is.Not.Null);
            var player = new GameObject("Narrative routing test");
            var controllerObject = new GameObject("Narrative session test");
            ScriptableObject data = null;
            try
            {
                player.SetActive(false);
                var movement = player.AddComponent<PlayerMovement>();
                var router = player.AddComponent<FoundationInputRouter>();
                var controller = controllerObject.AddComponent(controllerType);
                var serialized = new SerializedObject(router);
                var destination = serialized.FindProperty("dialogueController");
                Assert.That(destination, Is.Not.Null, "NAR-03: input router needs a dialogue destination");
                destination.objectReferenceValue = controller;
                serialized.FindProperty("movement").objectReferenceValue = movement;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                player.SetActive(true);
                // Ordinary MonoBehaviour lifecycle is not driven by an EditMode test.
                typeof(FoundationInputRouter).GetMethod("OnEnable", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(router, null);
                data = ScriptableObject.CreateInstance(dataType);
                dataType.GetMethod("Initialize").Invoke(data, new object[] { "Caio", new[] { "Primeira", "Segunda" } });
                Assert.That(controllerType.GetMethod("TryOpen").Invoke(controller, new object[] { data }), Is.True);
                Assert.That(movement.ControlEnabled, Is.False);
                router.HandleCancelPressed();
                Assert.That(controllerType.GetProperty("IsOpen").GetValue(controller), Is.False);
                Assert.That(movement.ControlEnabled, Is.True);
            }
            finally
            {
                var router = player.GetComponent<FoundationInputRouter>();
                if (router) typeof(FoundationInputRouter).GetMethod("OnDisable", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(router, null);
                Object.DestroyImmediate(player);
                Object.DestroyImmediate(controllerObject);
                if (data) Object.DestroyImmediate(data);
            }
        }
    }
}
#endif
