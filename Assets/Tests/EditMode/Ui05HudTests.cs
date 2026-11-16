using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Investigation;
using UnityEngine;
using Entry = UltimaChamada.Investigation.InvestigationHudView.Entry;

namespace UltimaChamada.Tests
{
    // UI05-HUD / UI05-OBJ (S4-MA-04): the checklist HUD with more than one memory.
    public class Ui05HudTests
    {
        private readonly List<Object> owned = new List<Object>();
        private InvestigationState state;
        private ClueData bench, photo, sheet, gramophone, cafePhoto, table;
        private MemoryData friendship, music;

        [SetUp]
        public void SetUp()
        {
            var host = new GameObject("State");
            owned.Add(host);
            state = host.AddComponent<InvestigationState>();
            bench = Clue("bench", "Banco");
            photo = Clue("photo", "Fotografia");
            sheet = Clue("fragment_music", "Partitura rasgada");
            gramophone = Clue("gramophone", "Vitrola");
            cafePhoto = Clue("cafe_photo", "Fotografia atrás do balcão");
            table = Clue("table", "Mesa do canto");
            friendship = Memory("friendship", "Amizade", "caio", bench, photo);
            music = Memory("music", "Música", "dona_marta", sheet, gramophone, cafePhoto);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var obj in owned) if (obj != null) Object.DestroyImmediate(obj);
            owned.Clear();
        }

        private ClueData Clue(string id, string title)
        {
            var clue = ScriptableObject.CreateInstance<ClueData>();
            owned.Add(clue);
            clue.Initialize(id, title, "");
            return clue;
        }

        private MemoryData Memory(string id, string title, string owner, params ClueData[] clues)
        {
            var memory = ScriptableObject.CreateInstance<MemoryData>();
            owned.Add(memory);
            memory.Initialize(id, title, owner, clues);
            return memory;
        }

        private Entry[] Both() => new[]
        {
            new Entry(friendship, new[] { bench, photo }),
            new Entry(music, new[] { sheet, gramophone, cafePhoto },
                "Objetivo: investigue a cafeteria.", "Objetivo: siga o caminho até a Torre.",
                "Objetivo: mostre as pistas à Dona Marta.")
        };

        private void RecoverFriendship()
        {
            state.DiscoverMemory(friendship);
            state.DiscoverClue(bench);
            state.DiscoverClue(photo);
            Assert.That(state.TryReconstruct(friendship, "caio"), Is.True);
        }

        private void FindAllMusicClues()
        {
            state.DiscoverMemory(music);
            state.DiscoverClue(sheet);
            state.DiscoverClue(gramophone);
            state.DiscoverClue(cafePhoto);
        }

        // UI05-HUD: one memory renders exactly as before UI05 (the V2 and PracaTeste HUDs do not change).
        [Test]
        public void OneMemoryKeepsThePreviousTextCharacterForCharacter()
        {
            var clues = new[] { bench, photo };
            Assert.That(InvestigationHudView.Format(state, clues, friendship),
                Is.EqualTo("Pistas 0/2\n[ ] ???\n[ ] ???\nMemória: Amizade — não descoberta\n\n" +
                           "Objetivo: explore a praça e procure fragmentos."));
            state.DiscoverMemory(friendship);
            state.DiscoverClue(bench);
            Assert.That(InvestigationHudView.Format(state, clues, friendship),
                Is.EqualTo("Pistas 1/2\n[x] Banco\n[ ] ???\nMemória: Amizade — descoberta\n\n" +
                           "Objetivo: continue procurando pistas (1/2)."));
            state.DiscoverClue(photo);
            Assert.That(state.TryReconstruct(friendship, "caio"), Is.True);
            Assert.That(InvestigationHudView.Format(state, clues, friendship, "Objetivo: atravesse o portão ao norte."),
                Is.EqualTo("Pistas 2/2\n[x] Banco\n[x] Fotografia\nMemória: Amizade — recuperada\n\n" +
                           "Objetivo: atravesse o portão ao norte."));
        }

        [Test]
        public void WithNothingFoundTheFirstMemoryIsActive()
        {
            var text = InvestigationHudView.Format(state, Both());
            Assert.That(InvestigationHudView.ActiveIndex(state, Both()), Is.Zero);
            Assert.That(text, Does.StartWith("Pistas 0/2"));
            Assert.That(text, Does.Not.Contain("Música"), "A later memory stays out of sight until it is the active one.");
        }

        [Test]
        public void ARecoveredMemoryCollapsesAndTheNextShowsItsChecklist()
        {
            RecoverFriendship();
            state.DiscoverMemory(music);
            state.DiscoverClue(gramophone);
            Assert.That(InvestigationHudView.Format(state, Both()),
                Is.EqualTo("Memória: Amizade — recuperada\n\n" +
                           "Pistas 1/3\n[ ] ???\n[x] Vitrola\n[ ] ???\nMemória: Música — descoberta\n\n" +
                           "Objetivo: continue procurando pistas (1/3)."));
        }

        // UI05-OBJ: the area's own phrases before the discovery, with every clue, and after the recovery.
        [Test]
        public void TheAreaUsesItsOwnObjectives()
        {
            RecoverFriendship();
            Assert.That(InvestigationHudView.Format(state, Both()), Does.EndWith("Objetivo: investigue a cafeteria."));
            FindAllMusicClues();
            Assert.That(InvestigationHudView.Format(state, Both()), Does.EndWith("Objetivo: mostre as pistas à Dona Marta."));
            Assert.That(state.TryReconstruct(music, "dona_marta"), Is.True);
            Assert.That(InvestigationHudView.Format(state, Both()), Does.EndWith("Objetivo: siga o caminho até a Torre."));
        }

        [Test]
        public void WithoutOwnObjectivesTheDefaultsStay()
        {
            var plain = new[] { new Entry(friendship, new[] { bench, photo }) };
            state.DiscoverMemory(friendship);
            state.DiscoverClue(bench);
            state.DiscoverClue(photo);
            Assert.That(InvestigationHudView.Format(state, plain), Does.EndWith("Objetivo: mostre as pistas ao Caio."));
        }

        [Test]
        public void WithEverythingRecoveredTheLastMemoryStaysInFull()
        {
            RecoverFriendship();
            FindAllMusicClues();
            Assert.That(state.TryReconstruct(music, "dona_marta"), Is.True);
            var text = InvestigationHudView.Format(state, Both());
            Assert.That(InvestigationHudView.ActiveIndex(state, Both()), Is.EqualTo(1));
            Assert.That(text, Does.StartWith("Memória: Amizade — recuperada\n\nPistas 3/3"));
            Assert.That(text, Does.Contain("Memória: Música — recuperada"));
        }

        // UI05 decision 3: the optional table enriches the scene but never counts.
        [Test]
        public void TheOptionalClueDoesNotCount()
        {
            RecoverFriendship();
            state.DiscoverMemory(music);
            state.DiscoverClue(table);
            var text = InvestigationHudView.Format(state, Both());
            Assert.That(text, Does.Contain("Pistas 0/3"));
            Assert.That(text, Does.Not.Contain("Mesa do canto"));
        }
    }
}
