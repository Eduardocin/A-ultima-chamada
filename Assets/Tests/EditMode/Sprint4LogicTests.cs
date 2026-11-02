using NUnit.Framework;
using UltimaChamada.Investigation;

namespace UltimaChamada.Tests
{
    public class Sprint4LogicTests
    {
        // UI01-OBJ (+ adendo 2026-11-02): no counts and no owner name in the objective line.
        [TestCase(0, 2, false, false, "Objetivo: explore a praça e procure fragmentos.")]
        [TestCase(0, 2, false, true, "Objetivo: continue procurando pistas.")]
        [TestCase(1, 2, false, true, "Objetivo: continue procurando pistas.")]
        [TestCase(2, 2, false, true, "Objetivo: descubra a quem pertence esta memória.")]
        [TestCase(2, 2, true, true, "Objetivo: atravesse o portão ao sul, rumo à Cafeteria.")]
        public void ObjectiveFollowsProgress(int found, int required, bool recovered, bool discovered, string expected)
        {
            var text = InvestigationObjective.Text(found, required, recovered, discovered);
            Assert.That(text, Is.EqualTo(expected));
            Assert.That(text, Does.Not.Match(@"\d"));
            Assert.That(text, Does.Not.Contain("Caio"));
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
