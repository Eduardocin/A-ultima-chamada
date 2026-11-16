#if UNITY_EDITOR
using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Audio;
using UltimaChamada.Investigation;
using UnityEditor;
using UnityEngine;

namespace UltimaChamada.Tests
{
    // UI03-SFX: footsteps from the player's velocity and the gate creak when it opens.
    public class WorldSfxTests
    {
        private readonly List<Object> owned = new List<Object>();
        private AudioManager audio;
        private AudioClip step1, step2, creak;
        private Rigidbody2D body;
        private FootstepSfx steps;
        private InvestigationState state;
        private MemoryData memory;
        private ClueData photo;

        [SetUp]
        public void SetUp()
        {
            audio = AudioManagerTests.Create(owned);
            step1 = AudioManagerTests.Clip(owned, "step1", 1);
            step2 = AudioManagerTests.Clip(owned, "step2", 1);
            creak = AudioManagerTests.Clip(owned, "creak", 1);
            var player = new GameObject("Player");
            owned.Add(player);
            body = player.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            var host = new GameObject("Steps");
            owned.Add(host);
            steps = host.AddComponent<FootstepSfx>();
            steps.Configure(body, audio, new[] { step1, step2 });

            var stateObject = new GameObject("State");
            owned.Add(stateObject);
            state = stateObject.AddComponent<InvestigationState>();
            photo = ScriptableObject.CreateInstance<ClueData>();
            owned.Add(photo);
            photo.Initialize("photo", "Fotografia", "");
            memory = ScriptableObject.CreateInstance<MemoryData>();
            owned.Add(memory);
            memory.Initialize("friendship", "Amizade", "caio", new[] { photo });
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var obj in owned) if (obj != null) Object.DestroyImmediate(obj);
            owned.Clear();
        }

        [Test]
        public void WalkingAlternatesStepClips()
        {
            body.linearVelocity = new Vector2(3f, 0f);
            steps.Tick(0.1f);
            Assert.That(audio.LastSfx, Is.SameAs(step1));
            for (var i = 0; i < 3; i++) steps.Tick(0.1f);
            Assert.That(audio.SfxPlayCount, Is.EqualTo(2));
            Assert.That(audio.LastSfx, Is.SameAs(step2));
        }

        [Test]
        public void StandingStillOrPausedIsSilent()
        {
            body.linearVelocity = Vector2.zero;
            for (var i = 0; i < 10; i++) steps.Tick(0.1f);
            body.linearVelocity = new Vector2(3f, 0f);
            steps.Tick(0f);
            Assert.That(audio.SfxPlayCount, Is.Zero);
        }

        private MemoryGate Gate()
        {
            var gateObject = new GameObject("Gate");
            owned.Add(gateObject);
            gateObject.SetActive(false);
            var gate = gateObject.AddComponent<MemoryGate>();
            var so = new SerializedObject(gate);
            so.FindProperty("state").objectReferenceValue = state;
            so.FindProperty("memory").objectReferenceValue = memory;
            so.ApplyModifiedPropertiesWithoutUndo();
            return gate;
        }

        private GateSfx Creak(MemoryGate gate)
        {
            var host = new GameObject("GateSfx");
            owned.Add(host);
            var sfx = host.AddComponent<GateSfx>();
            sfx.Configure(gate, audio, creak);
            return sfx;
        }

        private void Recover()
        {
            state.DiscoverMemory(memory);
            state.DiscoverClue(photo);
            Assert.That(state.TryReconstruct(memory, "caio"), Is.True);
        }

        [Test]
        public void GateCreaksOnceShortlyAfterItOpens()
        {
            var gate = Gate();
            gate.gameObject.SetActive(true);
            var sfx = Creak(gate);
            sfx.Tick(0.1f);
            Assert.That(audio.SfxPlayCount, Is.Zero);
            Recover();
            Assert.That(gate.IsOpen, Is.True);
            sfx.Tick(0.1f);
            Assert.That(audio.SfxPlayCount, Is.Zero, "The bell rings first.");
            sfx.Tick(1.0f);
            Assert.That(audio.SfxPlayCount, Is.Zero);
            sfx.Tick(0.5f);
            sfx.Tick(5f);
            Assert.That(audio.SfxPlayCount, Is.EqualTo(1));
            Assert.That(audio.LastSfx, Is.SameAs(creak));
        }

        [Test]
        public void GateAlreadyOpenAtStartStaysSilent()
        {
            var gate = Gate();
            var sfx = Creak(gate);
            Recover();
            gate.gameObject.SetActive(true); // opens in OnEnable, possibly after the sfx was enabled
            sfx.Tick(1f);
            sfx.Tick(5f);
            Assert.That(audio.SfxPlayCount, Is.Zero);
        }
    }
}
#endif
