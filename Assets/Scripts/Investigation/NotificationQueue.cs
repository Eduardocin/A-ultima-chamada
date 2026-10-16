using System.Collections.Generic;

namespace UltimaChamada.Investigation
{
    // Plain C# so queueing and expiry are testable without a scene.
    public sealed class NotificationQueue
    {
        private readonly Queue<string> pending = new Queue<string>();
        private readonly float secondsPerMessage;
        private float remaining;

        public NotificationQueue(float secondsPerMessage) => this.secondsPerMessage = secondsPerMessage;

        public string Current { get; private set; } = "";
        public bool HasMessage => Current.Length > 0;

        public void Enqueue(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;
            pending.Enqueue(message);
            if (!HasMessage) ShowNext();
        }

        public void Tick(float deltaTime)
        {
            if (!HasMessage) return;
            remaining -= deltaTime;
            if (remaining <= 0f) ShowNext();
        }

        private void ShowNext()
        {
            Current = pending.Count > 0 ? pending.Dequeue() : "";
            remaining = secondsPerMessage;
        }
    }
}
