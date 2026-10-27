using UnityEngine;

namespace UltimaChamada.Investigation
{
    public sealed class NotificationView : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private GameObject contentRoot;
        [SerializeField] private TMPro.TMP_Text label;
        [SerializeField, Min(0.5f)] private float secondsPerMessage = 3f;
        private NotificationQueue queue;

        public static string ClueMessage(ClueData clue) => $"Pista descoberta: {clue.Title}";
        public static string FragmentMessage(MemoryData memory) => $"Fragmento encontrado: {memory.Title}";
        public static string MemoryMessage(MemoryData memory) => $"Memória recuperada: {memory.Title}";

        private void Awake() => queue = new NotificationQueue(secondsPerMessage);

        private void OnEnable()
        {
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

        private void OnClue(ClueData clue) { queue.Enqueue(ClueMessage(clue)); Render(); }
        private void OnFragment(MemoryData memory) { queue.Enqueue(FragmentMessage(memory)); Render(); }
        private void OnMemory(MemoryData memory) { queue.Enqueue(MemoryMessage(memory)); Render(); }

        private void Update()
        {
            queue.Tick(Time.unscaledDeltaTime);
            Render();
        }

        private void Render()
        {
            if (contentRoot != null) contentRoot.SetActive(queue.HasMessage);
            if (label != null) label.text = queue.Current;
        }
    }
}
