#if UNITY_EDITOR
using NUnit.Framework;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UltimaChamada.Tests
{
    public class MemoryJournalTests : Ui03KeyboardFixture
    {
        private InvestigationState state;
        private ClueData clue;
        private MemoryData memory;
        private PauseMenu pauseMenu;
        private GameObject pausePanel;
        private MemoryJournalView journal;
        private GameObject overlay;
        private CanvasGroup overlayGroup;
        private RectTransform cardRect;
        private RectTransform counterRect;
        private UnityEngine.UI.Button counterButton;
        private UnityEngine.UI.Button closeButton;
        private UnityEngine.UI.Button backdropButton;
        private TMPro.TMP_Text counterLabel;
        private TMPro.TMP_Text slotTitle;
        private TMPro.TMP_Text slotStatus;
        private TMPro.TMP_Text slotDetail;

        [SetUp]
        public void CreateJournalAndPause()
        {
            var invHost = new GameObject("JournalState");
            owned.Add(invHost);
            state = invHost.AddComponent<InvestigationState>();
            clue = ScriptableObject.CreateInstance<ClueData>();
            owned.Add(clue);
            clue.Initialize("c1", "Carta rasgada", "d1");
            memory = ScriptableObject.CreateInstance<MemoryData>();
            owned.Add(memory);
            memory.Initialize("mem_friendship", "Amizade", "caio", new[] { clue }, "Uma praca e um sino.");

            pausePanel = new GameObject("PausePanel");
            owned.Add(pausePanel);
            pausePanel.SetActive(false);
            var pauseHost = new GameObject("PauseHost");
            owned.Add(pauseHost);
            pauseHost.SetActive(false);
            pauseMenu = pauseHost.AddComponent<PauseMenu>();
            pauseMenu.Configure(Action("Cancel"), scene.Controller, new Behaviour[] { router, scene.Interaction },
                audio, pausePanel, null, null);

            overlay = new GameObject("MemoryOverlay", typeof(RectTransform), typeof(CanvasGroup));
            owned.Add(overlay);
            overlayGroup = overlay.GetComponent<CanvasGroup>();
            backdropButton = overlay.AddComponent<UnityEngine.UI.Button>();

            var card = new GameObject("MemoryCard", typeof(RectTransform));
            owned.Add(card);
            card.transform.SetParent(overlay.transform, false);
            cardRect = (RectTransform)card.transform;

            var closeObj = new GameObject("CloseBtn", typeof(RectTransform));
            owned.Add(closeObj);
            closeButton = closeObj.AddComponent<UnityEngine.UI.Button>();

            var counterObj = new GameObject("CounterBtn", typeof(RectTransform));
            owned.Add(counterObj);
            counterRect = (RectTransform)counterObj.transform;
            counterButton = counterObj.AddComponent<UnityEngine.UI.Button>();
            counterLabel = new GameObject("CounterLabel", typeof(RectTransform)).AddComponent<TMPro.TextMeshProUGUI>();
            owned.Add(counterLabel.gameObject);

            slotTitle = new GameObject("SlotTitle", typeof(RectTransform)).AddComponent<TMPro.TextMeshProUGUI>();
            slotStatus = new GameObject("SlotStatus", typeof(RectTransform)).AddComponent<TMPro.TextMeshProUGUI>();
            slotDetail = new GameObject("SlotDetail", typeof(RectTransform)).AddComponent<TMPro.TextMeshProUGUI>();
            owned.Add(slotTitle.gameObject);
            owned.Add(slotStatus.gameObject);
            owned.Add(slotDetail.gameObject);

            var host = new GameObject("MemoryJournalHost");
            owned.Add(host);
            host.SetActive(false);
            journal = host.AddComponent<MemoryJournalView>();
            journal.Configure(
                state,
                scene.Controller,
                pauseMenu,
                Action("Cancel"),
                null,
                new Behaviour[] { router, scene.Interaction },
                overlay,
                overlayGroup,
                cardRect,
                counterButton,
                closeButton,
                backdropButton,
                counterLabel,
                counterRect,
                new[]
                {
                    new MemoryJournalView.SlotEntry
                    {
                        memory = memory,
                        fallbackTitle = "Memória da Amizade",
                        areaLabel = "Praça",
                        titleLabel = slotTitle,
                        statusLabel = slotStatus,
                        detailLabel = slotDetail
                    },
                    new MemoryJournalView.SlotEntry
                    {
                        memory = null,
                        fallbackTitle = "Memória da Música",
                        areaLabel = "Cafeteria"
                    },
                    new MemoryJournalView.SlotEntry
                    {
                        memory = null,
                        fallbackTitle = "Memória Final",
                        areaLabel = "Torre"
                    }
                });

            pauseMenu.SetMemoryJournal(journal);
            pauseHost.SetActive(true);
            host.SetActive(true);
        }

        private void M() { Release(keyboard.mKey); Press(keyboard.mKey); }

        [Test]
        public void MKeyTogglesJournalAndBlocksGameplayControls()
        {
            Assert.That(journal.IsOpen, Is.False);
            Assert.That(overlay.activeSelf, Is.False);

            M();
            Assert.That(journal.IsOpen, Is.True);
            Assert.That(overlay.activeSelf, Is.True);
            Assert.That(router.enabled, Is.False);
            Assert.That(scene.Interaction.enabled, Is.False);

            E();
            Assert.That(scene.Controller.IsOpen, Is.False, "E must not interact while journal is open.");

            M();
            Assert.That(journal.IsOpen, Is.False);
            Assert.That(overlay.activeSelf, Is.False);
            Assert.That(router.enabled, Is.True);
            Assert.That(scene.Interaction.enabled, Is.True);
        }

        [Test]
        public void EscClosesJournalWithoutOpeningPauseMenu()
        {
            M();
            Assert.That(journal.IsOpen, Is.True);

            Esc();
            Assert.That(journal.IsOpen, Is.False);
            Assert.That(pauseMenu.IsPaused, Is.False, "Esc closing journal must not trigger pause.");
            Assert.That(Time.timeScale, Is.EqualTo(1f));

            Esc();
            Assert.That(pauseMenu.IsPaused, Is.True, "Next Esc pauses normally.");
        }

        [Test]
        public void EAndEscInSameUpdateCloseJournalWithoutInteracting()
        {
            M();
            Release(keyboard.eKey);
            Release(keyboard.escapeKey);
            Press(keyboard.eKey, queueEventOnly: true);
            Press(keyboard.escapeKey, queueEventOnly: true);
            InputSystem.Update();

            Assert.That(journal.IsOpen, Is.False);
            Assert.That(pauseMenu.IsPaused, Is.False);
            Assert.That(scene.Controller.IsOpen, Is.False, "Queued E must not interact as journal closes.");
        }

        [Test]
        public void JournalCannotOpenDuringDialogueOrPause()
        {
            E();
            Assert.That(scene.Controller.IsOpen, Is.True);
            M();
            counterButton.onClick.Invoke();
            Assert.That(journal.IsOpen, Is.False);

            Esc(); // close dialogue
            Esc(); // open pause
            Assert.That(pauseMenu.IsPaused, Is.True);
            M();
            counterButton.onClick.Invoke();
            Assert.That(journal.IsOpen, Is.False);
        }

        [Test]
        public void ButtonsCloseJournalAndDisablingRestoresPreviousControlState()
        {
            scene.Interaction.enabled = false;
            counterButton.onClick.Invoke();
            Assert.That(journal.IsOpen, Is.True);
            closeButton.onClick.Invoke();
            Assert.That(journal.IsOpen, Is.False);
            Assert.That(scene.Interaction.enabled, Is.False, "Must restore exact previous enabled state.");
            Assert.That(router.enabled, Is.True);

            counterButton.onClick.Invoke();
            backdropButton.onClick.Invoke();
            Assert.That(journal.IsOpen, Is.False);

            counterButton.onClick.Invoke();
            journal.enabled = false;
            Assert.That(journal.IsOpen, Is.False);
            Assert.That(router.enabled, Is.True);
        }

        [Test]
        public void RecoveryUpdatesCounterSlotsAndTriggersCounterPop()
        {
            Assert.That(counterLabel.text, Is.EqualTo("Memórias 0/3"));
            Assert.That(slotStatus.text, Is.EqualTo("Não descoberta"));

            state.DiscoverMemory(memory);
            state.DiscoverClue(clue);
            Assert.That(slotStatus.text, Is.EqualTo("Pronta para entregar"));
            Assert.That(slotDetail.text, Does.Contain("[x] Carta rasgada"));

            Assert.That(state.TryReconstruct(memory, "caio"), Is.True);
            Assert.That(counterLabel.text, Is.EqualTo("Memórias 1/3"));
            Assert.That(slotStatus.text, Is.EqualTo("Recuperada"));
            Assert.That(slotDetail.text, Does.Contain("Uma praca e um sino."));

            journal.Tick(0.16f);
            Assert.That(counterRect.localScale.x, Is.GreaterThan(1.01f));
            journal.Tick(0.4f);
            Assert.That(counterRect.localScale.x, Is.EqualTo(1f).Within(1e-3f));
        }

        [Test]
        public void JournalCannotOpenDuringVideoInterludeOrSceneFade()
        {
            var videoClip = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>("Assets/Video/VID_intro.webm");
            Assert.That(videoClip, Is.Not.Null);
            var interlude = Ui04Rig.Interlude(owned, new Behaviour[0], audio);
            var faderHost = new GameObject("FaderHost");
            owned.Add(faderHost);
            var curtain = new GameObject("Curtain", typeof(RectTransform), typeof(CanvasGroup)).GetComponent<CanvasGroup>();
            owned.Add(curtain.gameObject);
            var fader = faderHost.AddComponent<SceneFader>();
            fader.Configure(curtain, 10f, new Behaviour[0], audio);

            journal.ConfigureFlow(interlude, fader);
            interlude.Play(videoClip, null);
            Assert.That(interlude.IsPlaying, Is.True);
            M();
            counterButton.onClick.Invoke();
            Assert.That(journal.IsOpen, Is.False, "M or button must not open journal while video plays.");
            interlude.Skip();
            InputSystem.Update();

            fader.FadeTo("Title");
            Assert.That(fader.IsLeaving, Is.True);
            M();
            counterButton.onClick.Invoke();
            Assert.That(journal.IsOpen, Is.False, "M or button must not open journal during scene fade.");
            faderHost.SetActive(false);
        }

        [Test]
        public void DisablingJournalMidPopResetsCounterScale()
        {
            state.DiscoverMemory(memory);
            state.DiscoverClue(clue);
            Assert.That(state.TryReconstruct(memory, "caio"), Is.True);
            journal.Tick(0.16f);
            Assert.That(counterRect.localScale.x, Is.GreaterThan(1.01f));

            journal.enabled = false;
            Assert.That(counterRect.localScale, Is.EqualTo(Vector3.one));
        }
    }
}
#endif
