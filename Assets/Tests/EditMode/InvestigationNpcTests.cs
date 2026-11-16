using NUnit.Framework;
using UltimaChamada.Investigation;
using Stage = UltimaChamada.Investigation.InvestigationNpc.Stage;

namespace UltimaChamada.Tests
{
    public class InvestigationNpcTests
    {
        [TestCase(0, 2, false, Stage.NoClues)]
        [TestCase(1, 2, false, Stage.Partial)]
        [TestCase(2, 2, false, Stage.Ready)]
        [TestCase(0, 0, false, Stage.Ready)]
        [TestCase(2, 2, true, Stage.Recovered)]
        [TestCase(0, 2, true, Stage.Recovered)]
        public void StageDependsOnlyOnProgress(int found, int required, bool recovered, Stage expected)
        {
            Assert.That(InvestigationNpc.SelectStage(found, required, recovered), Is.EqualTo(expected));
        }
    }
}
