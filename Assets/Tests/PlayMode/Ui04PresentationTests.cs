using System.Collections.Generic;
using NUnit.Framework;
using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    public class Ui04PresentationTests
    {
        private readonly List<Object> owned = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            for (var i = owned.Count - 1; i >= 0; i--)
                if (owned[i] != null) Object.DestroyImmediate(owned[i]);
            owned.Clear();
        }

        private T Own<T>(T item) where T : Object { owned.Add(item); return item; }

        private (InvestigationState state, MemoryData memory, ClueData clue) CreateInvestigation()
        {
            var host = Own(new GameObject("UI04 Investigation"));
            var state = host.AddComponent<InvestigationState>();
            var clue = Own(ScriptableObject.CreateInstance<ClueData>());
            clue.Initialize("clue_1", "Carta rasgada", "Uma carta antiga.");
            var memory = Own(ScriptableObject.CreateInstance<MemoryData>());
            memory.Initialize("mem_friendship", "Amizade", "caio", new[] { clue }, "Uma praca e um sino.", "Uma praca");
            return (state, memory, clue);
        }

        private UnityEngine.UI.Image CreateGraphic(string name)
        {
            var obj = Own(new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image)));
            return obj.GetComponent<UnityEngine.UI.Image>();
        }

        [Test]
        public void ThemeControllerStartsBeforeAndTransitionsSmoothlyToGoldOnRecovery()
        {
            var (state, memory, clue) = CreateInvestigation();
            var panelBorder = CreateGraphic("PanelBorder");
            var highlightBorder = CreateGraphic("HighlightBorder");
            var accent = CreateGraphic("Accent");

            var host = Own(new GameObject("ThemeHost"));
            host.SetActive(false);
            var controller = host.AddComponent<UiThemePaletteController>();
            controller.Configure(
                state,
                memory,
                new Graphic[] { panelBorder },
                new Graphic[] { highlightBorder },
                new Graphic[] { accent },
                0.7f);
            host.SetActive(true);

            Assert.That(controller.AfterWeight, Is.EqualTo(0f).Within(1e-5f));
            AssertColor(panelBorder.color, UiThemePalette.BeforePanelBorder);
            AssertColor(highlightBorder.color, UiThemePalette.BeforeHighlightBorder);
            AssertColor(accent.color, UiThemePalette.BeforeAccent);

            state.DiscoverMemory(memory);
            state.DiscoverClue(clue);
            Assert.That(state.TryReconstruct(memory, "caio"), Is.True);

            controller.Tick(0.35f);
            Assert.That(controller.AfterWeight, Is.EqualTo(0.5f).Within(1e-4f));
            AssertColor(panelBorder.color, UiThemePalette.PanelBorder(0.5f));

            controller.Tick(0.35f);
            Assert.That(controller.AfterWeight, Is.EqualTo(1f).Within(1e-4f));
            AssertColor(panelBorder.color, UiThemePalette.AfterPanelBorder);
            AssertColor(highlightBorder.color, UiThemePalette.AfterHighlightBorder);
            AssertColor(accent.color, UiThemePalette.AfterAccent);
        }

        [Test]
        public void ThemeControllerStartsImmediatelyGoldWhenAlreadyRecovered()
        {
            var (state, memory, clue) = CreateInvestigation();
            state.DiscoverMemory(memory);
            state.DiscoverClue(clue);
            Assert.That(state.TryReconstruct(memory, "caio"), Is.True);

            var panelBorder = CreateGraphic("PanelBorder");
            var host = Own(new GameObject("ThemeHostRecovered"));
            host.SetActive(false);
            var controller = host.AddComponent<UiThemePaletteController>();
            controller.Configure(state, memory, new Graphic[] { panelBorder }, null, null, 0.7f);
            host.SetActive(true);

            Assert.That(controller.AfterWeight, Is.EqualTo(1f).Within(1e-5f));
            AssertColor(panelBorder.color, UiThemePalette.AfterPanelBorder);
        }

        [Test]
        public void ThemeControllerHandlesNullReferencesSafely()
        {
            var host = Own(new GameObject("ThemeHostNulls"));
            var controller = host.AddComponent<UiThemePaletteController>();
            Assert.DoesNotThrow(() => controller.Configure(null, null, new Graphic[] { null }, null, null, 0.5f));
            Assert.DoesNotThrow(() => controller.Tick(0.2f));
        }

        [Test]
        public void ObjectiveBannerUpdatesTextWithCrossfadeAndIconPulse()
        {
            var (state, memory, clue) = CreateInvestigation();
            var labelObj = Own(new GameObject("ObjLabel", typeof(RectTransform)));
            var label = labelObj.AddComponent<TMPro.TextMeshProUGUI>();
            var subObj = Own(new GameObject("SubLabel", typeof(RectTransform)));
            var sub = subObj.AddComponent<TMPro.TextMeshProUGUI>();
            var iconObj = Own(new GameObject("Icon", typeof(RectTransform)));
            var iconRect = (RectTransform)iconObj.transform;

            var host = Own(new GameObject("ObjectiveBannerHost"));
            host.SetActive(false);
            var banner = host.AddComponent<ObjectiveBannerView>();
            banner.Configure(
                state, memory, label, sub, iconRect,
                "Cafeteria · WASD mover · Esc pausa",
                "Explore a cafeteria e procure fragmentos.",
                "Mostre as pistas à Dona Marta.",
                "Saia pela porta restaurada.");
            host.SetActive(true);

            Assert.That(label.text, Is.EqualTo("Explore a cafeteria e procure fragmentos."));
            Assert.That(sub.text, Is.EqualTo("Cafeteria · WASD mover · Esc pausa"));
            Assert.That(label.alpha, Is.EqualTo(1f).Within(1e-4f));

            state.DiscoverMemory(memory);
            state.DiscoverClue(clue);
            Assert.That(label.text, Is.EqualTo("Mostre as pistas à Dona Marta."));
            banner.Tick(0.08f);
            Assert.That(iconRect.localScale.x, Is.GreaterThan(1.01f));
            banner.Tick(0.5f);
            Assert.That(label.alpha, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(iconRect.localScale.x, Is.EqualTo(1f).Within(1e-3f));
        }

        [Test]
        public void ObjectiveBannerHandlesNullOptionalReferencesSafely()
        {
            var host = Own(new GameObject("ObjectiveBannerNulls"));
            var banner = host.AddComponent<ObjectiveBannerView>();
            Assert.DoesNotThrow(() => banner.Configure(null, null, null, null, null, "", "", "", ""));
            Assert.DoesNotThrow(() => banner.Tick(0.2f));
        }

#if UNITY_EDITOR
        [Test]
        public void MultiMemoryHudComponentRespectsShowObjectiveLineFlag()
        {
            var (state, memory, clue) = CreateInvestigation();
            var labelObj = Own(new GameObject("HudLabel", typeof(RectTransform)));
            var label = labelObj.AddComponent<TMPro.TextMeshProUGUI>();
            var host = Own(new GameObject("MultiHudHost"));
            host.SetActive(false);
            var hud = host.AddComponent<InvestigationHudView>();
            hud.Configure(state, label, new[]
            {
                new InvestigationHudView.Entry(memory, new[] { clue },
                    exploreObjective: "Objetivo: investigue a cafeteria.",
                    recoveredObjective: "Objetivo: siga adiante.",
                    readyObjective: "Objetivo: mostre as pistas à Dona Marta.")
            });
            var so = new SerializedObject(hud);
            so.FindProperty("showObjectiveLine").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
            host.SetActive(true);

            state.DiscoverMemory(memory);
            state.DiscoverClue(clue);
            Assert.That(label.text, Does.Contain("Pistas 1/1"));
            Assert.That(label.text, Does.Not.Contain("Objetivo:"));
        }
#endif

#if UNITY_EDITOR
        [Test]
        public void PromptAnimatorStripsPrefixAnimatesEntranceAndPulsesKeycap()
        {
            var root = Own(new GameObject("PromptRoot", typeof(RectTransform)));
            root.SetActive(false);
            var content = Own(new GameObject("PromptContent", typeof(RectTransform), typeof(CanvasGroup)));
            content.transform.SetParent(root.transform, false);
            var contentRect = (RectTransform)content.transform;
            contentRect.anchoredPosition = new Vector2(0f, -120f);
            var cg = content.GetComponent<CanvasGroup>();

            var badge = Own(new GameObject("KeyBadge", typeof(RectTransform)));
            badge.transform.SetParent(content.transform, false);
            var badgeRect = (RectTransform)badge.transform;

            var labelObj = Own(new GameObject("PromptLabel", typeof(RectTransform)));
            labelObj.transform.SetParent(content.transform, false);
            var label = labelObj.AddComponent<TMPro.TextMeshProUGUI>();

            var view = root.AddComponent<InteractionPromptView>();
            Assign(view, "contentRoot", content);
            Assign(view, "label", label);

            var animator = root.AddComponent<InteractionPromptAnimator>();
            animator.Configure(view, cg, contentRect, badge, badgeRect);
            root.SetActive(true);

            Assert.That(view.StripKeyPrefix, Is.True);
            view.Show("Examinar fotografia da fonte");
            Assert.That(content.activeSelf, Is.True);
            Assert.That(label.text, Is.EqualTo("Examinar fotografia da fonte"));
            Assert.That(cg.alpha, Is.LessThan(0.5f));
            Assert.That(contentRect.anchoredPosition.y, Is.LessThan(-120f));

            animator.Tick(0.2f);
            Assert.That(cg.alpha, Is.EqualTo(1f).Within(1e-3f));
            Assert.That(contentRect.anchoredPosition.y, Is.EqualTo(-120f).Within(1e-2f));
            Assert.That(contentRect.localScale.x, Is.EqualTo(1f).Within(1e-3f));

            animator.PulseConfirm();
            animator.Tick(0.02f);
            Assert.That(badgeRect.localScale.x, Is.LessThan(0.95f));
            animator.Tick(0.2f);
            Assert.That(badgeRect.localScale.x, Is.EqualTo(1f).Within(1e-2f));

            animator.enabled = false;
            Assert.That(view.StripKeyPrefix, Is.False);
        }

        [Test]
        public void DialoguePanelAnimatorSlidesOnlyOnOpenShowsArrowAfterRevealAndHidesNullPortrait()
        {
            var ctrlObj = Own(new GameObject("DlgCtrl"));
            var controller = ctrlObj.AddComponent<DialogueController>();
            var data = Own(ScriptableObject.CreateInstance<DialogueData>());
            data.Initialize("Caio", new[] { "Primeira fala longa", "Segunda fala" });

            var root = Own(new GameObject("DlgRoot", typeof(RectTransform), typeof(Canvas)));
            root.SetActive(false);
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var content = Own(new GameObject("DlgContent", typeof(RectTransform), typeof(CanvasGroup)));
            content.transform.SetParent(root.transform, false);
            var contentRect = (RectTransform)content.transform;
            contentRect.sizeDelta = new Vector2(800f, 200f);
            contentRect.anchoredPosition = new Vector2(0f, 35f);
            var cg = content.GetComponent<CanvasGroup>();

            var speaker = Own(new GameObject("Speaker", typeof(RectTransform))).AddComponent<TMPro.TextMeshProUGUI>();
            speaker.transform.SetParent(content.transform, false);
            speaker.rectTransform.sizeDelta = new Vector2(600f, 40f);
            var line = Own(new GameObject("Line", typeof(RectTransform))).AddComponent<TMPro.TextMeshProUGUI>();
            line.transform.SetParent(content.transform, false);
            line.rectTransform.sizeDelta = new Vector2(700f, 100f);
            line.font = TMPro.TMP_Settings.defaultFontAsset;

            var arrow = Own(new GameObject("ContinueArrow", typeof(RectTransform)));
            arrow.transform.SetParent(content.transform, false);
            var arrowRect = (RectTransform)arrow.transform;
            arrowRect.anchoredPosition = new Vector2(-24f, 18f);

            var portraitContainer = Own(new GameObject("PortraitContainer", typeof(RectTransform)));
            portraitContainer.transform.SetParent(content.transform, false);
            var portraitImg = Own(new GameObject("PortraitImg", typeof(RectTransform), typeof(UnityEngine.UI.Image))).GetComponent<UnityEngine.UI.Image>();
            portraitImg.transform.SetParent(portraitContainer.transform, false);

            var view = root.AddComponent<DialogueView>();
            Assign(view, "dialogueController", controller);
            Assign(view, "contentRoot", content);
            Assign(view, "speakerLabel", speaker);
            Assign(view, "lineLabel", line);

            var animator = root.AddComponent<DialoguePanelAnimator>();
            animator.Configure(controller, view, cg, contentRect, arrow, arrowRect, portraitImg, portraitContainer);
            root.SetActive(true);

            Assert.That(portraitContainer.activeSelf, Is.False);
            Assert.That(controller.TryOpen(data), Is.True);
            Assert.That(content.activeSelf, Is.True);
            Assert.That(cg.alpha, Is.LessThan(0.5f));
            Assert.That(contentRect.anchoredPosition.y, Is.LessThan(35f));

            animator.Tick(0.02f);
            Assert.That(view.IsRevealing, Is.True);
            Assert.That(arrow.activeSelf, Is.False, "Arrow must stay hidden while typewriter is revealing.");

            animator.Tick(0.3f);
            Assert.That(cg.alpha, Is.EqualTo(1f).Within(1e-3f));
            Assert.That(contentRect.anchoredPosition.y, Is.EqualTo(35f).Within(1e-2f));

            view.CompleteReveal();
            animator.Tick(0.15f);
            Assert.That(arrow.activeSelf, Is.True, "Arrow must appear once line finishes revealing.");

            controller.Advance();
            Assert.That(cg.alpha, Is.EqualTo(1f).Within(1e-3f), "Advancing lines must not replay panel slide.");

            var tex = Own(new Texture2D(4, 4));
            var spr = Own(Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f)));
            animator.SetPortrait(spr);
            Assert.That(portraitContainer.activeSelf, Is.True);
            animator.SetPortrait(null);
            Assert.That(portraitContainer.activeSelf, Is.False);
        }

        [Test]
        public void PromptAndDialogueAnimatorsHandleNullReferencesSafely()
        {
            var host = Own(new GameObject("AnimNulls"));
            var pa = host.AddComponent<InteractionPromptAnimator>();
            var da = host.AddComponent<DialoguePanelAnimator>();
            Assert.DoesNotThrow(() => pa.Configure(null, null, null, null, null));
            Assert.DoesNotThrow(() => pa.PulseConfirm());
            Assert.DoesNotThrow(() => pa.Tick(0.1f));
            Assert.DoesNotThrow(() => da.Configure(null, null, null, null, null, null, null, null));
            Assert.DoesNotThrow(() => da.SetPortrait(null));
            Assert.DoesNotThrow(() => da.Tick(0.1f));
        }

        [Test]
        public void NotificationAnimatorHighlightsRecoveryInGoldAndAnimatesSlideIn()
        {
            var (state, memory, clue) = CreateInvestigation();
            var root = Own(new GameObject("NotifRoot", typeof(RectTransform), typeof(Canvas)));
            root.SetActive(false);
            var content = Own(new GameObject("Notification", typeof(RectTransform), typeof(CanvasGroup)));
            content.transform.SetParent(root.transform, false);
            var contentRect = (RectTransform)content.transform;
            contentRect.anchoredPosition = new Vector2(0f, -24f);
            var cg = content.GetComponent<CanvasGroup>();
            var border = CreateGraphic("Border");
            border.transform.SetParent(content.transform, false);
            var label = Own(new GameObject("Label", typeof(RectTransform))).AddComponent<TMPro.TextMeshProUGUI>();
            label.transform.SetParent(content.transform, false);

            var view = root.AddComponent<NotificationView>();
            Assign(view, "state", state);
            Assign(view, "contentRoot", content);
            Assign(view, "label", label);

            var animator = root.AddComponent<NotificationAnimator>();
            animator.Configure(view, cg, contentRect, border, label);
            root.SetActive(true);

            var events = new List<NotificationKind>();
            view.MessageChanged += (kind, _) => events.Add(kind);

            state.DiscoverClue(clue);
            Assert.That(view.CurrentKind, Is.EqualTo(NotificationKind.Clue));
            AssertColor(border.color, UiThemePalette.BeforeHighlightBorder);
            Assert.That(cg.alpha, Is.LessThan(0.5f));
            Assert.That(contentRect.anchoredPosition.y, Is.GreaterThan(-24f));

            animator.Tick(0.25f);
            Assert.That(cg.alpha, Is.EqualTo(1f).Within(1e-3f));
            Assert.That(contentRect.anchoredPosition.y, Is.EqualTo(-24f).Within(1e-2f));

            // Expire clue message, then discover & recover memory.
            var clue2 = Own(ScriptableObject.CreateInstance<ClueData>());
            clue2.Initialize("c2", "Bilhete", "d2");
            var m2 = Own(ScriptableObject.CreateInstance<MemoryData>());
            m2.Initialize("m2", "Musica", "marta", new[] { clue2 });
            state.DiscoverMemory(m2);
            state.DiscoverClue(clue2);
            // Advance past queued messages to reach recovery message on a clean queue.
            var (state2, mem2, c2) = CreateInvestigation();
            var root2 = Own(new GameObject("NotifRoot2", typeof(RectTransform), typeof(Canvas)));
            root2.SetActive(false);
            var content2 = Own(new GameObject("Notification2", typeof(RectTransform), typeof(CanvasGroup)));
            content2.transform.SetParent(root2.transform, false);
            var border2 = CreateGraphic("Border2");
            border2.transform.SetParent(content2.transform, false);
            var label2 = Own(new GameObject("Label2", typeof(RectTransform))).AddComponent<TMPro.TextMeshProUGUI>();
            label2.transform.SetParent(content2.transform, false);
            var view2 = root2.AddComponent<NotificationView>();
            Assign(view2, "state", state2);
            Assign(view2, "contentRoot", content2);
            Assign(view2, "label", label2);
            var anim2 = root2.AddComponent<NotificationAnimator>();
            anim2.Configure(view2, content2.GetComponent<CanvasGroup>(), (RectTransform)content2.transform, border2, label2);
            state2.DiscoverMemory(mem2);
            state2.DiscoverClue(c2);
            root2.SetActive(true); // subscribe after setup so only recovery enqueues

            Assert.That(state2.TryReconstruct(mem2, "caio"), Is.True);
            Assert.That(view2.CurrentKind, Is.EqualTo(NotificationKind.MemoryRecovered));
            AssertColor(border2.color, UiThemePalette.AfterHighlightBorder);
            Assert.That(events, Contains.Item(NotificationKind.Clue));
        }

        [Test]
        public void NotificationAnimatorHandlesNullReferencesSafely()
        {
            var host = Own(new GameObject("NotifAnimNulls"));
            var animator = host.AddComponent<NotificationAnimator>();
            Assert.DoesNotThrow(() => animator.Configure(null, null, null, null, null));
            Assert.DoesNotThrow(() => animator.Tick(0.2f));
        }

        [Test]
        public void DisablingAnimatorsAndBannerMidAnimationResetsVisualState()
        {
            // Prompt animator mid-fade
            var pRoot = Own(new GameObject("PRoot", typeof(RectTransform)));
            pRoot.SetActive(false);
            var pContent = Own(new GameObject("PContent", typeof(RectTransform), typeof(CanvasGroup)));
            pContent.transform.SetParent(pRoot.transform, false);
            var pRect = (RectTransform)pContent.transform;
            pRect.anchoredPosition = new Vector2(0f, -120f);
            var pCg = pContent.GetComponent<CanvasGroup>();
            var pBadge = Own(new GameObject("PBadge", typeof(RectTransform)));
            pBadge.transform.SetParent(pContent.transform, false);
            var pLabel = Own(new GameObject("PLabel", typeof(RectTransform))).AddComponent<TMPro.TextMeshProUGUI>();
            pLabel.transform.SetParent(pContent.transform, false);
            var pView = pRoot.AddComponent<InteractionPromptView>();
            Assign(pView, "contentRoot", pContent);
            Assign(pView, "label", pLabel);
            var pAnim = pRoot.AddComponent<InteractionPromptAnimator>();
            pAnim.Configure(pView, pCg, pRect, pBadge, (RectTransform)pBadge.transform);
            pRoot.SetActive(true);
            pView.Show("Examinar");
            pAnim.Tick(0.02f);
            pAnim.enabled = false;
            Assert.That(pCg.alpha, Is.EqualTo(1f).Within(1e-3f));
            Assert.That(pRect.anchoredPosition.y, Is.EqualTo(-120f).Within(1e-2f));
            Assert.That(pRect.localScale, Is.EqualTo(Vector3.one));
            Assert.That(pBadge.activeSelf, Is.False);

            // Dialogue animator mid-fade
            var dCtrl = Own(new GameObject("DCtrl")).AddComponent<DialogueController>();
            var dData = Own(ScriptableObject.CreateInstance<DialogueData>());
            dData.Initialize("Caio", new[] { "Oi" });
            var dRoot = Own(new GameObject("DRoot", typeof(RectTransform), typeof(Canvas)));
            dRoot.SetActive(false);
            var dContent = Own(new GameObject("DContent", typeof(RectTransform), typeof(CanvasGroup)));
            dContent.transform.SetParent(dRoot.transform, false);
            var dRect = (RectTransform)dContent.transform;
            dRect.anchoredPosition = new Vector2(0f, 32f);
            var dCg = dContent.GetComponent<CanvasGroup>();
            var dAnim = dRoot.AddComponent<DialoguePanelAnimator>();
            dAnim.Configure(dCtrl, null, dCg, dRect, null, null, null, null);
            dRoot.SetActive(true);
            dCtrl.TryOpen(dData);
            dAnim.Tick(0.02f);
            dAnim.enabled = false;
            Assert.That(dCg.alpha, Is.EqualTo(1f).Within(1e-3f));
            Assert.That(dRect.anchoredPosition.y, Is.EqualTo(32f).Within(1e-2f));

            // Notification animator mid-fade
            var (nState, _, nClue) = CreateInvestigation();
            var nRoot = Own(new GameObject("NRoot", typeof(RectTransform)));
            nRoot.SetActive(false);
            var nContent = Own(new GameObject("NContent", typeof(RectTransform), typeof(CanvasGroup)));
            nContent.transform.SetParent(nRoot.transform, false);
            var nRect = (RectTransform)nContent.transform;
            nRect.anchoredPosition = new Vector2(0f, -28f);
            var nCg = nContent.GetComponent<CanvasGroup>();
            var nLabel = Own(new GameObject("NLabel", typeof(RectTransform))).AddComponent<TMPro.TextMeshProUGUI>();
            nLabel.transform.SetParent(nContent.transform, false);
            var nView = nRoot.AddComponent<NotificationView>();
            Assign(nView, "state", nState);
            Assign(nView, "contentRoot", nContent);
            Assign(nView, "label", nLabel);
            var nAnim = nRoot.AddComponent<NotificationAnimator>();
            nAnim.Configure(nView, nCg, nRect, null, nLabel);
            nRoot.SetActive(true);
            nState.DiscoverClue(nClue);
            nAnim.Tick(0.02f);
            nAnim.enabled = false;
            Assert.That(nCg.alpha, Is.EqualTo(1f).Within(1e-3f));
            Assert.That(nRect.anchoredPosition.y, Is.EqualTo(-28f).Within(1e-2f));

            // ObjectiveBannerView disabled and re-enabled mid-pulse with unchanged text
            var (oState, oMem, oClue) = CreateInvestigation();
            var oLabel = Own(new GameObject("OLabel", typeof(RectTransform))).AddComponent<TMPro.TextMeshProUGUI>();
            var oIcon = (RectTransform)Own(new GameObject("OIcon", typeof(RectTransform))).transform;
            var oHost = Own(new GameObject("OHost"));
            oHost.SetActive(false);
            var oBanner = oHost.AddComponent<ObjectiveBannerView>();
            oBanner.Configure(oState, oMem, oLabel, null, oIcon, "", "Inicio", "Pronto", "Fim");
            oHost.SetActive(true);
            oState.DiscoverMemory(oMem);
            oState.DiscoverClue(oClue);
            oBanner.Tick(0.05f);
            oBanner.enabled = false;
            Assert.That(oLabel.alpha, Is.EqualTo(1f).Within(1e-3f));
            Assert.That(oIcon.localScale, Is.EqualTo(Vector3.one));
            oBanner.enabled = true;
            oBanner.Tick(0.05f);
            Assert.That(oLabel.alpha, Is.EqualTo(1f).Within(1e-3f));
            Assert.That(oIcon.localScale, Is.EqualTo(Vector3.one));
        }

        private static void Assign(Object component, string field, Object value)
        {
            var serialized = new SerializedObject(component);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
#endif

        private static void AssertColor(Color actual, Color expected)
        {
            Assert.That(actual.r, Is.EqualTo(expected.r).Within(1e-3f));
            Assert.That(actual.g, Is.EqualTo(expected.g).Within(1e-3f));
            Assert.That(actual.b, Is.EqualTo(expected.b).Within(1e-3f));
            Assert.That(actual.a, Is.EqualTo(expected.a).Within(1e-3f));
        }
    }
}
