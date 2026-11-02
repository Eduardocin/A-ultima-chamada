using NUnit.Framework;
using UltimaChamada.Audio;

namespace UltimaChamada.Tests
{
    // UI03-AUDIO (crossfade progress) and UI03-SFX (footstep cadence): deterministic rules.
    public class Ui03AudioLogicTests
    {
        [TestCase(0f, 2f, 0f)]
        [TestCase(1f, 2f, 0.5f)]
        [TestCase(2f, 2f, 1f)]
        [TestCase(5f, 2f, 1f)]
        [TestCase(0f, 0f, 1f)]
        [TestCase(-1f, 2f, 0f)]
        public void FadeProgressIsLinearAndClamped(float elapsed, float duration, float expected)
            => Assert.That(AudioManager.FadeProgress(elapsed, duration), Is.EqualTo(expected).Within(1e-5f));

        [Test]
        public void FirstMovingFrameStepsAtOnce()
        {
            var cadence = new FootstepCadence(0.9f, 0.2f);
            Assert.That(cadence.Advance(3f, 0.1f), Is.True);
        }

        [Test]
        public void StepsOncePerStride()
        {
            var cadence = new FootstepCadence(0.9f, 0.2f);
            cadence.Advance(3f, 0.1f);
            var steps = 0;
            for (var i = 0; i < 9; i++) if (cadence.Advance(3f, 0.1f)) steps++; // 2.7 units walked
            Assert.That(steps, Is.EqualTo(3));
        }

        [Test]
        public void StandingStillNeverSteps()
        {
            var cadence = new FootstepCadence(0.9f, 0.2f);
            for (var i = 0; i < 20; i++) Assert.That(cadence.Advance(0.1f, 0.1f), Is.False);
        }

        [Test]
        public void StoppingResetsSoTheNextWalkStepsAtOnce()
        {
            var cadence = new FootstepCadence(0.9f, 0.2f);
            cadence.Advance(3f, 0.1f);
            cadence.Advance(3f, 0.1f);
            cadence.Advance(0f, 0.1f);
            Assert.That(cadence.Advance(3f, 0.1f), Is.True);
        }

        [Test]
        public void FrozenTimeNeitherStepsNorResets()
        {
            var cadence = new FootstepCadence(0.9f, 0.2f);
            Assert.That(cadence.Advance(3f, 0.1f), Is.True); // 0.3 of 0.9 carried over
            Assert.That(cadence.Advance(3f, 0f), Is.False);
            Assert.That(cadence.Advance(3f, 0.1f), Is.False, "A reset would step at once here.");
            Assert.That(cadence.Advance(3f, 0.2f), Is.True);
        }
    }
}
