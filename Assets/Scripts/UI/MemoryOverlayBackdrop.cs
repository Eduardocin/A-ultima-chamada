using UnityEngine;
using UnityEngine.EventSystems;

namespace UltimaChamada.UI
{
    // Closes MemoryJournalView when the player clicks the dark overlay outside the journal card,
    // without requiring a UnityEngine.UI.Button component on the fullscreen dim Image (UI09 compatibility).
    public sealed class MemoryOverlayBackdrop : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private MemoryJournalView journal;

        public void Configure(MemoryJournalView journal) => this.journal = journal;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (journal == null || !journal.IsOpen || eventData == null) return;
            if (eventData.pointerCurrentRaycast.gameObject == gameObject)
                journal.Close();
        }
    }
}
