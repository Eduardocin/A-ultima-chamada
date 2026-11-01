using NUnit.Framework;
using UltimaChamada.Investigation;

namespace UltimaChamada.Tests
{
    public class Sprint4LogicTests
    {
        [TestCase(0, 3, false, "continue procurando pistas")]
        [TestCase(2, 3, false, "(2/3)")]
        [TestCase(3, 3, false, "mostre as pistas ao Caio")]
        [TestCase(3, 3, true, "portão ao sul")]
        public void ObjectiveFollowsProgress(int found, int required, bool recovered, string expected)
        {
            Assert.That(InvestigationObjective.Text(found, required, recovered, true), Does.Contain(expected));
        }

        [Test]
        public void QueueShowsMessagesInOrderAndExpires()
        {
            var queue = new NotificationQueue(3f);
            Assert.That(queue.HasMessage, Is.False);
            queue.Enqueue("a");
            queue.Enqueue("b");
            queue.Enqueue("  ");
            Assert.That(queue.Current, Is.EqualTo("a"));
            queue.Tick(2.9f);
            Assert.That(queue.Current, Is.EqualTo("a"));
            queue.Tick(0.2f);
            Assert.That(queue.Current, Is.EqualTo("b"));
            queue.Tick(3f);
            Assert.That(queue.HasMessage, Is.False);
            queue.Enqueue("c");
            Assert.That(queue.Current, Is.EqualTo("c"));
        }

        [Test]
        public void MessagesNameTheClueAndMemory()
        {
            var clue = UnityEngine.ScriptableObject.CreateInstance<ClueData>();
            clue.Initialize("c", "Carta rasgada", "");
            var memory = UnityEngine.ScriptableObject.CreateInstance<MemoryData>();
            memory.Initialize("m", "Amizade", "caio", new ClueData[0]);
            Assert.That(NotificationView.ClueMessage(clue), Is.EqualTo("Pista descoberta: Carta rasgada"));
            Assert.That(NotificationView.MemoryMessage(memory), Is.EqualTo("Memória recuperada: Amizade"));
            UnityEngine.Object.DestroyImmediate(clue);
            UnityEngine.Object.DestroyImmediate(memory);
        }
    }
}
