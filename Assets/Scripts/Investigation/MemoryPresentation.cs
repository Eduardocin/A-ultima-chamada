using System;
using UltimaChamada.Dialogue;
using UltimaChamada.UI;
using UnityEngine;
using UnityEngine.Video;

namespace UltimaChamada.Investigation
{
    // UI04-VIDEO: the memory is recovered as the recovery dialogue opens; it is presented once that dialogue
    // closes and the memory video has played. The reward (bell, music, fountain, creak) listens to Presented.
    // A scene that loads with the memory already recovered counts it as presented, without the video.
    public sealed class MemoryPresentation : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private MemoryData memory;
        [SerializeField] private DialogueController dialogueController;
        [SerializeField] private VideoInterlude interlude;
        [SerializeField] private VideoClip video;

        private InvestigationState subscribedState;
        private DialogueController subscribedDialogue;
        private bool pending, presented;

        public event Action<MemoryData> Presented;

        public bool IsPending => pending;
        public bool IsPresented(MemoryData candidate) => presented && candidate == memory;

        public void Configure(InvestigationState state, MemoryData memory, DialogueController dialogueController,
            VideoInterlude interlude, VideoClip video)
        {
            this.state = state;
            this.memory = memory;
            this.dialogueController = dialogueController;
            this.interlude = interlude;
            this.video = video;
        }

        private void OnEnable()
        {
            subscribedState = state;
            subscribedDialogue = dialogueController;
            if (subscribedState != null)
            {
                subscribedState.RegisterPresentation(memory);
                subscribedState.MemoryRecovered += OnRecovered;
                if (!presented && !pending && subscribedState.IsRecovered(memory)) presented = true;
            }
            if (subscribedDialogue != null) subscribedDialogue.OpenChanged += OnDialogueOpenChanged;
            TryPresent();
        }

        private void OnDisable()
        {
            if (subscribedState != null)
            {
                subscribedState.MemoryRecovered -= OnRecovered;
                subscribedState.UnregisterPresentation(memory);
            }
            if (subscribedDialogue != null) subscribedDialogue.OpenChanged -= OnDialogueOpenChanged;
            subscribedState = null;
            subscribedDialogue = null;
        }

        private void OnRecovered(MemoryData recovered)
        {
            if (recovered != memory || presented || pending) return;
            pending = true;
            TryPresent();
        }

        private void OnDialogueOpenChanged(bool open)
        {
            if (!open) TryPresent();
        }

        private void TryPresent()
        {
            if (!pending || !isActiveAndEnabled) return;
            if (dialogueController != null && dialogueController.IsOpen) return;
            pending = false;
            if (interlude != null) interlude.Play(video, Complete);
            else Complete();
        }

        private void Complete()
        {
            presented = true;
            if (subscribedState != null) subscribedState.CompletePresentation(memory);
            Presented?.Invoke(memory);
        }
    }
}
