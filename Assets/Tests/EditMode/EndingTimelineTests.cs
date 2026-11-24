using NUnit.Framework;
using UltimaChamada.UI;

namespace UltimaChamada.Tests
{
    // UI07-SEQUENCE: closing text, then rising credits, then the end.
    public class EndingTimelineTests
    {
        [Test]
        public void StagesFollowTheClock()
        {
            Assert.That(EndingTimeline.StageAt(-1f, 6f, 14f), Is.EqualTo(EndingStage.Waiting));
            Assert.That(EndingTimeline.StageAt(0f, 6f, 14f), Is.EqualTo(EndingStage.Closing));
            Assert.That(EndingTimeline.StageAt(5.9f, 6f, 14f), Is.EqualTo(EndingStage.Closing));
            Assert.That(EndingTimeline.StageAt(6f, 6f, 14f), Is.EqualTo(EndingStage.Credits));
            Assert.That(EndingTimeline.StageAt(20f, 6f, 14f), Is.EqualTo(EndingStage.Done));
        }

        [Test]
        public void TheClosingTextFadesInHoldsAndFadesOut()
        {
            Assert.That(EndingTimeline.ClosingAlpha(0f, 6f), Is.EqualTo(0f));
            Assert.That(EndingTimeline.ClosingAlpha(0.5f, 6f), Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(EndingTimeline.ClosingAlpha(3f, 6f), Is.EqualTo(1f));
            Assert.That(EndingTimeline.ClosingAlpha(5.5f, 6f), Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(EndingTimeline.ClosingAlpha(6f, 6f), Is.EqualTo(0f), "Gone before the credits rise.");
        }

        [Test]
        public void TheCreditsRiseOnlyDuringTheirStage()
        {
            Assert.That(EndingTimeline.CreditsProgress(3f, 6f, 14f), Is.EqualTo(0f));
            Assert.That(EndingTimeline.CreditsProgress(13f, 6f, 14f), Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(EndingTimeline.CreditsProgress(30f, 6f, 14f), Is.EqualTo(1f));
        }
    }
}
