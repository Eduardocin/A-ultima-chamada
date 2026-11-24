using NUnit.Framework;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    public class UiThemeAndJournalLogicTests
    {
        [Test]
        public void EaseOutCubicClampsAndEvaluatesExpectedCurve()
        {
            Assert.That(UiMotion.EaseOutCubic(-0.5f), Is.EqualTo(0f).Within(1e-5f));
            Assert.That(UiMotion.EaseOutCubic(0f), Is.EqualTo(0f).Within(1e-5f));
            Assert.That(UiMotion.EaseOutCubic(0.5f), Is.EqualTo(0.875f).Within(1e-5f));
            Assert.That(UiMotion.EaseOutCubic(1f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(UiMotion.EaseOutCubic(1.5f), Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void AdvanceMovesLinearlyAndCompletesInstantlyWhenDurationIsZero()
        {
            Assert.That(UiMotion.Advance(0f, 1f, 0.35f, 0.7f), Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(UiMotion.Advance(0.5f, 1f, 0.7f, 0.7f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(UiMotion.Advance(0f, 1f, 0f, 0f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(UiMotion.Advance(1f, 0f, 0.2f, 0.4f), Is.EqualTo(0.5f).Within(1e-5f));
        }

        [Test]
        public void PopScalePeaksInMiddleAndReturnsToOne()
        {
            Assert.That(UiMotion.PopScale(0f, 1.1f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(UiMotion.PopScale(0.5f, 1.1f), Is.GreaterThan(1.05f));
            Assert.That(UiMotion.PopScale(1f, 1.1f), Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void ThemePaletteMatchesBeforeAndAfterSpecColors()
        {
            AssertColor(UiThemePalette.PanelBorder(0f), 0x73, 0x5B, 0x86, 0xFF);
            AssertColor(UiThemePalette.PanelBorder(1f), 0xA6, 0x84, 0x4E, 0xFF);
            AssertColor(UiThemePalette.HighlightBorder(0f), 0xA3, 0x7E, 0xB1, 0xFF);
            AssertColor(UiThemePalette.HighlightBorder(1f), 0xE0, 0xB4, 0x5A, 0xFF);
            AssertColor(UiThemePalette.Accent(0f), 0xC7, 0xA0, 0xDC, 0xFF);
            AssertColor(UiThemePalette.Accent(1f), 0xE0, 0xB4, 0x5A, 0xFF);

            var mid = UiThemePalette.PanelBorder(0.5f);
            var expectedMid = Color.Lerp(UiThemePalette.BeforePanelBorder, UiThemePalette.AfterPanelBorder, 0.5f);
            Assert.That(mid.r, Is.EqualTo(expectedMid.r).Within(1e-3f));
            Assert.That(mid.g, Is.EqualTo(expectedMid.g).Within(1e-3f));
            Assert.That(mid.b, Is.EqualTo(expectedMid.b).Within(1e-3f));
        }

        private static void AssertColor(Color actual, byte r, byte g, byte b, byte a)
        {
            var expected = (Color)new Color32(r, g, b, a);
            Assert.That(actual.r, Is.EqualTo(expected.r).Within(1e-3f));
            Assert.That(actual.g, Is.EqualTo(expected.g).Within(1e-3f));
            Assert.That(actual.b, Is.EqualTo(expected.b).Within(1e-3f));
            Assert.That(actual.a, Is.EqualTo(expected.a).Within(1e-3f));
        }

        [Test]
        public void InvestigationHudFormatSupportsReadyOverrideAndHidingObjectiveLine()
        {
            var host = new GameObject("HudFormatTest");
            var state = host.AddComponent<InvestigationState>();
            var c1 = ScriptableObject.CreateInstance<ClueData>();
            var c2 = ScriptableObject.CreateInstance<ClueData>();
            c1.Initialize("c1", "Partitura", "d1");
            c2.Initialize("c2", "Vitrola", "d2");
            var memory = ScriptableObject.CreateInstance<MemoryData>();
            memory.Initialize("mem_music", "Musica", "marta", new[] { c1, c2 });
            try
            {
                state.DiscoverMemory(memory);
                state.DiscoverClue(c1);
                var partial = InvestigationHudView.Format(state, new[] { c1, c2 }, memory);
                Assert.That(partial, Does.Contain("(1/2)"));

                state.DiscoverClue(c2);
                var defaultReady = InvestigationHudView.Format(state, new[] { c1, c2 }, memory);
                Assert.That(defaultReady, Does.Contain("mostre as pistas ao Caio"));

                var martaReady = InvestigationHudView.Format(
                    state, new[] { c1, c2 }, memory,
                    recoveredObjective: "Objetivo: saia pela porta.",
                    readyObjective: "Objetivo: mostre as pistas à Dona Marta.",
                    showObjectiveLine: true);
                Assert.That(martaReady, Does.Contain("Dona Marta"));

                var compact = InvestigationHudView.Format(
                    state, new[] { c1, c2 }, memory,
                    recoveredObjective: "Objetivo: saia pela porta.",
                    readyObjective: "Objetivo: mostre as pistas à Dona Marta.",
                    showObjectiveLine: false);
                Assert.That(compact, Does.Contain("Pistas 2/2"));
                Assert.That(compact, Does.Not.Contain("Objetivo:"));
            }
            finally
            {
                Object.DestroyImmediate(host);
                Object.DestroyImmediate(c1);
                Object.DestroyImmediate(c2);
                Object.DestroyImmediate(memory);
            }
        }

        [Test]
        public void MultiMemoryHudOmitsObjectiveLineWhenShowObjectiveLineIsFalse()
        {
            var host = new GameObject("MultiMemoryHudTest");
            var state = host.AddComponent<InvestigationState>();

            var c1 = ScriptableObject.CreateInstance<ClueData>();
            var c2 = ScriptableObject.CreateInstance<ClueData>();
            c1.Initialize("c1", "Carta", "d1");
            c2.Initialize("c2", "Partitura", "d2");
            var friendship = ScriptableObject.CreateInstance<MemoryData>();
            friendship.Initialize("friendship", "Amizade", "caio", new[] { c1 });
            var music = ScriptableObject.CreateInstance<MemoryData>();
            music.Initialize("music", "Música", "marta", new[] { c2 });

            try
            {
                state.DiscoverMemory(friendship);
                state.DiscoverClue(c1);
                Assert.That(state.TryReconstruct(friendship, "caio"), Is.True);
                state.DiscoverMemory(music);
                state.DiscoverClue(c2);

                var entries = new[]
                {
                    new InvestigationHudView.Entry(friendship, new[] { c1 }),
                    new InvestigationHudView.Entry(music, new[] { c2 },
                        exploreObjective: "Objetivo: investigue a cafeteria.",
                        recoveredObjective: "Objetivo: siga até a Torre.",
                        readyObjective: "Objetivo: mostre as pistas à Dona Marta.")
                };

                var withObj = InvestigationHudView.Format(state, entries);
                Assert.That(withObj, Does.StartWith("Memória: Amizade — recuperada\n\nPistas 1/1"));
                Assert.That(withObj, Does.Contain("Objetivo: mostre as pistas à Dona Marta."));

                var withoutObj = InvestigationHudView.Format(state, entries, showObjectiveLine: false);
                Assert.That(withoutObj, Does.StartWith("Memória: Amizade — recuperada\n\nPistas 1/1"));
                Assert.That(withoutObj, Does.Not.Contain("Objetivo:"));
            }
            finally
            {
                Object.DestroyImmediate(host);
                Object.DestroyImmediate(c1);
                Object.DestroyImmediate(c2);
                Object.DestroyImmediate(friendship);
                Object.DestroyImmediate(music);
            }
        }

        [Test]
        public void MemoryOverlayBackdropClosesJournalOnlyOnDirectBackdropClick()
        {
            var host = new GameObject("BackdropTestHost");
            host.SetActive(false);
            var overlay = new GameObject("Overlay", typeof(RectTransform), typeof(CanvasGroup));
            var card = new GameObject("Card", typeof(RectTransform));
            card.transform.SetParent(overlay.transform, false);
            var backdrop = overlay.AddComponent<MemoryOverlayBackdrop>();
            var journal = host.AddComponent<MemoryJournalView>();
            var so = new SerializedObject(journal);
            so.FindProperty("overlayRoot").objectReferenceValue = overlay;
            so.FindProperty("overlayCanvasGroup").objectReferenceValue = overlay.GetComponent<CanvasGroup>();
            so.FindProperty("journalCardRect").objectReferenceValue = card.transform;
            so.ApplyModifiedPropertiesWithoutUndo();
            backdrop.Configure(journal);
            host.SetActive(true);

            try
            {
                journal.Open();
                Assert.That(journal.IsOpen, Is.True);

                var clickOnCard = new PointerEventData(EventSystem.current)
                {
                    pointerCurrentRaycast = new RaycastResult { gameObject = card }
                };
                backdrop.OnPointerClick(clickOnCard);
                Assert.That(journal.IsOpen, Is.True, "Clicking inside the journal card must not close the modal.");

                var clickOnBackdrop = new PointerEventData(EventSystem.current)
                {
                    pointerCurrentRaycast = new RaycastResult { gameObject = overlay }
                };
                backdrop.OnPointerClick(clickOnBackdrop);
                Assert.That(journal.IsOpen, Is.False, "Clicking the dim backdrop must close the modal.");
            }
            finally
            {
                Object.DestroyImmediate(overlay);
                Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void ObjectiveBannerFormatUsesAreaOverridesAndNoForbiddenGlyphs()
        {
            var undiscovered = ObjectiveBannerView.FormatObjective(
                0, 3, false, false,
                "Explore a cafeteria e procure fragmentos.",
                "Mostre as pistas à Dona Marta.",
                "Saia pela porta restaurada.");
            Assert.That(undiscovered, Is.EqualTo("Explore a cafeteria e procure fragmentos."));

            var partial = ObjectiveBannerView.FormatObjective(
                1, 3, false, true,
                "Explore a cafeteria e procure fragmentos.",
                "Mostre as pistas à Dona Marta.",
                "Saia pela porta restaurada.");
            Assert.That(partial, Does.Contain("(1/3)"));

            var ready = ObjectiveBannerView.FormatObjective(
                3, 3, false, true,
                "Explore a cafeteria e procure fragmentos.",
                "Mostre as pistas à Dona Marta.",
                "Saia pela porta restaurada.");
            Assert.That(ready, Is.EqualTo("Mostre as pistas à Dona Marta."));

            var recovered = ObjectiveBannerView.FormatObjective(
                3, 3, true, true,
                "Explore a cafeteria e procure fragmentos.",
                "Mostre as pistas à Dona Marta.",
                "Saia pela porta restaurada.");
            Assert.That(recovered, Is.EqualTo("Saia pela porta restaurada."));

            foreach (var sample in new[] { undiscovered, partial, ready, recovered })
                AssertNoForbiddenGlyphs(sample);
        }

        private static void AssertNoForbiddenGlyphs(string text)
        {
            Assert.That(text, Does.Not.Contain("◇"));
            Assert.That(text, Does.Not.Contain("✦"));
            Assert.That(text, Does.Not.Contain("▼"));
            Assert.That(text, Does.Not.Contain("✓"));
        }

        [Test]
        public void MemoryJournalFormatCounterClampsAndFormatsCorrectly()
        {
            Assert.That(MemoryJournalView.FormatCounter(0, 3), Is.EqualTo("Memórias 0/3"));
            Assert.That(MemoryJournalView.FormatCounter(1, 3), Is.EqualTo("Memórias 1/3"));
            Assert.That(MemoryJournalView.FormatCounter(-2, 3), Is.EqualTo("Memórias 0/3"));
            Assert.That(MemoryJournalView.FormatCounter(5, 3), Is.EqualTo("Memórias 3/3"));
            Assert.That(MemoryJournalView.FormatCounter(0, 0), Is.EqualTo("Memórias 0/1"));
        }

        [Test]
        public void MemoryJournalFormatSlotCoversAllStagesWithSafeAsciiClues()
        {
            var host = new GameObject("JournalFormatTest");
            var state = host.AddComponent<InvestigationState>();
            var c1 = ScriptableObject.CreateInstance<ClueData>();
            var c2 = ScriptableObject.CreateInstance<ClueData>();
            c1.Initialize("c1", "Carta rasgada", "d1");
            c2.Initialize("c2", "Bilhete no banco", "d2");
            var memory = ScriptableObject.CreateInstance<MemoryData>();
            memory.Initialize("mem_friendship", "Amizade", "caio", new[] { c1, c2 }, "Uma praca e um sino.");
            try
            {
                var s0 = MemoryJournalView.FormatSlot(state, memory, "Memória da Amizade", "Praça");
                Assert.That(s0.title, Is.EqualTo("Memória da Amizade"));
                Assert.That(s0.status, Is.EqualTo("Não descoberta"));
                Assert.That(s0.detail, Does.Contain("Praça"));
                AssertNoForbiddenGlyphs(s0.detail);

                state.DiscoverMemory(memory);
                state.DiscoverClue(c1);
                var s1 = MemoryJournalView.FormatSlot(state, memory, "Memória da Amizade", "Praça");
                Assert.That(s1.status, Is.EqualTo("Em investigação"));
                Assert.That(s1.detail, Does.Contain("[x] Carta rasgada"));
                Assert.That(s1.detail, Does.Contain("[ ] ???"));
                AssertNoForbiddenGlyphs(s1.detail);

                state.DiscoverClue(c2);
                var s2 = MemoryJournalView.FormatSlot(state, memory, "Memória da Amizade", "Praça");
                Assert.That(s2.status, Is.EqualTo("Pronta para entregar"));
                AssertNoForbiddenGlyphs(s2.detail);

                Assert.That(state.TryReconstruct(memory, "caio"), Is.True);
                var s3 = MemoryJournalView.FormatSlot(state, memory, "Memória da Amizade", "Praça");
                Assert.That(s3.status, Is.EqualTo("Recuperada"));
                Assert.That(s3.detail, Does.Contain("Uma praca e um sino."));
                AssertNoForbiddenGlyphs(s3.detail);
            }
            finally
            {
                Object.DestroyImmediate(host);
                Object.DestroyImmediate(c1);
                Object.DestroyImmediate(c2);
                Object.DestroyImmediate(memory);
            }
        }

        [Test]
        public void PixelArtReactiveBorderAndHudPrefabFollowUi09GridAndSeparateNotifBorder()
        {
            var uiPanel = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Panel.png");
            var uiButton = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Button.png");
            var pixelBorder = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Generated/UC_PixelBorder.png");
            var diamond = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Generated/UC_IconDiamond.png");
            var star = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Generated/UC_IconStar.png");
            var arrow = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Generated/UC_IconArrowDown.png");

            Assert.That(uiPanel, Is.Not.Null);
            Assert.That(uiButton, Is.Not.Null);
            Assert.That(pixelBorder, Is.Not.Null, "Missing UC_PixelBorder.png for reactive UI09 pixel-art frame.");
            Assert.That(diamond, Is.Not.Null);
            Assert.That(star, Is.Not.Null);
            Assert.That(arrow, Is.Not.Null);
            Assert.That(pixelBorder.border, Is.EqualTo(new Vector4(5, 5, 5, 5)));
            Assert.That(pixelBorder.pixelsPerUnit, Is.EqualTo(100f));
            var borderImporter = (TextureImporter)AssetImporter.GetAtPath("Assets/Art/UI/Generated/UC_PixelBorder.png");
            Assert.That(borderImporter.filterMode, Is.EqualTo(FilterMode.Point));
            Assert.That(borderImporter.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed));

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/UltimaChamadaHudCanvas.prefab");
            Assert.That(prefab, Is.Not.Null);
            Assert.That(prefab.GetComponent<UiThemePaletteController>(), Is.Not.Null);
            Assert.That(prefab.GetComponent<MemoryJournalView>(), Is.Not.Null);
            Assert.That(prefab.GetComponentInChildren<ObjectiveBannerView>(true), Is.Not.Null);
            foreach (var t in prefab.GetComponentsInChildren<Transform>(true))
                Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject), Is.Zero, t.name);

            // Every Button in prefab must use UI_Button, and UI04_MemoryOverlay must use MemoryOverlayBackdrop without Button.
            foreach (var button in prefab.GetComponentsInChildren<Button>(true))
                Assert.That(((Image)button.targetGraphic).sprite.name, Is.EqualTo("UI_Button"), button.name);
            var overlay = prefab.transform.Find("UI04_MemoryOverlay");
            Assert.That(overlay, Is.Not.Null);
            Assert.That(overlay.GetComponent<Button>(), Is.Null);
            Assert.That(overlay.GetComponent<MemoryOverlayBackdrop>(), Is.Not.Null);

            var banner = prefab.transform.Find("UI04_ObjectiveBanner") as RectTransform;
            Assert.That(banner, Is.Not.Null);
            Assert.That(banner.GetComponent<Image>().sprite.name, Is.EqualTo("UI_Panel"));
            Assert.That(banner.GetComponent<Image>().pixelsPerUnitMultiplier, Is.EqualTo(0.4f).Within(1e-4f));
            Assert.That(banner.Find("UI04_Border").GetComponent<Image>().sprite.name, Is.EqualTo("UC_PixelBorder"));
            Assert.That(banner.Find("UI04_Border").GetComponent<Image>().pixelsPerUnitMultiplier, Is.EqualTo(0.4f).Within(1e-4f));
            Assert.That(banner.sizeDelta.x, Is.GreaterThanOrEqualTo(600f));
            var objTextObj = banner.Find("UI04_ObjectiveText");
            Assert.That(objTextObj, Is.Not.Null);
            var objTextComp = objTextObj.GetComponent("TextMeshProUGUI");
            Assert.That(objTextComp, Is.Not.Null);
            Assert.That(new SerializedObject(objTextComp).FindProperty("m_enableAutoSizing").boolValue, Is.True);

            var notifBorder = prefab.transform.Find("Notification/UI04_Border")?.GetComponent<Graphic>();
            Assert.That(notifBorder, Is.Not.Null);
            var themeSo = new SerializedObject(prefab.GetComponent<UiThemePaletteController>());
            var highlights = themeSo.FindProperty("highlightBorders");
            for (var i = 0; i < highlights.arraySize; i++)
                Assert.That(highlights.GetArrayElementAtIndex(i).objectReferenceValue, Is.Not.SameAs(notifBorder),
                    "Notification border must be owned exclusively by NotificationAnimator.");
        }

        [Test]
        public void PlazaV2SceneHidesLegacyInstructionsKeepsDialogueControlsInsidePanelAndSeparatesNotifBorder()
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/PlazaTerrainV2Prototype.unity");
            try
            {
                GameObject instructions = null;
                RectTransform dialoguePanel = null;
                RectTransform dialogueControls = null;
                Graphic notifBorder = null;
                UiThemePaletteController theme = null;

                foreach (var root in scene.GetRootGameObjects())
                {
                    foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    {
                        if (t.name == "Instructions") instructions = t.gameObject;
                        if (t.name == "DialoguePanel")
                        {
                            dialoguePanel = t as RectTransform;
                            dialogueControls = t.Find("Controls") as RectTransform;
                        }
                        if (t.name == "Notification")
                            notifBorder = t.Find("UI04_Border")?.GetComponent<Graphic>();
                    }
                    if (theme == null) theme = root.GetComponentInChildren<UiThemePaletteController>(true);
                }

                if (instructions != null)
                    Assert.That(instructions.activeSelf, Is.False, "Legacy Instructions panel must be hidden.");

                Assert.That(dialoguePanel, Is.Not.Null);
                Assert.That(dialogueControls, Is.Not.Null);
                var bottomY = dialogueControls.anchoredPosition.y - dialogueControls.sizeDelta.y;
                Assert.That(bottomY, Is.GreaterThanOrEqualTo(-dialoguePanel.sizeDelta.y),
                    "DialoguePanel/Controls must stay inside DialoguePanel bounds.");

                Assert.That(theme, Is.Not.Null);
                Assert.That(notifBorder, Is.Not.Null);
                var themeSo = new SerializedObject(theme);
                var highlights = themeSo.FindProperty("highlightBorders");
                for (var i = 0; i < highlights.arraySize; i++)
                    Assert.That(highlights.GetArrayElementAtIndex(i).objectReferenceValue, Is.Not.SameAs(notifBorder));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
