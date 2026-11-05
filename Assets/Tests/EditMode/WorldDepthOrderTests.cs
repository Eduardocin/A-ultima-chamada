using NUnit.Framework;
using UltimaChamada.World;

namespace UltimaChamada.Tests
{
    [Category("PlazaInfrastructure")]
    public class WorldDepthOrderTests
    {
        [Test] public void SouthernFeetRenderInFront()
            => Assert.That(WorldDepthOrder.CalculateOrder(-1,1), Is.GreaterThan(WorldDepthOrder.CalculateOrder(1,2)));
        [Test] public void EqualFeetUseStablePriority()
        {
            Assert.That(WorldDepthOrder.CalculateOrder(0,2), Is.GreaterThan(WorldDepthOrder.CalculateOrder(0,1)));
            Assert.That(WorldDepthOrder.CalculateOrder(1.001f,2), Is.EqualTo(WorldDepthOrder.CalculateOrder(1,2)));
        }
        [TestCase(-24)] [TestCase(24)] public void MapExtremesFitRendererRange(float y)
            => Assert.That(WorldDepthOrder.CalculateOrder(y,3), Is.InRange(-32768,32767));
    }
}
