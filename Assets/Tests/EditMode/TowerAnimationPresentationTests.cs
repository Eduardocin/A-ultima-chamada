using System;
using NUnit.Framework;
using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.Tests
{
    public class TowerAnimationPresentationTests : TowerSpriteSequenceTests
    {
        private Component presentation;
        private InvestigationState state;
        private MemoryData memory;
        private Array sequences;
        private MemoryData MakeMemory(string id)
        {
            var clue = Own(ScriptableObject.CreateInstance<ClueData>());
            clue.Initialize(id + "_clue", "Pista", "Descrição", "Fragmento");
            var data = Own(ScriptableObject.CreateInstance<MemoryData>());
            data.Initialize(id, "Memória", "helena", new[] { clue }, "Reconstruída", "Aberta");
            return data;
        }
        private void Recover(MemoryData data)
        {
            state.DiscoverMemory(data);
            foreach (var clue in data.RequiredClues) state.DiscoverClue(clue);
            Assert.That(state.TryReconstruct(data, "helena"), Is.True);
        }
        [SetUp] public void SetUpPresentation()
        {
            Call(sequence, "Configure", renderer, frames, 4f, 0f);
            var root = Own(new GameObject("Presentation"));
            state = root.AddComponent<InvestigationState>();
            memory = MakeMemory("tower_test");
            presentation = Add(root, "TowerAnimationPresentation");
            sequences = Array.CreateInstance(sequence.GetType(), 1);
            sequences.SetValue(sequence, 0);
            Call(presentation, "Configure", state, memory, sequences);
        }
        [Test] public void Before_HidesAllSequences()
        {
            Call(presentation, "EvaluateAt", 1f);
            Assert.That(renderer.enabled, Is.False);
        }
        [Test] public void Recovery_StartsAfterWithoutMovingSupports()
        {
            node.transform.localPosition = new Vector3(3, 4, 0);
            Recover(memory);
            Assert.That(renderer.enabled, Is.True);
            Assert.That(renderer.sprite, Is.SameAs(frames[0]));
            Call(presentation, "EvaluateAt", .5f);
            Assert.That(renderer.sprite, Is.SameAs(frames[2]));
            Assert.That(node.transform.localPosition, Is.EqualTo(new Vector3(3, 4, 0)));
            Assert.That(node.transform.localRotation, Is.EqualTo(Quaternion.identity));
            Assert.That(node.transform.localScale, Is.EqualTo(Vector3.one));
        }
        [Test] public void UnrelatedMemory_DoesNotActivateOrRestart()
        {
            Recover(MakeMemory("other"));
            Assert.That(renderer.enabled, Is.False);
            Recover(memory);
            Call(presentation, "EvaluateAt", .5f);
            Call(presentation, "RefreshPresentation");
            Assert.That(renderer.sprite, Is.SameAs(frames[2]));
            Recover(MakeMemory("another"));
            Assert.That(renderer.sprite, Is.SameAs(frames[2]));
        }
        [Test] public void DisableEnable_RebindsOnceAndRestarts()
        {
            Recover(memory);
            Call(presentation, "EvaluateAt", .5f);
            ((Behaviour)presentation).enabled = false;
            Assert.That(renderer.enabled, Is.False);
            ((Behaviour)presentation).enabled = true;
            Assert.That(renderer.enabled, Is.True);
            Assert.That(renderer.sprite, Is.SameAs(frames[0]));
            Call(presentation, "EvaluateAt", .25f);
            Call(presentation, "RefreshPresentation");
            Assert.That(renderer.sprite, Is.SameAs(frames[1]));
        }
        [Test] public void NewUnrecoveredState_HidesPreviousAfter()
        {
            Recover(memory);
            var newState = Own(new GameObject("NewGame")).AddComponent<InvestigationState>();
            Call(presentation, "Configure", newState, memory, sequences);
            Assert.That(renderer.enabled, Is.False);
            Recover(MakeMemory("old_session"));
            Assert.That(renderer.enabled, Is.False);
        }
        [Test] public void Recovery_ChangesWallTextureWithoutMutatingSharedMaterial()
        {
            var wall=Own(new GameObject("Wall")).AddComponent<MeshRenderer>();
            var material=Own(new Material(Shader.Find("Sprites/Default")));
            material.mainTexture=Texture2D.whiteTexture;wall.sharedMaterial=material;
            var method=presentation.GetType().GetMethod("ConfigureMaterials");
            Assert.That(method,Is.Not.Null,"Missing scene-local material presentation");
            method.Invoke(presentation,new object[]{new UnityEngine.Renderer[]{wall},new Texture[]{Texture2D.whiteTexture},new Texture[]{Texture2D.blackTexture}});
            var block=new MaterialPropertyBlock();wall.GetPropertyBlock(block);
            Assert.That(block.GetTexture("_MainTex"),Is.SameAs(Texture2D.whiteTexture));
            Recover(memory);wall.GetPropertyBlock(block);
            Assert.That(block.GetTexture("_MainTex"),Is.SameAs(Texture2D.blackTexture));
            Assert.That(material.mainTexture,Is.SameAs(Texture2D.whiteTexture));
            ((Behaviour)presentation).enabled=false;wall.GetPropertyBlock(block);
            Assert.That(block.GetTexture("_MainTex"),Is.SameAs(Texture2D.whiteTexture));
        }
    }
}
