using NUnit.Framework;
using UltimaChamada.Interaction;
using UltimaChamada.UI;
using UnityEngine;

namespace UltimaChamada.Tests
{
    public class Ui04LogicTests
    {
        // UI04-EXIT: the gate leads to the Cafeteria once it is in the build, and to the stand-in until then.
        [Test]
        public void ExitGoesToTheTargetWhenItIsInTheBuild()
            => Assert.That(SceneExit.Resolve("Cafeteria", "CafeteriaEmBreve", _ => true), Is.EqualTo("Cafeteria"));

        [Test]
        public void ExitFallsBackWhileTheTargetIsMissing()
            => Assert.That(SceneExit.Resolve("Cafeteria", "CafeteriaEmBreve", _ => false), Is.EqualTo("CafeteriaEmBreve"));

        [Test]
        public void ExitWithoutTargetUsesTheFallback()
            => Assert.That(SceneExit.Resolve("", "CafeteriaEmBreve", _ => true), Is.EqualTo("CafeteriaEmBreve"));

        // Pause and video share the freeze: it restores time and each behaviour as they were.
        [Test]
        public void FreezeRestoresTheOriginalTime()
        {
            try
            {
                Time.timeScale = 0.5f;
                var freeze = new GameFreeze(new Behaviour[] { null });
                freeze.Freeze();
                freeze.Freeze();
                Assert.That(Time.timeScale, Is.Zero);
                freeze.Release();
                freeze.Release();
                Assert.That(Time.timeScale, Is.EqualTo(0.5f), "Freezing twice still restores the original time.");
            }
            finally
            {
                Time.timeScale = 1f;
            }
        }

        [Test]
        public void FreezeDisablesAndReenablesBehaviours()
        {
            var host = new GameObject("Freeze");
            try
            {
                var on = host.AddComponent<SceneButton>();
                var off = host.AddComponent<TitleMenu>();
                off.enabled = false;
                var freeze = new GameFreeze(new Behaviour[] { on, off });
                freeze.Freeze();
                Assert.That(on.enabled, Is.False);
                freeze.Release();
                Assert.That(on.enabled, Is.True);
                Assert.That(off.enabled, Is.False, "What was off stays off.");
            }
            finally
            {
                Time.timeScale = 1f;
                Object.DestroyImmediate(host);
            }
        }
    }
}
