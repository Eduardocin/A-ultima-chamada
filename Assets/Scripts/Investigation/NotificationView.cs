using System;
using System.Collections.Generic;
using UnityEngine;

namespace UltimaChamada.Investigation
{
    public enum NotificationKind
    {
        None,
        Clue,
        Fragment,
        MemoryRecovered
    }

    public sealed class NotificationView : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private GameObject contentRoot;
        [SerializeField] private TMPro.TMP_Text label;
        [SerializeField, Min(0.5f)] private float secondsPerMessage = 3f;
        private NotificationQueue queue;
        private readonly Queue<(NotificationKind kind, string message)> kindQueue = new Queue<(NotificationKind, string)>();
        private string lastDisplayedMessage = "";
        private NotificationKind lastDisplayedKind = NotificationKind.None;

        public NotificationKind CurrentKind => lastDisplayedKind;
        public string CurrentMessage => lastDisplayedMessage;
        public float SecondsPerMessage => secondsPerMessage;
        public event Action<NotificationKind, string> MessageChanged;

        public static string ClueMessage(ClueData clue) => $"Pista descoberta: {clue.Title}";
        public static string FragmentMessage(MemoryData memory) => $"Fragmento encontrado: {memory.Title}";
        public static string MemoryMessage(MemoryData memory) => $"Memória recuperada: {memory.Title}";

        private void Awake() => queue = new NotificationQueue(secondsPerMessage);

        private void OnEnable()
        {
            if (queue == null) queue = new NotificationQueue(secondsPerMessage);
            if (state == null) return;
            state.ClueDiscovered += OnClue;
            state.MemoryRecovered += OnMemory;
            state.MemoryDiscovered += OnFragment;
            Render();
        }

        private void OnDisable()
        {
            if (state == null) return;
            state.ClueDiscovered -= OnClue;
            state.MemoryRecovered -= OnMemory;
            state.MemoryDiscovered -= OnFragment;
        }

        private void OnClue(ClueData clue) => Enqueue(NotificationKind.Clue, ClueMessage(clue));
        private void OnFragment(MemoryData memory) => Enqueue(NotificationKind.Fragment, FragmentMessage(memory));
        private void OnMemory(MemoryData memory) => Enqueue(NotificationKind.MemoryRecovered, MemoryMessage(memory));

        private void Enqueue(NotificationKind kind, string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;
            if (queue == null) queue = new NotificationQueue(secondsPerMessage);
            var hadMessage = queue.HasMessage;
            queue.Enqueue(message);
            if (!hadMessage)
            {
                kindQueue.Clear();
                kindQueue.Enqueue((kind, message));
            }
            else
            {
                kindQueue.Enqueue((kind, message));
            }
            Render();
        }

        private void Update()
        {
            if (queue == null) return;
            var prevMessage = queue.Current;
            queue.Tick(Time.unscaledDeltaTime);
            if (prevMessage != queue.Current && kindQueue.Count > 0)
                kindQueue.Dequeue();
            Render();
        }

        private void Render()
        {
            var hasMessage = queue != null && queue.HasMessage;
            var message = hasMessage ? queue.Current : "";
            var kind = hasMessage && kindQueue.Count > 0 ? kindQueue.Peek().kind : NotificationKind.None;

            if (contentRoot != null) contentRoot.SetActive(hasMessage);
            if (label != null) label.text = message;

            if (kind != lastDisplayedKind || message != lastDisplayedMessage)
            {
                lastDisplayedKind = kind;
                lastDisplayedMessage = message;
                MessageChanged?.Invoke(kind, message);
            }
        }
    }
}
