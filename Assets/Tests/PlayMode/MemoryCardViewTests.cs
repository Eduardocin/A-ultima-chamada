using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Mode = UltimaChamada.UI.MemoryCardView.Mode;

namespace UltimaChamada.Tests
{
    internal static class MemoryCardTestFixture
    {
        public static MemoryCardView Build(Transform parent, InvestigationState state, MemoryData memory,
            DialogueController dialogue, out TMPro.TMP_Text phrase)
        {
            var cardObject = new GameObject("MemoryCard", typeof(RectTransform), typeof(Image));
            cardObject.transform.SetParent(parent, false);
            var rect = (RectTransform)cardObject.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(1, 1);
            rect.anchoredPosition = new Vector2(-24, -24);
            rect.sizeDelta = new Vector2(480, 96);
            cardObject.SetActive(false);
            var frame = cardObject.GetComponent<Image>();
            frame.color = new Color32(0x18, 0x13, 0x28, 0xEB);
            var outline = cardObject.AddComponent<Outline>();
            outline.effectColor = new Color32(0x6D, 0x5F, 0x8A, 0xFF);
            outline.effectDistance = new Vector2(3, 3);

            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(cardObject.transform, false);
            var contentRect = (RectTransform)content.transform;
            contentRect.anchorMin = Vector2.zero;
            contentRect.anchorMax = Vector2.one;
            contentRect.offsetMin = contentRect.offsetMax = Vector2.zero;

            var pieces = new Image[memory.RequiredClues.Count];
            for (var i = 0; i < pieces.Length; i++)
            {
                var piece = new GameObject("Piece" + i, typeof(RectTransform), typeof(Image));
                piece.transform.SetParent(content.transform, false);
                var pieceRect = (RectTransform)piece.transform;
                pieceRect.anchorMin = pieceRect.anchorMax = new Vector2(0, 1);
                pieceRect.pivot = new Vector2(0, 1);
                pieceRect.anchoredPosition = new Vector2(16 + i * 34, -16);
                pieceRect.sizeDelta = new Vector2(28, 20);
                pieces[i] = piece.GetComponent<Image>();
                pieces[i].color = new Color32(0x9D, 0x8F, 0xC4, 0xFF);
            }

            var kicker = Label("Kicker", content.transform, 24);
            var kickerRect = (RectTransform)kicker.transform;
            kickerRect.anchorMin = new Vector2(0, 1);
            kickerRect.anchorMax = new Vector2(1, 1);
            kickerRect.pivot = new Vector2(0, 1);
            kickerRect.offsetMin = new Vector2(16 + pieces.Length * 34 + 8, -44);
            kickerRect.offsetMax = new Vector2(-16, -10);

            phrase = Label("Phrase", content.transform, 28);
            var phraseRect = (RectTransform)phrase.transform;
            phraseRect.anchorMin = Vector2.zero;
            phraseRect.anchorMax = Vector2.one;
            phraseRect.offsetMin = new Vector2(16, 10);
            phraseRect.offsetMax = new Vector2(-16, -46);

            var card = cardObject.AddComponent<MemoryCardView>();
            card.Configure(state, memory, dialogue, content, frame, kicker, phrase, pieces);
            cardObject.SetActive(true);
            return card;
        }

        private static TMPro.TMP_Text Label(string name, Transform parent, float size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var label = go.AddComponent<TMPro.TextMeshProUGUI>();
            label.font = TMPro.TMP_Settings.defaultFontAsset;
            label.fontSize = size;
            label.color = Color.white;
            label.textWrappingMode = TMPro.TextWrappingModes.Normal;
            label.raycastTarget = false;
            return label;
        }
    }

    // UI01-PIECES, UI01-EXPAND, UI01-READY, UI01-RECOVER, UI01-OBJ on a transient canvas (no scene asset).
    public class MemoryCardViewTests
    {
        private readonly List<Object> owned = new List<Object>();
        private InvestigationState state;
        private DialogueController dialogue;
        private DialogueData line;
        private ClueData a, b, c, stranger;
        private MemoryData memory;
        private GameObject cardObject;
        private MemoryCardView card;
        private TMPro.TMP_Text objectiveLabel;
        private ObjectiveView objective;

        private T Own<T>(T obj) where T : Object { owned.Add(obj); return obj; }

        [SetUp]
        public void SetUp()
        {
            state = Own(new GameObject("State")).AddComponent<InvestigationState>();
            dialogue = Own(new GameObject("Dialogue")).AddComponent<DialogueController>();
            line = Own(ScriptableObject.CreateInstance<DialogueData>());
            line.Initialize("Caio", new[] { "Agora lembro." });
            a = Clue("a", "Uma praça");
            b = Clue("b", "duas pessoas");
            c = Clue("c", "alguém esperando");
            stranger = Clue("z", "uma vitrola");
            memory = Own(ScriptableObject.CreateInstance<MemoryData>());
            memory.Initialize("friendship", "Amizade", "caio", new[] { a, b, c }, "Uma praça. Duas pessoas. Alguém que sempre esperava.");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var obj in owned) if (obj != null) Object.DestroyImmediate(obj);
            owned.Clear();
        }

        private ClueData Clue(string id, string fragment)
        {
            var clue = Own(ScriptableObject.CreateInstance<ClueData>());
            clue.Initialize(id, id, "", fragment);
            return clue;
        }

        private static TMPro.TMP_Text Label(Transform parent)
        {
            var go = new GameObject("Label", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.AddComponent<TMPro.TextMeshProUGUI>();
        }

        private void BuildCard(DialogueController controller)
        {
            var canvas = Own(new GameObject("Card UI test", typeof(RectTransform), typeof(Canvas)));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            cardObject = new GameObject("MemoryCard", typeof(RectTransform), typeof(Image));
            cardObject.transform.SetParent(canvas.transform, false);
            cardObject.SetActive(false);
            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(cardObject.transform, false);
            var pieces = new Image[3];
            for (var i = 0; i < pieces.Length; i++)
            {
                var piece = new GameObject("Piece" + i, typeof(RectTransform), typeof(Image));
                piece.transform.SetParent(content.transform, false);
                pieces[i] = piece.GetComponent<Image>();
            }
            card = cardObject.AddComponent<MemoryCardView>();
            card.Configure(state, memory, controller, content, cardObject.GetComponent<Image>(),
                Label(content.transform), Label(content.transform), pieces);

            var objectiveObject = new GameObject("Objective", typeof(RectTransform));
            objectiveObject.transform.SetParent(canvas.transform, false);
            objectiveObject.SetActive(false);
            objectiveLabel = Label(objectiveObject.transform);
            objective = objectiveObject.AddComponent<ObjectiveView>();
            objective.Configure(state, memory, objectiveLabel);
        }

        private void Show()
        {
            cardObject.SetActive(true);
            objective.gameObject.SetActive(true);
        }

        // Adendo UI01 (ADR-006): the card only reacts after the memory is discovered.
        private void Discover()
        {
            Assert.That(state.DiscoverMemory(memory), Is.True);
            card.Tick(5f);
        }

        private void Recover()
        {
            state.DiscoverMemory(memory);
            state.DiscoverClue(a);
            state.DiscoverClue(b);
            state.DiscoverClue(c);
            Assert.That(state.TryReconstruct(memory, "caio"), Is.True);
        }

        [Test]
        public void HiddenUntilMemoryIsDiscovered()
        {
            memory.Initialize("friendship", "Amizade", "caio", new[] { a, b, c }, "", "Era fim de tarde");
            BuildCard(dialogue);
            Show();
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Hidden));
            state.DiscoverClue(b);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Hidden), "Clues before the fragment keep the card hidden.");
            Assert.That(card.FilledPieces, Is.EqualTo(0));
            state.DiscoverMemory(memory);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Expanded));
            Assert.That(card.Phrase, Is.EqualTo("<color=#E0B45A>Era fim de tarde…</color> duas pessoas…"));
            Assert.That(card.FilledPieces, Is.EqualTo(1), "A clue found earlier still fills its piece.");
            card.Tick(4.01f);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Compact));
        }

        [Test]
        public void DiscoveredWithoutCluesOrOpeningShowsEllipsis()
        {
            BuildCard(dialogue);
            Show();
            Discover();
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Compact));
            Assert.That(card.Phrase, Is.EqualTo("…"));
            Assert.That(card.FilledPieces, Is.EqualTo(0));
        }

        [Test]
        public void FirstClueExpandsThenCollapses()
        {
            BuildCard(dialogue);
            Show();
            Discover();
            state.DiscoverClue(a);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Expanded));
            Assert.That(card.Phrase, Does.Contain("<color=#E0B45A>Uma praça…</color>"));
            Assert.That(card.FilledPieces, Is.EqualTo(1));
            card.Tick(4.01f);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Compact));
        }

        [Test]
        public void SecondClueRestartsExpansionAndMovesHighlight()
        {
            BuildCard(dialogue);
            Show();
            Discover();
            state.DiscoverClue(a);
            card.Tick(3f);
            state.DiscoverClue(b);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Expanded));
            Assert.That(card.Phrase, Is.EqualTo("Uma praça… <color=#E0B45A>duas pessoas…</color>"));
            card.Tick(3f);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Expanded), "The second clue restarts the timer.");
            card.Tick(1.1f);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Compact));
        }

        [Test]
        public void ClueDuringOpenDialogueStillExpands()
        {
            BuildCard(dialogue);
            Show();
            Discover();
            Assert.That(dialogue.TryOpen(line), Is.True);
            state.DiscoverClue(a);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Expanded));
        }

        [Test]
        public void UnrelatedClueChangesNothing()
        {
            BuildCard(dialogue);
            Show();
            Discover();
            state.DiscoverClue(stranger);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Compact));
            Assert.That(card.FilledPieces, Is.EqualTo(0));
        }

        [Test]
        public void CompletingTheMemoryExpandsGoldenWithoutHighlight()
        {
            BuildCard(dialogue);
            Show();
            Discover();
            state.DiscoverClue(a);
            state.DiscoverClue(b);
            Assert.That(card.IsGolden, Is.False);
            state.DiscoverClue(c);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Expanded));
            Assert.That(card.IsGolden, Is.True);
            Assert.That(card.FilledPieces, Is.EqualTo(3));
            Assert.That(card.Phrase, Is.EqualTo(MemoryCardText.Reconstructed(memory)));
            Assert.That(card.Phrase, Does.Not.Contain("<color"));
        }

        [Test]
        public void ReadyPaintsPiecesAndPhraseGold()
        {
            BuildCard(dialogue);
            Show();
            Discover();
            state.DiscoverClue(a);
            var lilacPiece = PieceColors()[0];
            state.DiscoverClue(b);
            state.DiscoverClue(c);
            var gold = (Color)new Color32(0xE0, 0xB4, 0x5A, 0xFF);
            foreach (var color in PieceColors()) Assert.That(color, Is.EqualTo(gold));
            Assert.That(lilacPiece, Is.Not.EqualTo(gold), "Pieces are lilac before the memory is reconstructed.");
            Assert.That(card.GetComponentsInChildren<TMPro.TMP_Text>(true).Single(t => t.text == card.Phrase).color, Is.EqualTo(gold));
        }

        private Color[] PieceColors() => card.GetComponentsInChildren<Image>(true).Where(i => i.name.StartsWith("Piece")).Select(i => i.color).ToArray();

        [Test]
        public void RecoveryWaitsForDialogueToClose()
        {
            BuildCard(dialogue);
            Show();
            Discover();
            state.DiscoverClue(a);
            state.DiscoverClue(b);
            state.DiscoverClue(c);
            Assert.That(dialogue.TryOpen(line), Is.True);
            Assert.That(state.TryReconstruct(memory, "caio"), Is.True);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Recovering));
            Assert.That(card.IsGolden, Is.True);
            card.Tick(10f);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Recovering), "Counting starts only after the dialogue closes.");
            dialogue.Close();
            card.Tick(2.9f);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Recovering));
            card.Tick(0.11f);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Hidden));
        }

        [Test]
        public void RecoveryWithoutDialogueCountsFromEvent()
        {
            BuildCard(null);
            Show();
            Recover();
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Recovering));
            card.Tick(3.01f);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Hidden));
        }

        [Test]
        public void AlreadyRecoveredStartsHidden()
        {
            BuildCard(dialogue);
            Recover();
            Show();
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Hidden));
            Assert.That(cardObject.GetComponent<Image>().enabled, Is.False, "No card background flashes.");
            Assert.That(cardObject.transform.Find("Content").gameObject.activeSelf, Is.False);
            card.Tick(5f);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Hidden));
        }

        [Test]
        public void ReenablingWithProgressStartsCompact()
        {
            BuildCard(dialogue);
            Show();
            Discover();
            state.DiscoverClue(a);
            cardObject.SetActive(false);
            cardObject.SetActive(true);
            Assert.That(card.CurrentMode, Is.EqualTo(Mode.Compact));
            Assert.That(card.Phrase, Is.EqualTo("Uma praça…"));
        }

        [Test]
        public void ObjectiveViewHasNoDigits()
        {
            BuildCard(dialogue);
            Show();
            Assert.That(objectiveLabel.text, Is.EqualTo("Objetivo: explore a praça e procure fragmentos."));
            state.DiscoverMemory(memory);
            Assert.That(objectiveLabel.text, Is.EqualTo("Objetivo: continue procurando pistas."));
            state.DiscoverClue(a);
            Assert.That(objectiveLabel.text, Is.EqualTo("Objetivo: continue procurando pistas."));
            state.DiscoverClue(b);
            state.DiscoverClue(c);
            Assert.That(objectiveLabel.text, Is.EqualTo("Objetivo: descubra a quem pertence esta memória."));
            state.TryReconstruct(memory, "caio");
            Assert.That(objectiveLabel.text, Does.Contain("portão ao sul").And.Not.Match(@"\d"));
        }
    }
}
