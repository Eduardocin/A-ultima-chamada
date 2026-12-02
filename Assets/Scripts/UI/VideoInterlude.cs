using System;
using UltimaChamada.Audio;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

namespace UltimaChamada.UI
{
    // UI04-VIDEO: plays a full-screen video over everything, frozen game underneath, on unscaled time.
    // E or Esc skips it. The finish waits for the input flush (like the pause), so neither the pause
    // menu nor the router acts on the key that skipped. A video that errors or overruns also finishes,
    // so a missing or broken file can never hold the player.
    public sealed class VideoInterlude : MonoBehaviour
    {
        [SerializeField] private VideoPlayer player;
        [SerializeField] private RawImage screen;
        [SerializeField] private GameObject root;
        [SerializeField] private InputActionReference[] skipActions = new InputActionReference[0];
        [SerializeField, Tooltip("Desabilitados durante o vídeo (router e interação do jogador).")]
        private Behaviour[] disabledWhilePlaying = new Behaviour[0];
        [SerializeField] private AudioManager audioManager;
        [SerializeField, Min(0f)] private float overrunSeconds = 2f;

        private GameFreeze freeze;
        private Action onFinished;
        private RenderTexture target;
        private InputAction[] subscribed = new InputAction[0];
        private bool[] enabledHere = new bool[0];
        private float elapsed, limit;
        private bool finishQueued;

        public bool IsPlaying { get; private set; }
        public VideoClip CurrentClip { get; private set; }
        public int PlayCount { get; private set; }

        public void Configure(VideoPlayer player, RawImage screen, GameObject root, InputActionReference[] skipActions,
            Behaviour[] disabledWhilePlaying, AudioManager audioManager)
        {
            this.player = player;
            this.screen = screen;
            this.root = root;
            this.skipActions = skipActions ?? new InputActionReference[0];
            this.disabledWhilePlaying = disabledWhilePlaying ?? new Behaviour[0];
            this.audioManager = audioManager;
            freeze = null;
        }

        private void Awake()
        {
            if (root != null) root.SetActive(false);
        }

        // Without a clip, or while another video plays, onFinished runs at once.
        public void Play(VideoClip clip, Action onFinished)
        {
            if (IsPlaying || clip == null || player == null)
            {
                onFinished?.Invoke();
                return;
            }
            IsPlaying = true;
            CurrentClip = clip;
            PlayCount++;
            this.onFinished = onFinished;
            elapsed = 0f;
            limit = (float)clip.length + overrunSeconds;
            freeze ??= new GameFreeze(disabledWhilePlaying);
            freeze.Freeze();
            if (audioManager != null) audioManager.MusicDuck = 0f;
            if (root != null) root.SetActive(true);
            PreparePlayer(clip);
            player.Play();
            SubscribeSkip();
        }

        private void PreparePlayer(VideoClip clip)
        {
            PrepareTarget((int)Mathf.Max(16, clip.width), (int)Mathf.Max(16, clip.height));
            player.playOnAwake = false;
            player.isLooping = false;
            player.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;
            player.renderMode = VideoRenderMode.RenderTexture;
            player.targetTexture = target;
            player.clip = clip;
            // UI10-VOLUME: the sound inside the clip bypasses AudioManager. Options cannot open during a video, so once is enough.
            for (ushort track = 0; track < clip.audioTrackCount; track++)
                player.SetDirectAudioVolume(track, AudioPreferences.Music);
            if (screen != null) screen.texture = target;
            player.loopPointReached -= OnReachedEnd;
            player.loopPointReached += OnReachedEnd;
            player.errorReceived -= OnError;
            player.errorReceived += OnError;
        }

        // BUG-021: the texture always matches the clip being played.
        private void PrepareTarget(int width, int height)
        {
            if (target != null && target.width == width && target.height == height) return;
            ReleaseTarget();
            target = new RenderTexture(width, height, 0);
            target.Create();
        }

        private void ReleaseTarget()
        {
            if (target == null) return;
            if (player != null && player.targetTexture == target) player.targetTexture = null;
            target.Release();
            Destroy(target);
            target = null;
        }

        public void Skip() => QueueFinish();

        private void OnReachedEnd(VideoPlayer _) => QueueFinish();
        private void OnError(VideoPlayer _, string message)
        {
            Debug.LogWarning("Video failed, skipping: " + message);
            QueueFinish();
        }

        private void OnSkip(InputAction.CallbackContext _) => QueueFinish();

        private void QueueFinish()
        {
            if (!IsPlaying || finishQueued) return;
            finishQueued = true;
            InputSystem.onAfterUpdate += FinishAfterFlush;
        }

        private void FinishAfterFlush()
        {
            InputSystem.onAfterUpdate -= FinishAfterFlush;
            Finish();
        }

        private void Update()
        {
            if (!IsPlaying) return;
            elapsed += Time.unscaledDeltaTime;
            if (elapsed > limit) QueueFinish();
        }

        private void Finish()
        {
            finishQueued = false;
            if (!IsPlaying) return;
            IsPlaying = false;
            UnsubscribeSkip();
            if (player != null) player.Stop();
            if (root != null) root.SetActive(false);
            if (audioManager != null) audioManager.MusicDuck = 1f;
            freeze.Release();
            var callback = onFinished;
            onFinished = null;
            callback?.Invoke();
        }

        // Shared actions: enable only what is off, and turn off only what this enabled.
        private void SubscribeSkip()
        {
            subscribed = new InputAction[skipActions.Length];
            enabledHere = new bool[skipActions.Length];
            for (var i = 0; i < skipActions.Length; i++)
            {
                var action = skipActions[i] != null ? skipActions[i].action : null;
                if (action == null) continue;
                subscribed[i] = action;
                action.performed += OnSkip;
                enabledHere[i] = !action.enabled;
                if (enabledHere[i]) action.Enable();
            }
        }

        private void UnsubscribeSkip()
        {
            for (var i = 0; i < subscribed.Length; i++)
            {
                if (subscribed[i] == null) continue;
                subscribed[i].performed -= OnSkip;
                if (enabledHere[i]) subscribed[i].Disable();
            }
            subscribed = new InputAction[0];
        }

        // Restores the game, but drops the callback: being disabled means the scene is going away.
        private void OnDisable()
        {
            InputSystem.onAfterUpdate -= FinishAfterFlush;
            onFinished = null;
            Finish();
        }

        private void OnDestroy() => ReleaseTarget();
    }
}
