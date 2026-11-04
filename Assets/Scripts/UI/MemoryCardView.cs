using System.Linq;
using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UnityEngine;
using UnityEngine.UI;

namespace UltimaChamada.UI
{
    // UI01: memory card replacing the checklist HUD. Compact at rest, expands on new clues,
    // turns gold once reconstructed and folds away after the delivery dialogue closes.
    public sealed class MemoryCardView : MonoBehaviour
    {
        public enum Mode { Hidden, Compact, Expanded, Recovering }

        private static readonly Color Lilac = new Color32(0x9D, 0x8F, 0xC4, 0xFF);
        private static readonly Color GoldColor = new Color32(0xE0, 0xB4, 0x5A, 0xFF);
        private static readonly Color RestBorder = new Color32(0x6D, 0x5F, 0x8A, 0xFF);

        [SerializeField] private InvestigationState state;
        [SerializeField] private MemoryData memory;
        [SerializeField, Tooltip("Opcional: o recolhimento espera este diálogo fechar.")] private DialogueController dialogueController;
        [SerializeField] private GameObject contentRoot;
        [SerializeField] private Image frame;
        [SerializeField] private TMPro.TMP_Text kickerLabel;
        [SerializeField] private TMPro.TMP_Text phraseLabel;
        [SerializeField] private Image[] pieces = System.Array.Empty<Image>();
        [SerializeField, Min(0.5f)] private float expandSeconds = 4f;
        [SerializeField, Min(0.5f)] private float recoverSeconds = 3f;
        [SerializeField] private float compactHeight = 96f;
        [SerializeField] private float expandedHeight = 160f;
        [SerializeField] private float phraseSize = 28f;
        [SerializeField] private float minPhraseSize = 24f;

        private InvestigationState subscribedState;
        private DialogueController subscribedDialogue;
        private ClueData highlight;
        private bool highlightOpening;
        private float timer;
        private bool waitingForDialogue;

        public Mode CurrentMode { get; private set; } = Mode.Hidden;
        public string Phrase => phraseLabel != null ? phraseLabel.text : "";
        // Counts what is actually painted, so tests catch a broken render (not just the state).
        public int FilledPieces => CurrentMode == Mode.Hidden ? 0 : pieces.Count(p => p != null && p.enabled && p.color.a >= 1f);
        public bool IsGolden => CurrentMode != Mode.Hidden && Stage >= InvestigationNpc.Stage.Ready;

        // Adendo UI01 (ADR-006): hidden until the memory is discovered; once discovered it is at least "fragmentada".
        private InvestigationNpc.Stage Stage
        {
            get
            {
                if (state == null || memory == null || !state.IsDiscovered(memory)) return InvestigationNpc.Stage.NoClues;
                var stage = InvestigationNpc.SelectStage(state.CountFound(memory), memory.RequiredClues.Count, state.IsRecovered(memory));
                return stage == InvestigationNpc.Stage.NoClues ? InvestigationNpc.Stage.Partial : stage;
            }
        }

        public void Configure(InvestigationState state, MemoryData memory, DialogueController dialogue, GameObject contentRoot,
            Image frame, TMPro.TMP_Text kicker, TMPro.TMP_Text phrase, Image[] pieces)
        {
            this.state = state;
            this.memory = memory;
            dialogueController = dialogue;
            this.contentRoot = contentRoot;
            this.frame = frame;
            kickerLabel = kicker;
            phraseLabel = phrase;
            this.pieces = pieces ?? System.Array.Empty<Image>();
        }

        private void OnEnable()
        {
            subscribedState = state;
            subscribedDialogue = dialogueController;
            if (subscribedState != null)
            {
                subscribedState.MemoryDiscovered += OnMemoryDiscovered;
                subscribedState.ClueDiscovered += OnClueDiscovered;
                subscribedState.MemoryRecovered += OnMemoryRecovered;
                subscribedState.Changed += Render;
            }
            if (subscribedDialogue != null) subscribedDialogue.OpenChanged += OnDialogueOpenChanged;

            highlight = null;
            highlightOpening = false;
            waitingForDialogue = false;
            var stage = Stage;
            CurrentMode = stage == InvestigationNpc.Stage.NoClues || stage == InvestigationNpc.Stage.Recovered ? Mode.Hidden : Mode.Compact;
            Render();
        }

        private void OnDisable()
        {
            if (subscribedState != null)
            {
                subscribedState.MemoryDiscovered -= OnMemoryDiscovered;
                subscribedState.ClueDiscovered -= OnClueDiscovered;
                subscribedState.MemoryRecovered -= OnMemoryRecovered;
                subscribedState.Changed -= Render;
            }
            if (subscribedDialogue != null) subscribedDialogue.OpenChanged -= OnDialogueOpenChanged;
            subscribedState = null;
            subscribedDialogue = null;
        }

        private void Update() => Tick(Time.unscaledDeltaTime);

        public void Tick(float unscaledDelta)
        {
            if (CurrentMode == Mode.Expanded)
            {
                timer -= unscaledDelta;
                if (timer > 0f) return;
                highlight = null;
                highlightOpening = false;
                CurrentMode = Mode.Compact;
                Render();
            }
            else if (CurrentMode == Mode.Recovering && !waitingForDialogue)
            {
                timer -= unscaledDelta;
                if (timer > 0f) return;
                CurrentMode = Mode.Hidden;
                Render();
            }
        }

        private void OnMemoryDiscovered(MemoryData discovered)
        {
            if (discovered != memory || state.IsRecovered(memory)) return;
            highlight = null;
            highlightOpening = Stage == InvestigationNpc.Stage.Partial;
            timer = expandSeconds;
            CurrentMode = Mode.Expanded;
            Render();
        }

        private void OnClueDiscovered(ClueData clue)
        {
            if (memory == null || !memory.RequiredClues.Contains(clue) || !state.IsDiscovered(memory) || state.IsRecovered(memory)) return;
            highlightOpening = false;
            highlight = Stage == InvestigationNpc.Stage.Ready ? null : clue;
            timer = expandSeconds;
            CurrentMode = Mode.Expanded;
            Render();
        }

        private void OnMemoryRecovered(MemoryData recovered)
        {
            if (recovered != memory) return;
            highlight = null;
            highlightOpening = false;
            timer = recoverSeconds;
            waitingForDialogue = subscribedDialogue != null && subscribedDialogue.IsOpen;
            CurrentMode = Mode.Recovering;
            Render();
        }

        private void OnDialogueOpenChanged(bool open)
        {
            if (open || !waitingForDialogue) return;
            waitingForDialogue = false;
            timer = recoverSeconds;
        }

        private void Render()
        {
            var visible = CurrentMode != Mode.Hidden;
            if (contentRoot != null) contentRoot.SetActive(visible);
            if (frame != null) frame.enabled = visible;
            if (!visible) return;

            var stage = Stage;
            var golden = IsGolden;
            if (kickerLabel != null) kickerLabel.text = MemoryCardText.Kicker(stage, memory);
            if (phraseLabel != null)
            {
                var compact = CurrentMode == Mode.Compact;
                phraseLabel.text = MemoryCardText.Phrase(stage, memory, state.HasClue, highlight, highlightOpening);
                phraseLabel.textWrappingMode = compact ? TMPro.TextWrappingModes.NoWrap : TMPro.TextWrappingModes.Normal;
                phraseLabel.overflowMode = TMPro.TextOverflowModes.Ellipsis;
                phraseLabel.maxVisibleLines = compact ? 1 : 3;
                // Expanded text may shrink to fit the 100-char limit in 3 lines; 24 keeps 16 px lines at 720p.
                phraseLabel.enableAutoSizing = !compact;
                phraseLabel.fontSizeMin = minPhraseSize;
                phraseLabel.fontSizeMax = phraseSize;
                if (compact) phraseLabel.fontSize = phraseSize;
                phraseLabel.color = golden ? GoldColor : Color.white;
            }
            if (frame != null)
            {
                var outline = frame.GetComponent<Outline>();
                if (outline != null) outline.effectColor = golden ? GoldColor : RestBorder;
            }
            if (transform is RectTransform rect)
                rect.sizeDelta = new Vector2(rect.sizeDelta.x, CurrentMode == Mode.Compact ? compactHeight : expandedHeight);

            var required = memory.RequiredClues;
            for (var i = 0; i < pieces.Length; i++)
            {
                if (pieces[i] == null) continue;
                var exists = i < required.Count;
                pieces[i].enabled = exists;
                if (!exists) continue;
                var found = state.HasClue(required[i]);
                var color = golden ? GoldColor : Lilac;
                color.a = found ? 1f : 0.25f;
                pieces[i].color = color;
            }
        }
    }
}
