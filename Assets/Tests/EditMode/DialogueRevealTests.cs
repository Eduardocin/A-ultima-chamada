using NUnit.Framework;
using UltimaChamada.UI;

namespace UltimaChamada.Tests
{
    // UI02-TYPE: characters revealed over unscaled time.
    public class DialogueRevealTests
    {
        [Test]
        public void StartsEmpty() => Assert.That(DialogueReveal.VisibleCharacters(10, 0f, 40f), Is.EqualTo(0));

        [Test]
        public void GrowsWithTime() => Assert.That(DialogueReveal.VisibleCharacters(100, 0.5f, 40f), Is.EqualTo(20));

        [Test]
        public void IsClampedToTotal() => Assert.That(DialogueReveal.VisibleCharacters(10, 5f, 40f), Is.EqualTo(10));

        [TestCase(0f)] [TestCase(-1f)]
        public void NonPositiveSpeedShowsEverything(float speed)
            => Assert.That(DialogueReveal.VisibleCharacters(10, 0f, speed), Is.EqualTo(10));

        [Test]
        public void EmptyTextIsZero() => Assert.That(DialogueReveal.VisibleCharacters(0, 3f, 40f), Is.EqualTo(0));
    }
}
