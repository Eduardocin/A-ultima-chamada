using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.Player;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace UltimaChamada.EditorTools
{
    // UI04-SKIN / UI04-EDITOR: generates 9-slice fill/border sprites, crisp icons, reusable HUD prefab,
    // and idempotently styles active gameplay scenes in Unity 6 without editing YAML by hand.
    public static class UltimaChamadaUiBuilder
    {
        public const string SpriteFolder = "Assets/Art/UI/Generated";
        public const string PrefabFolder = "Assets/Prefabs/UI";
        public const string PrefabPath = PrefabFolder + "/UltimaChamadaHudCanvas.prefab";

        private const string FillSpritePath = SpriteFolder + "/UC_PanelFill.png";
        private const string BorderSpritePath = SpriteFolder + "/UC_PanelBorder.png";
        private const string DiamondSpritePath = SpriteFolder + "/UC_IconDiamond.png";
        private const string StarSpritePath = SpriteFolder + "/UC_IconStar.png";
        private const string ArrowSpritePath = SpriteFolder + "/UC_IconArrowDown.png";

        private const string FriendshipMemoryPath = "Assets/ScriptableObjects/Investigation/Memory_friendship.asset";
        private const string MusicMemoryPath = "Assets/ScriptableObjects/Investigation/Cafeteria/Memory_music.asset";
        private const string TowerMemoryPath = "Assets/ScriptableObjects/Investigation/Tower/Memory_tower.asset";

        private struct UiSprites
        {
            public Sprite fill;
            public Sprite border;
            public Sprite diamond;
            public Sprite star;
            public Sprite arrowDown;
        }

        private struct ScenePreset
        {
            public string areaSubtitle;
            public string undiscoveredObjective;
            public string readyObjective;
            public string checklistReadyObjective;
            public string recoveredObjective;
            public bool showChecklistObjectiveLine;
        }

        [MenuItem("Ferramentas/Ultima Chamada/Gerar Sprites e Prefab UI")]
        public static void MenuGenerateSpritesAndPrefab() => GenerateSpritesAndPrefab(showDialog: true);

        [MenuItem("Ferramentas/Ultima Chamada/Aplicar UI Estilizada na Cena Ativa")]
        public static void MenuApplyToActiveScene() => ApplyToActiveScene(showDialog: true);

        [MenuItem("Ferramentas/Ultima Chamada/Aplicar UI Estilizada em Todas as Cenas")]
        public static void MenuApplyToAllGameplayScenes() => ApplyToAllGameplayScenes(showDialog: true);

        public static void ApplyToAllGameplayScenesBatch() => ApplyToAllGameplayScenes(showDialog: false);

        public static void ApplyToAllGameplayScenes(bool showDialog = false)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Saia do Play Mode antes de aplicar a UI nas cenas.");

            GenerateSpritesAndPrefab(showDialog: false);
            var previousPath = SceneManager.GetActiveScene().path;
            var targets = new[]
            {
                "Assets/Scenes/PlazaTerrainV2Prototype.unity",
                "Assets/Scenes/Cafeteria.unity",
                "Assets/Scenes/Tower.unity",
                "Assets/Scenes/PracaTeste.unity"
            };
            foreach (var path in targets)
            {
                if (!File.Exists(path)) continue;
                var opened = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                ApplyToActiveScene(showDialog: false);
                EditorSceneManager.SaveScene(opened);
            }
            if (!string.IsNullOrEmpty(previousPath) && File.Exists(previousPath))
                EditorSceneManager.OpenScene(previousPath, OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            if (showDialog)
                EditorUtility.DisplayDialog("Ultima Chamada UI", "UI estilizada aplicada e salva em todas as cenas de gameplay.", "OK");
        }

        public static void GenerateSpritesAndPrefab(bool showDialog = false)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Saia do Play Mode antes de gerar sprites/prefab.");

            var font = ResolveDefaultFont();
            if (font == null)
            {
                const string msg = "Importe os TMP Essential Resources antes de gerar a UI.";
                if (showDialog) EditorUtility.DisplayDialog("TextMeshPro", msg, "OK");
                throw new InvalidOperationException(msg);
            }

            var sprites = EnsureSprites(forceRegenerate: true);
            EnsureFolder(PrefabFolder);

            var root = BuildStandalonePrefabHierarchy(sprites, font);
            try
            {
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Ultima Chamada UI04: sprites e prefab salvos em " + PrefabPath);
            if (showDialog)
                EditorUtility.DisplayDialog("Ultima Chamada UI", "Sprites 9-slice, ícones e prefab salvos em:\n" + PrefabPath, "OK");
        }

        public static void ApplyToActiveScene(bool showDialog = false)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Saia do Play Mode antes de aplicar a UI na cena.");

            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded)
                throw new InvalidOperationException("Nenhuma cena ativa carregada.");

            var font = ResolveDefaultFont();
            if (font == null)
                throw new InvalidOperationException("TMP_FontAsset padrão não encontrado.");

            var sprites = EnsureSprites(forceRegenerate: false);
            var preset = GetPreset(scene.name);

            var state = FindInScene<InvestigationState>(scene);
            var dialogueController = FindInScene<DialogueController>(scene);
            var dialogueView = FindInScene<DialogueView>(scene);
            var promptView = FindInScene<InteractionPromptView>(scene);
            var hudView = FindInScene<InvestigationHudView>(scene);
            var notificationView = FindInScene<NotificationView>(scene);
            var pauseMenu = FindInScene<PauseMenu>(scene);
            var router = FindInScene<FoundationInputRouter>(scene);
            var interaction = FindInScene<PlayerInteraction>(scene);
            var inputReader = FindInScene<PlayerInputReader>(scene);

            var targetCanvas = ResolveMainCanvas(scene, dialogueView, hudView, promptView, notificationView);
            if (targetCanvas == null)
                throw new InvalidOperationException("Nenhum Canvas de HUD encontrado na cena ativa.");

            Undo.IncrementCurrentGroup();
            var undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Ultima Chamada: Aplicar UI Estilizada (UI04)");

            var panelBorders = new List<Graphic>();
            var highlightBorders = new List<Graphic>();
            var accentGraphics = new List<Graphic>();

            ConfigureCanvasScaler(targetCanvas);
            var canvasRect = targetCanvas.GetComponent<RectTransform>();

            // Resolve area memory from InvestigationHudView if available, else by scene name.
            var areaMemory = ResolveAreaMemory(scene.name, hudView);

            // 1. Hide legacy Controls/Instructions panels in top-left across all canvases in the scene.
            HideLegacyTopLeftPanels(scene);

            // 2. Top-left Objective Banner.
            var objectiveBanner = EnsureObjectiveBanner(
                canvasRect, sprites, font, state, areaMemory, preset,
                panelBorders, accentGraphics);

            // 3. Style InvestigationHud (top-right below MemoryButton, preserving 1 direct TMP_Text child).
            if (hudView != null)
            {
                StyleInvestigationHud(hudView, sprites, preset, panelBorders);
            }

            // 4. Style Notification (top-center pill, preserving 1 direct TMP_Text child).
            // NotificationAnimator owns Notification/UI04_Border so theme interpolation does not overwrite gold recovery highlights.
            if (notificationView != null)
            {
                StyleNotification(notificationView, sprites);
            }

            // 5. Style InteractionPrompt (lower-center pill + [E] keycap badge).
            if (promptView != null)
            {
                StyleInteractionPrompt(promptView, sprites, font, highlightBorders, accentGraphics);
            }

            // 6. Style DialoguePanel (bottom-center + conditional arrow + optional portrait).
            if (dialogueView != null)
            {
                StyleDialoguePanel(dialogueView, dialogueController, sprites, panelBorders, accentGraphics);
            }

            // 7. Memory Counter Button + Memory Journal Overlay.
            var cancelRef = GetObjectField<InputActionReference>(inputReader, "cancelAction");
            var journal = EnsureMemoryJournal(
                canvasRect, sprites, font, state, dialogueController, pauseMenu, cancelRef,
                router, interaction, panelBorders, highlightBorders, accentGraphics);

            if (pauseMenu != null)
            {
                Undo.RecordObject(pauseMenu, "Vincular MemoryJournal ao PauseMenu");
                var soPause = new SerializedObject(pauseMenu);
                soPause.FindProperty("memoryJournal").objectReferenceValue = journal;
                soPause.ApplyModifiedProperties();
                StylePauseMenu(pauseMenu, sprites, panelBorders, highlightBorders);
            }

            // 8. Theme Palette Controller (Before lavender -> After gold).
            var theme = targetCanvas.GetComponent<UiThemePaletteController>();
            if (theme == null) theme = Undo.AddComponent<UiThemePaletteController>(targetCanvas.gameObject);
            Undo.RecordObject(theme, "Configurar UiThemePaletteController");
            WireThemeController(theme, state, areaMemory, panelBorders, highlightBorders, accentGraphics);

            // 9. EventSystem with InputSystemUIInputModule.
            EnsureEventSystem(scene);

            Undo.CollapseUndoOperations(undoGroup);
            if (!EditorSceneManager.IsPreviewScene(scene))
                EditorSceneManager.MarkSceneDirty(scene);

            Debug.Log($"Ultima Chamada UI04: estilo aplicado em '{scene.name}' (bordas={panelBorders.Count}, destaques={highlightBorders.Count}, acentos={accentGraphics.Count}).");
            if (showDialog)
                EditorUtility.DisplayDialog("Ultima Chamada UI", $"UI estilizada aplicada na cena '{scene.name}'.\nSalve a cena (Ctrl+S) após inspecionar.", "OK");
        }

        private static UiSprites EnsureSprites(bool forceRegenerate = false)
        {
            EnsureFolder("Assets/Art");
            EnsureFolder("Assets/Art/UI");
            EnsureFolder(SpriteFolder);

            Sprite LoadOrCreate(string path, Func<string, Sprite> factory)
            {
                if (!forceRegenerate)
                {
                    var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                    if (existing != null) return existing;
                }
                return factory(path);
            }

            return new UiSprites
            {
                fill = LoadOrCreate(FillSpritePath, p => CreateRoundedPanelSprite(p, borderOnly: false)),
                border = LoadOrCreate(BorderSpritePath, p => CreateRoundedPanelSprite(p, borderOnly: true)),
                diamond = LoadOrCreate(DiamondSpritePath, CreateDiamondIconSprite),
                star = LoadOrCreate(StarSpritePath, CreateStarIconSprite),
                arrowDown = LoadOrCreate(ArrowSpritePath, CreateArrowDownIconSprite)
            };
        }

        private static GameObject BuildStandalonePrefabHierarchy(UiSprites sprites, TMP_FontAsset font)
        {
            var root = new GameObject("UltimaChamadaHudCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            ConfigureCanvasScaler(canvas);

            var parent = root.GetComponent<RectTransform>();
            var panelBorders = new List<Graphic>();
            var highlightBorders = new List<Graphic>();
            var accentGraphics = new List<Graphic>();

            var defaultPreset = GetPreset("PlazaTerrainV2Prototype");
            EnsureObjectiveBanner(parent, sprites, font, null, null, defaultPreset, panelBorders, accentGraphics);

            // Checklist panel placeholder
            var hudRect = MakeRect("InvestigationHud", parent, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-28, -98), new Vector2(340, 195));
            ApplyPanelVisual(hudRect, sprites, UiThemePalette.PanelFill, UiThemePalette.BeforePanelBorder, panelBorders, raycast: false);
            var hudLabel = CreateTmp("HudLabel", hudRect, "Pistas 0/3\n[ ] ???\n[ ] ???\n[ ] ???\nMemória: Amizade — não descoberta",
                font, 21, UiThemePalette.TextPrimary, TextAlignmentOptions.TopLeft, stretch: true, padX: 16, padY: 12);
            var hudView = root.AddComponent<InvestigationHudView>();
            SetSerializedRefs(hudView, ("label", hudLabel));

            // Notification pill (border owned exclusively by NotificationAnimator)
            var notifRect = MakeRect("Notification", parent, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -28), new Vector2(420, 54));
            var notifBorder = ApplyPanelVisual(notifRect, sprites, UiThemePalette.PromptFill, UiThemePalette.BeforeHighlightBorder, null, raycast: false);
            ConfigurePillLayout(notifRect, 18, 10, 10);
            var notifCg = notifRect.gameObject.AddComponent<CanvasGroup>();
            var notifLabel = CreateTmp("NotificationLabel", notifRect, "Pista descoberta", font, 22, UiThemePalette.TextPrimary, TextAlignmentOptions.Center, stretch: false);
            var notifView = root.AddComponent<NotificationView>();
            SetSerializedRefs(notifView, ("contentRoot", notifRect.gameObject), ("label", notifLabel));
            var notifAnim = root.AddComponent<NotificationAnimator>();
            SetSerializedRefs(notifAnim, ("notificationView", notifView), ("canvasGroup", notifCg), ("animatedRoot", notifRect), ("borderGraphic", notifBorder), ("label", notifLabel));
            notifRect.gameObject.SetActive(false);

            // Prompt pill
            var promptRect = MakeRect("InteractionPrompt", parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -135), new Vector2(260, 56));
            ApplyPanelVisual(promptRect, sprites, UiThemePalette.PromptFill, UiThemePalette.BeforeHighlightBorder, highlightBorders, raycast: false);
            ConfigurePillLayout(promptRect, 16, 10, 10);
            var promptCg = promptRect.gameObject.AddComponent<CanvasGroup>();
            var keyBadge = EnsureKeyBadge(promptRect, sprites, font, highlightBorders, accentGraphics);
            var promptLabel = CreateTmp("PromptLabel", promptRect, "Examinar", font, 23, UiThemePalette.TextPrimary, TextAlignmentOptions.Left, stretch: false);
            var promptView = root.AddComponent<InteractionPromptView>();
            SetSerializedRefs(promptView, ("contentRoot", promptRect.gameObject), ("label", promptLabel));
            var promptAnim = root.AddComponent<InteractionPromptAnimator>();
            SetSerializedRefs(promptAnim, ("promptView", promptView), ("canvasGroup", promptCg), ("animatedRoot", promptRect), ("keyBadgeRoot", keyBadge.gameObject), ("keyBadgeRect", keyBadge));
            promptRect.gameObject.SetActive(false);

            // Dialogue panel
            var dlgRect = MakeRect("DialoguePanel", parent, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 32), new Vector2(1240, 190));
            ApplyPanelVisual(dlgRect, sprites, UiThemePalette.PanelFill, UiThemePalette.BeforePanelBorder, panelBorders, raycast: false);
            var dlgCg = dlgRect.gameObject.AddComponent<CanvasGroup>();
            var (portraitContainer, portraitImg) = EnsurePortraitSlot(dlgRect, sprites, panelBorders);
            var speakerLabel = CreateTmp("SpeakerLabel", dlgRect, "Caio", font, 27, UiThemePalette.BeforeAccent, TextAlignmentOptions.Left, stretch: false);
            PositionTopLeft(speakerLabel.rectTransform, 32, -20, 620, 38);
            accentGraphics.Add(speakerLabel);
            var lineLabel = CreateTmp("LineLabel", dlgRect, "Tenho a sensação de que já estivemos aqui...", font, 28, UiThemePalette.TextPrimary, TextAlignmentOptions.TopLeft, stretch: false);
            PositionTopLeft(lineLabel.rectTransform, 32, -66, 1170, 92);
            var hintLabel = CreateTmp("DialogueControls", dlgRect, "E avançar · Esc fechar", font, 18, UiThemePalette.TextSecondary, TextAlignmentOptions.Right, stretch: false);
            PositionTopRight(hintLabel.rectTransform, -32, -22, 340, 30);
            var arrowRect = EnsureContinueArrow(dlgRect, sprites, accentGraphics);
            var dlgView = root.AddComponent<DialogueView>();
            SetSerializedRefs(dlgView, ("contentRoot", dlgRect.gameObject), ("speakerLabel", speakerLabel), ("lineLabel", lineLabel));
            var dlgAnim = root.AddComponent<DialoguePanelAnimator>();
            SetSerializedRefs(dlgAnim, ("dialogueView", dlgView), ("canvasGroup", dlgCg), ("animatedRoot", dlgRect), ("continueIndicator", arrowRect.gameObject), ("continueRect", arrowRect), ("portraitImage", portraitImg), ("portraitContainer", portraitContainer));
            dlgRect.gameObject.SetActive(false);

            EnsureMemoryJournal(parent, sprites, font, null, null, null, null, null, null, panelBorders, highlightBorders, accentGraphics);

            var theme = root.AddComponent<UiThemePaletteController>();
            WireThemeController(theme, null, null, panelBorders, highlightBorders, accentGraphics);

            return root;
        }

        private static ObjectiveBannerView EnsureObjectiveBanner(
            RectTransform canvasRect,
            UiSprites sprites,
            TMP_FontAsset font,
            InvestigationState state,
            MemoryData memory,
            ScenePreset preset,
            List<Graphic> panelBorders,
            List<Graphic> accentGraphics)
        {
            var bannerRect = FindChildByName(canvasRect, "UI04_ObjectiveBanner");
            if (bannerRect == null)
            {
                bannerRect = MakeRect("UI04_ObjectiveBanner", canvasRect, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(28, -28), new Vector2(640, 78));
                Undo.RegisterCreatedObjectUndo(bannerRect.gameObject, "Criar ObjectiveBanner");
            }
            else
            {
                Undo.RecordObject(bannerRect, "Atualizar ObjectiveBanner");
                bannerRect.anchorMin = new Vector2(0, 1);
                bannerRect.anchorMax = new Vector2(0, 1);
                bannerRect.pivot = new Vector2(0, 1);
                bannerRect.anchoredPosition = new Vector2(28, -28);
                bannerRect.sizeDelta = new Vector2(640, 78);
            }

            ApplyPanelVisual(bannerRect, sprites, UiThemePalette.PanelFill, UiThemePalette.BeforePanelBorder, panelBorders, raycast: false);

            var iconRect = EnsureIconChild(bannerRect, "UI04_ObjectiveIcon", sprites.diamond, new Vector2(18, -19), new Vector2(24, 24), UiThemePalette.BeforeAccent, accentGraphics);

            var objLabel = EnsureTmpChild(bannerRect, "UI04_ObjectiveText", preset.undiscoveredObjective, font, 23, UiThemePalette.TextPrimary, TextAlignmentOptions.Left);
            objLabel.enableAutoSizing = true;
            objLabel.fontSizeMin = 17f;
            objLabel.fontSizeMax = 23f;
            objLabel.textWrappingMode = TextWrappingModes.NoWrap;
            PositionTopLeft(objLabel.rectTransform, 54, -10, 566, 34);

            var subLabel = EnsureTmpChild(bannerRect, "UI04_AreaSubtitle", preset.areaSubtitle, font, 17, UiThemePalette.TextSecondary, TextAlignmentOptions.Left);
            PositionTopLeft(subLabel.rectTransform, 54, -46, 566, 24);

            var banner = bannerRect.GetComponent<ObjectiveBannerView>();
            if (banner == null) banner = Undo.AddComponent<ObjectiveBannerView>(bannerRect.gameObject);
            Undo.RecordObject(banner, "Configurar ObjectiveBannerView");
            var so = new SerializedObject(banner);
            so.FindProperty("state").objectReferenceValue = state;
            so.FindProperty("memory").objectReferenceValue = memory;
            so.FindProperty("objectiveLabel").objectReferenceValue = objLabel;
            so.FindProperty("subtitleLabel").objectReferenceValue = subLabel;
            so.FindProperty("iconRect").objectReferenceValue = iconRect;
            so.FindProperty("areaSubtitle").stringValue = preset.areaSubtitle;
            so.FindProperty("undiscoveredObjective").stringValue = preset.undiscoveredObjective;
            so.FindProperty("readyObjective").stringValue = preset.readyObjective;
            so.FindProperty("recoveredObjective").stringValue = preset.recoveredObjective;
            so.ApplyModifiedProperties();
            return banner;
        }

        private static void StyleInvestigationHud(
            InvestigationHudView hudView,
            UiSprites sprites,
            ScenePreset preset,
            List<Graphic> panelBorders)
        {
            var so = new SerializedObject(hudView);
            var label = so.FindProperty("label").objectReferenceValue as TMP_Text;
            var hudRect = label != null && label.transform.parent is RectTransform parentRect
                ? parentRect
                : hudView.GetComponent<RectTransform>();

            if (hudRect != null)
            {
                Undo.RecordObject(hudRect, "Estilizar InvestigationHud");
                hudRect.anchorMin = new Vector2(1, 1);
                hudRect.anchorMax = new Vector2(1, 1);
                hudRect.pivot = new Vector2(1, 1);
                hudRect.anchoredPosition = new Vector2(-28, -98);
                hudRect.sizeDelta = new Vector2(360, preset.showChecklistObjectiveLine ? 290 : 196);
                ApplyPanelVisual(hudRect, sprites, UiThemePalette.PanelFill, UiThemePalette.BeforePanelBorder, panelBorders, raycast: false);
            }

            if (label != null)
            {
                Undo.RecordObject(label, "Estilizar texto InvestigationHud");
                label.color = UiThemePalette.TextPrimary;
                label.fontSize = 21;
                label.textWrappingMode = TextWrappingModes.Normal;
                label.overflowMode = TextOverflowModes.Ellipsis;
                var lr = label.rectTransform;
                Undo.RecordObject(lr, "Ajustar margens InvestigationHud");
                lr.anchorMin = Vector2.zero;
                lr.anchorMax = Vector2.one;
                lr.offsetMin = new Vector2(16, 12);
                lr.offsetMax = new Vector2(-16, -12);
            }

            Undo.RecordObject(hudView, "Configurar InvestigationHudView");
            so.FindProperty("readyObjective").stringValue = preset.checklistReadyObjective;
            so.FindProperty("showObjectiveLine").boolValue = preset.showChecklistObjectiveLine;
            so.ApplyModifiedProperties();
        }

        private static void StyleNotification(
            NotificationView notificationView,
            UiSprites sprites)
        {
            var so = new SerializedObject(notificationView);
            var contentRoot = so.FindProperty("contentRoot").objectReferenceValue as GameObject;
            var label = so.FindProperty("label").objectReferenceValue as TMP_Text;
            if (contentRoot == null) return;

            var rect = contentRoot.GetComponent<RectTransform>();
            Undo.RecordObject(rect, "Estilizar Notification");
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0, -28);

            var border = ApplyPanelVisual(rect, sprites, UiThemePalette.PromptFill, UiThemePalette.BeforeHighlightBorder, null, raycast: false);
            ConfigurePillLayout(rect, 20, 11, 10);

            var cg = contentRoot.GetComponent<CanvasGroup>();
            if (cg == null) cg = Undo.AddComponent<CanvasGroup>(contentRoot);

            if (label != null)
            {
                Undo.RecordObject(label, "Estilizar Notification label");
                label.color = UiThemePalette.TextPrimary;
                label.fontSize = 22;
                label.alignment = TextAlignmentOptions.Center;
                label.textWrappingMode = TextWrappingModes.NoWrap;
                label.overflowMode = TextOverflowModes.Overflow;
            }

            var animator = notificationView.GetComponent<NotificationAnimator>();
            if (animator == null) animator = Undo.AddComponent<NotificationAnimator>(notificationView.gameObject);
            Undo.RecordObject(animator, "Configurar NotificationAnimator");
            var animSo = new SerializedObject(animator);
            animSo.FindProperty("notificationView").objectReferenceValue = notificationView;
            animSo.FindProperty("canvasGroup").objectReferenceValue = cg;
            animSo.FindProperty("animatedRoot").objectReferenceValue = rect;
            animSo.FindProperty("borderGraphic").objectReferenceValue = border;
            animSo.FindProperty("label").objectReferenceValue = label;
            animSo.ApplyModifiedProperties();
        }

        private static void StyleInteractionPrompt(
            InteractionPromptView promptView,
            UiSprites sprites,
            TMP_FontAsset font,
            List<Graphic> highlightBorders,
            List<Graphic> accentGraphics)
        {
            var so = new SerializedObject(promptView);
            var contentRoot = so.FindProperty("contentRoot").objectReferenceValue as GameObject;
            var label = so.FindProperty("label").objectReferenceValue as TMP_Text;
            if (contentRoot == null) return;

            var rect = contentRoot.GetComponent<RectTransform>();
            Undo.RecordObject(rect, "Estilizar InteractionPrompt");
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0, -135);

            ApplyPanelVisual(rect, sprites, UiThemePalette.PromptFill, UiThemePalette.BeforeHighlightBorder, highlightBorders, raycast: false);
            ConfigurePillLayout(rect, 16, 10, 10);

            var cg = contentRoot.GetComponent<CanvasGroup>();
            if (cg == null) cg = Undo.AddComponent<CanvasGroup>(contentRoot);

            var badgeRect = EnsureKeyBadge(rect, sprites, font, highlightBorders, accentGraphics);
            badgeRect.SetAsFirstSibling();

            if (label != null)
            {
                Undo.RecordObject(label, "Estilizar Prompt label");
                label.color = UiThemePalette.TextPrimary;
                label.fontSize = 23;
                label.alignment = TextAlignmentOptions.Left;
                label.textWrappingMode = TextWrappingModes.NoWrap;
                label.overflowMode = TextOverflowModes.Overflow;
            }

            var animator = promptView.GetComponent<InteractionPromptAnimator>();
            if (animator == null) animator = Undo.AddComponent<InteractionPromptAnimator>(promptView.gameObject);
            Undo.RecordObject(animator, "Configurar InteractionPromptAnimator");
            var animSo = new SerializedObject(animator);
            animSo.FindProperty("promptView").objectReferenceValue = promptView;
            animSo.FindProperty("canvasGroup").objectReferenceValue = cg;
            animSo.FindProperty("animatedRoot").objectReferenceValue = rect;
            animSo.FindProperty("keyBadgeRoot").objectReferenceValue = badgeRect.gameObject;
            animSo.FindProperty("keyBadgeRect").objectReferenceValue = badgeRect;
            animSo.ApplyModifiedProperties();
        }

        private static void StyleDialoguePanel(
            DialogueView dialogueView,
            DialogueController controller,
            UiSprites sprites,
            List<Graphic> panelBorders,
            List<Graphic> accentGraphics)
        {
            var so = new SerializedObject(dialogueView);
            var contentRoot = so.FindProperty("contentRoot").objectReferenceValue as GameObject;
            var speakerLabel = so.FindProperty("speakerLabel").objectReferenceValue as TMP_Text;
            var lineLabel = so.FindProperty("lineLabel").objectReferenceValue as TMP_Text;
            if (contentRoot == null) return;

            var rect = contentRoot.GetComponent<RectTransform>();
            Undo.RecordObject(rect, "Estilizar DialoguePanel");
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0, 32);
            rect.sizeDelta = new Vector2(1240, 196);

            ApplyPanelVisual(rect, sprites, UiThemePalette.PanelFill, UiThemePalette.BeforePanelBorder, panelBorders, raycast: false);

            var cg = contentRoot.GetComponent<CanvasGroup>();
            if (cg == null) cg = Undo.AddComponent<CanvasGroup>(contentRoot);

            if (speakerLabel != null)
            {
                Undo.RecordObject(speakerLabel, "Estilizar SpeakerLabel");
                speakerLabel.color = UiThemePalette.BeforeAccent;
                speakerLabel.fontSize = 27;
                speakerLabel.textWrappingMode = TextWrappingModes.NoWrap;
                accentGraphics.Add(speakerLabel);
            }
            if (lineLabel != null)
            {
                Undo.RecordObject(lineLabel, "Estilizar LineLabel");
                lineLabel.color = UiThemePalette.TextPrimary;
                lineLabel.fontSize = 28;
                lineLabel.textWrappingMode = TextWrappingModes.Normal;
            }

            // Important #1: keep legacy Controls / DialogueControls inside DialoguePanel top-right bounds.
            var controlsRect = FindChildByName(rect, "Controls") ?? FindChildByName(rect, "DialogueControls");
            if (controlsRect != null)
            {
                Undo.RecordObject(controlsRect, "Reposicionar Controls dentro do DialoguePanel");
                PositionTopRight(controlsRect, -32, -22, 360, 30);
                var controlsTmp = controlsRect.GetComponent<TMP_Text>();
                if (controlsTmp != null)
                {
                    Undo.RecordObject(controlsTmp, "Estilizar DialogueControls");
                    controlsTmp.color = UiThemePalette.TextSecondary;
                    controlsTmp.fontSize = 18;
                    controlsTmp.alignment = TextAlignmentOptions.Right;
                    controlsTmp.textWrappingMode = TextWrappingModes.NoWrap;
                }
            }

            var arrowRect = EnsureContinueArrow(rect, sprites, accentGraphics);
            var (portraitContainer, portraitImage) = EnsurePortraitSlot(rect, sprites, panelBorders);

            var animator = dialogueView.GetComponent<DialoguePanelAnimator>();
            if (animator == null) animator = Undo.AddComponent<DialoguePanelAnimator>(dialogueView.gameObject);
            Undo.RecordObject(animator, "Configurar DialoguePanelAnimator");
            var animSo = new SerializedObject(animator);
            animSo.FindProperty("dialogueController").objectReferenceValue = controller;
            animSo.FindProperty("dialogueView").objectReferenceValue = dialogueView;
            animSo.FindProperty("canvasGroup").objectReferenceValue = cg;
            animSo.FindProperty("animatedRoot").objectReferenceValue = rect;
            animSo.FindProperty("continueIndicator").objectReferenceValue = arrowRect.gameObject;
            animSo.FindProperty("continueRect").objectReferenceValue = arrowRect;
            animSo.FindProperty("portraitImage").objectReferenceValue = portraitImage;
            animSo.FindProperty("portraitContainer").objectReferenceValue = portraitContainer;
            animSo.ApplyModifiedProperties();
        }

        private static MemoryJournalView EnsureMemoryJournal(
            RectTransform canvasRect,
            UiSprites sprites,
            TMP_FontAsset font,
            InvestigationState state,
            DialogueController dialogueController,
            PauseMenu pauseMenu,
            InputActionReference cancelAction,
            FoundationInputRouter router,
            PlayerInteraction interaction,
            List<Graphic> panelBorders,
            List<Graphic> highlightBorders,
            List<Graphic> accentGraphics)
        {
            // Top-right button
            var btnRect = FindChildByName(canvasRect, "UI04_MemoryButton");
            if (btnRect == null)
            {
                btnRect = MakeRect("UI04_MemoryButton", canvasRect, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-28, -28), new Vector2(288, 60));
                Undo.RegisterCreatedObjectUndo(btnRect.gameObject, "Criar UI04_MemoryButton");
            }
            else
            {
                Undo.RecordObject(btnRect, "Atualizar UI04_MemoryButton");
                btnRect.anchorMin = new Vector2(1, 1);
                btnRect.anchorMax = new Vector2(1, 1);
                btnRect.pivot = new Vector2(1, 1);
                btnRect.anchoredPosition = new Vector2(-28, -28);
                btnRect.sizeDelta = new Vector2(288, 60);
            }

            ApplyPanelVisual(btnRect, sprites, UiThemePalette.PanelFill, UiThemePalette.BeforePanelBorder, panelBorders, raycast: true);
            var counterBtn = btnRect.GetComponent<UnityEngine.UI.Button>();
            if (counterBtn == null) counterBtn = Undo.AddComponent<UnityEngine.UI.Button>(btnRect.gameObject);
            ConfigureButtonTint(counterBtn);

            EnsureIconChild(btnRect, "UI04_MemoryStar", sprites.star, new Vector2(16, -18), new Vector2(24, 24), UiThemePalette.BeforeAccent, accentGraphics);
            var counterLabel = EnsureTmpChild(btnRect, "UI04_MemoryCounterText", "Memórias 0/3", font, 22, UiThemePalette.TextPrimary, TextAlignmentOptions.Left);
            PositionTopLeft(counterLabel.rectTransform, 50, -14, 178, 32);

            var mBadge = FindChildByName(btnRect, "UI04_ShortcutBadge");
            if (mBadge == null)
            {
                mBadge = MakeRect("UI04_ShortcutBadge", btnRect, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-14, 0), new Vector2(32, 30));
                Undo.RegisterCreatedObjectUndo(mBadge.gameObject, "Criar UI04_ShortcutBadge");
            }
            ApplyPanelVisual(mBadge, sprites, UiThemePalette.PromptFill, UiThemePalette.BeforeHighlightBorder, highlightBorders, raycast: false);
            var mLabel = EnsureTmpChild(mBadge, "UI04_ShortcutText", "M", font, 17, UiThemePalette.TextSecondary, TextAlignmentOptions.Center);
            Stretch(mLabel.rectTransform, 0, 0);

            // Overlay + Journal modal
            var overlayRect = FindChildByName(canvasRect, "UI04_MemoryOverlay");
            if (overlayRect == null)
            {
                overlayRect = MakeRect("UI04_MemoryOverlay", canvasRect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                Undo.RegisterCreatedObjectUndo(overlayRect.gameObject, "Criar UI04_MemoryOverlay");
            }
            else
            {
                Stretch(overlayRect, 0, 0);
            }

            var dimImage = overlayRect.GetComponent<UnityEngine.UI.Image>();
            if (dimImage == null) dimImage = Undo.AddComponent<UnityEngine.UI.Image>(overlayRect.gameObject);
            dimImage.color = UiThemePalette.OverlayDim;
            dimImage.raycastTarget = true;

            var overlayCg = overlayRect.GetComponent<CanvasGroup>();
            if (overlayCg == null) overlayCg = Undo.AddComponent<CanvasGroup>(overlayRect.gameObject);

            var backdropBtn = overlayRect.GetComponent<UnityEngine.UI.Button>();
            if (backdropBtn == null) backdropBtn = Undo.AddComponent<UnityEngine.UI.Button>(overlayRect.gameObject);
            backdropBtn.transition = Selectable.Transition.None;

            var cardRect = FindChildByName(overlayRect, "UI04_MemoryJournal");
            if (cardRect == null)
            {
                cardRect = MakeRect("UI04_MemoryJournal", overlayRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800, 590));
                Undo.RegisterCreatedObjectUndo(cardRect.gameObject, "Criar UI04_MemoryJournal");
            }
            ApplyPanelVisual(cardRect, sprites, UiThemePalette.PanelFill, UiThemePalette.BeforePanelBorder, panelBorders, raycast: true);

            var title = EnsureTmpChild(cardRect, "UI04_JournalTitle", "Memórias de Aurora", font, 38, UiThemePalette.TextPrimary, TextAlignmentOptions.Left);
            PositionTopLeft(title.rectTransform, 36, -26, 620, 50);

            var subtitle = EnsureTmpChild(cardRect, "UI04_JournalSubtitle", "Fragmentos recuperados · Esc ou M para voltar", font, 20, UiThemePalette.TextSecondary, TextAlignmentOptions.Left);
            PositionTopLeft(subtitle.rectTransform, 36, -80, 650, 30);

            var closeRect = FindChildByName(cardRect, "UI04_CloseButton");
            if (closeRect == null)
            {
                closeRect = MakeRect("UI04_CloseButton", cardRect, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-24, -24), new Vector2(52, 48));
                Undo.RegisterCreatedObjectUndo(closeRect.gameObject, "Criar UI04_CloseButton");
            }
            ApplyPanelVisual(closeRect, sprites, UiThemePalette.PromptFill, UiThemePalette.BeforeHighlightBorder, highlightBorders, raycast: true);
            var closeBtn = closeRect.GetComponent<UnityEngine.UI.Button>();
            if (closeBtn == null) closeBtn = Undo.AddComponent<UnityEngine.UI.Button>(closeRect.gameObject);
            ConfigureButtonTint(closeBtn);
            var closeLabel = EnsureTmpChild(closeRect, "UI04_CloseLabel", "X", font, 24, UiThemePalette.TextPrimary, TextAlignmentOptions.Center);
            Stretch(closeLabel.rectTransform, 0, 0);

            var memoryAssets = new[]
            {
                AssetDatabase.LoadAssetAtPath<MemoryData>(FriendshipMemoryPath),
                AssetDatabase.LoadAssetAtPath<MemoryData>(MusicMemoryPath),
                AssetDatabase.LoadAssetAtPath<MemoryData>(TowerMemoryPath)
            };
            var defaultTitles = new[] { "Memória da Amizade", "Memória da Música", "Memória Final" };
            var defaultAreas = new[] { "Praça", "Cafeteria", "Torre" };

            var slotEntries = new MemoryJournalView.SlotEntry[3];
            for (var i = 0; i < 3; i++)
            {
                var slotName = "UI04_MemorySlot" + (i + 1);
                var slotRect = FindChildByName(cardRect, slotName);
                if (slotRect == null)
                {
                    slotRect = MakeRect(slotName, cardRect, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(36, -138 - i * 138), new Vector2(728, 122));
                    Undo.RegisterCreatedObjectUndo(slotRect.gameObject, "Criar " + slotName);
                }
                ApplyPanelVisual(slotRect, sprites, UiThemePalette.PromptFill, UiThemePalette.BeforeHighlightBorder, highlightBorders, raycast: false);

                var idxLabel = EnsureTmpChild(slotRect, "SlotIndex", "0" + (i + 1), font, 26, UiThemePalette.BeforeAccent, TextAlignmentOptions.Center);
                PositionTopLeft(idxLabel.rectTransform, 14, -18, 52, 42);
                accentGraphics.Add(idxLabel);

                var titleLabel = EnsureTmpChild(slotRect, "SlotTitle", defaultTitles[i], font, 24, UiThemePalette.TextPrimary, TextAlignmentOptions.Left);
                PositionTopLeft(titleLabel.rectTransform, 76, -14, 420, 34);

                var statusLabel = EnsureTmpChild(slotRect, "SlotStatus", "Não descoberta", font, 19, UiThemePalette.BeforeAccent, TextAlignmentOptions.Right);
                PositionTopRight(statusLabel.rectTransform, -18, -16, 230, 30);
                accentGraphics.Add(statusLabel);

                var detailLabel = EnsureTmpChild(slotRect, "SlotDetail", defaultAreas[i] + " · Explore para encontrar fragmentos", font, 19, UiThemePalette.TextSecondary, TextAlignmentOptions.TopLeft);
                PositionTopLeft(detailLabel.rectTransform, 76, -54, 632, 56);

                slotEntries[i] = new MemoryJournalView.SlotEntry
                {
                    memory = memoryAssets[i],
                    fallbackTitle = defaultTitles[i],
                    areaLabel = defaultAreas[i],
                    titleLabel = titleLabel,
                    statusLabel = statusLabel,
                    detailLabel = detailLabel
                };
            }

            overlayRect.gameObject.SetActive(false);

            var journal = canvasRect.GetComponent<MemoryJournalView>();
            if (journal == null) journal = Undo.AddComponent<MemoryJournalView>(canvasRect.gameObject);
            Undo.RecordObject(journal, "Configurar MemoryJournalView");

            var disabledList = new List<Behaviour>();
            if (router != null) disabledList.Add(router);
            if (interaction != null) disabledList.Add(interaction);

            var so = new SerializedObject(journal);
            so.FindProperty("state").objectReferenceValue = state;
            so.FindProperty("dialogueController").objectReferenceValue = dialogueController;
            so.FindProperty("pauseMenu").objectReferenceValue = pauseMenu;
            so.FindProperty("cancelAction").objectReferenceValue = cancelAction;
            so.FindProperty("overlayRoot").objectReferenceValue = overlayRect.gameObject;
            so.FindProperty("overlayCanvasGroup").objectReferenceValue = overlayCg;
            so.FindProperty("journalCardRect").objectReferenceValue = cardRect;
            so.FindProperty("counterButton").objectReferenceValue = counterBtn;
            so.FindProperty("closeButton").objectReferenceValue = closeBtn;
            so.FindProperty("backdropButton").objectReferenceValue = backdropBtn;
            so.FindProperty("counterLabel").objectReferenceValue = counterLabel;
            so.FindProperty("counterRect").objectReferenceValue = btnRect;

            var disabledProp = so.FindProperty("disabledWhileOpen");
            disabledProp.arraySize = disabledList.Count;
            for (var i = 0; i < disabledList.Count; i++)
                disabledProp.GetArrayElementAtIndex(i).objectReferenceValue = disabledList[i];

            var slotsProp = so.FindProperty("slots");
            slotsProp.arraySize = slotEntries.Length;
            for (var i = 0; i < slotEntries.Length; i++)
            {
                var elem = slotsProp.GetArrayElementAtIndex(i);
                elem.FindPropertyRelative("memory").objectReferenceValue = slotEntries[i].memory;
                elem.FindPropertyRelative("fallbackTitle").stringValue = slotEntries[i].fallbackTitle;
                elem.FindPropertyRelative("areaLabel").stringValue = slotEntries[i].areaLabel;
                elem.FindPropertyRelative("titleLabel").objectReferenceValue = slotEntries[i].titleLabel;
                elem.FindPropertyRelative("statusLabel").objectReferenceValue = slotEntries[i].statusLabel;
                elem.FindPropertyRelative("detailLabel").objectReferenceValue = slotEntries[i].detailLabel;
            }
            so.ApplyModifiedProperties();

            return journal;
        }

        private static void StylePauseMenu(PauseMenu pauseMenu, UiSprites sprites, List<Graphic> panelBorders, List<Graphic> highlightBorders)
        {
            var so = new SerializedObject(pauseMenu);
            var panel = so.FindProperty("panel").objectReferenceValue as GameObject;
            var continueBtn = so.FindProperty("continueButton").objectReferenceValue as UnityEngine.UI.Button;
            var quitBtn = so.FindProperty("quitButton").objectReferenceValue as UnityEngine.UI.Button;

            if (panel != null && panel.transform is RectTransform panelRect)
            {
                var panelImg = panel.GetComponent<UnityEngine.UI.Image>();
                if (panelImg != null)
                {
                    Undo.RecordObject(panelImg, "Estilizar fundo PauseMenu");
                    panelImg.color = UiThemePalette.OverlayDim;
                }
            }

            foreach (var btn in new[] { continueBtn, quitBtn })
            {
                if (btn == null || !(btn.transform is RectTransform btnRect)) continue;
                ApplyPanelVisual(btnRect, sprites, UiThemePalette.PromptFill, UiThemePalette.BeforeHighlightBorder, highlightBorders, raycast: true);
                ConfigureButtonTint(btn);
            }
        }

        private static void WireThemeController(
            UiThemePaletteController controller,
            InvestigationState state,
            MemoryData memory,
            List<Graphic> panelBorders,
            List<Graphic> highlightBorders,
            List<Graphic> accentGraphics)
        {
            var so = new SerializedObject(controller);
            so.FindProperty("state").objectReferenceValue = state;
            so.FindProperty("memory").objectReferenceValue = memory;
            SetGraphicArray(so.FindProperty("panelBorders"), panelBorders);
            SetGraphicArray(so.FindProperty("highlightBorders"), highlightBorders);
            SetGraphicArray(so.FindProperty("accentGraphics"), accentGraphics);
            so.ApplyModifiedProperties();
        }

        private static void SetGraphicArray(SerializedProperty prop, List<Graphic> items)
        {
            prop.arraySize = items.Count;
            for (var i = 0; i < items.Count; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }

        private static RectTransform EnsureKeyBadge(
            RectTransform promptRect,
            UiSprites sprites,
            TMP_FontAsset font,
            List<Graphic> highlightBorders,
            List<Graphic> accentGraphics)
        {
            var badge = FindChildByName(promptRect, "UI04_KeyBadge");
            if (badge == null)
            {
                badge = MakeRect("UI04_KeyBadge", promptRect, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(34, 34));
                Undo.RegisterCreatedObjectUndo(badge.gameObject, "Criar UI04_KeyBadge");
            }

            var le = badge.GetComponent<LayoutElement>();
            if (le == null) le = Undo.AddComponent<LayoutElement>(badge.gameObject);
            le.minWidth = 34;
            le.minHeight = 34;
            le.preferredWidth = 34;
            le.preferredHeight = 34;

            ApplyPanelVisual(badge, sprites, UiThemePalette.PanelFill, UiThemePalette.BeforeHighlightBorder, highlightBorders, raycast: false);
            var keyText = EnsureTmpChild(badge, "UI04_KeyLabel", "E", font, 20, UiThemePalette.BeforeAccent, TextAlignmentOptions.Center);
            Stretch(keyText.rectTransform, 0, 0);
            accentGraphics.Add(keyText);
            return badge;
        }

        private static RectTransform EnsureContinueArrow(RectTransform dlgRect, UiSprites sprites, List<Graphic> accentGraphics)
        {
            var arrow = FindChildByName(dlgRect, "UI04_ContinueArrow");
            if (arrow == null)
            {
                arrow = MakeRect("UI04_ContinueArrow", dlgRect, new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-26, 18), new Vector2(18, 18));
                Undo.RegisterCreatedObjectUndo(arrow.gameObject, "Criar UI04_ContinueArrow");
            }
            var img = arrow.GetComponent<UnityEngine.UI.Image>();
            if (img == null) img = Undo.AddComponent<UnityEngine.UI.Image>(arrow.gameObject);
            img.sprite = sprites.arrowDown;
            img.color = UiThemePalette.BeforeAccent;
            img.preserveAspect = true;
            img.raycastTarget = false;
            accentGraphics.Add(img);
            return arrow;
        }

        private static (GameObject container, UnityEngine.UI.Image image) EnsurePortraitSlot(
            RectTransform dlgRect,
            UiSprites sprites,
            List<Graphic> panelBorders)
        {
            var container = FindChildByName(dlgRect, "UI04_Portrait");
            if (container == null)
            {
                container = MakeRect("UI04_Portrait", dlgRect, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(-148, 0), new Vector2(132, 132));
                Undo.RegisterCreatedObjectUndo(container.gameObject, "Criar UI04_Portrait");
            }
            ApplyPanelVisual(container, sprites, UiThemePalette.PanelFill, UiThemePalette.BeforePanelBorder, panelBorders, raycast: false);

            var imgRect = FindChildByName(container, "PortraitImage");
            if (imgRect == null)
            {
                imgRect = MakeRect("PortraitImage", container, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                Stretch(imgRect, 10, 10);
                Undo.RegisterCreatedObjectUndo(imgRect.gameObject, "Criar PortraitImage");
            }
            var img = imgRect.GetComponent<UnityEngine.UI.Image>();
            if (img == null) img = Undo.AddComponent<UnityEngine.UI.Image>(imgRect.gameObject);
            img.preserveAspect = true;
            img.raycastTarget = false;
            container.gameObject.SetActive(img.sprite != null);
            return (container.gameObject, img);
        }

        private static UnityEngine.UI.Image ApplyPanelVisual(
            RectTransform target,
            UiSprites sprites,
            Color fillColor,
            Color borderColor,
            List<Graphic> borderRegistry,
            bool raycast)
        {
            var fill = target.GetComponent<UnityEngine.UI.Image>();
            if (fill == null) fill = Undo.AddComponent<UnityEngine.UI.Image>(target.gameObject);
            Undo.RecordObject(fill, "Aplicar sprite de fundo");
            fill.sprite = sprites.fill;
            fill.type = UnityEngine.UI.Image.Type.Sliced;
            fill.color = fillColor;
            fill.raycastTarget = raycast;

            var borderRect = FindChildByName(target, "UI04_Border");
            if (borderRect == null)
            {
                borderRect = MakeRect("UI04_Border", target, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                Undo.RegisterCreatedObjectUndo(borderRect.gameObject, "Criar UI04_Border");
            }
            Stretch(borderRect, 0, 0);

            var le = borderRect.GetComponent<LayoutElement>();
            if (le == null) le = Undo.AddComponent<LayoutElement>(borderRect.gameObject);
            le.ignoreLayout = true;

            var borderImg = borderRect.GetComponent<UnityEngine.UI.Image>();
            if (borderImg == null) borderImg = Undo.AddComponent<UnityEngine.UI.Image>(borderRect.gameObject);
            Undo.RecordObject(borderImg, "Aplicar sprite de borda");
            borderImg.sprite = sprites.border;
            borderImg.type = UnityEngine.UI.Image.Type.Sliced;
            borderImg.color = borderColor;
            borderImg.raycastTarget = false;

            if (borderRegistry != null && !borderRegistry.Contains(borderImg))
                borderRegistry.Add(borderImg);

            return borderImg;
        }

        private static void ConfigurePillLayout(RectTransform pill, int padX, int padY, float spacing)
        {
            var hlg = pill.GetComponent<HorizontalLayoutGroup>();
            if (hlg == null) hlg = Undo.AddComponent<HorizontalLayoutGroup>(pill.gameObject);
            hlg.padding = new RectOffset(padX, padX, padY, padY);
            hlg.spacing = spacing;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            var csf = pill.GetComponent<ContentSizeFitter>();
            if (csf == null) csf = Undo.AddComponent<ContentSizeFitter>(pill.gameObject);
            csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        private static void ConfigureCanvasScaler(Canvas canvas)
        {
            var scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler == null) scaler = Undo.AddComponent<CanvasScaler>(canvas.gameObject);
            Undo.RecordObject(scaler, "Configurar CanvasScaler");
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        private static void ConfigureButtonTint(UnityEngine.UI.Button button)
        {
            button.transition = Selectable.Transition.ColorTint;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.08f, 1.04f, 1.14f, 1f);
            colors.pressedColor = new Color(0.86f, 0.82f, 0.92f, 1f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;
        }

        private static RectTransform EnsureIconChild(
            RectTransform parent,
            string name,
            Sprite sprite,
            Vector2 topLeftPos,
            Vector2 size,
            Color color,
            List<Graphic> accentGraphics)
        {
            var rect = FindChildByName(parent, name);
            if (rect == null)
            {
                rect = MakeRect(name, parent, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0.5f, 0.5f),
                    new Vector2(topLeftPos.x + size.x * 0.5f, topLeftPos.y - size.y * 0.5f), size);
                Undo.RegisterCreatedObjectUndo(rect.gameObject, "Criar " + name);
            }
            var img = rect.GetComponent<UnityEngine.UI.Image>();
            if (img == null) img = Undo.AddComponent<UnityEngine.UI.Image>(rect.gameObject);
            img.sprite = sprite;
            img.color = color;
            img.preserveAspect = true;
            img.raycastTarget = false;
            if (accentGraphics != null && !accentGraphics.Contains(img))
                accentGraphics.Add(img);
            return rect;
        }

        private static TMP_Text EnsureTmpChild(
            RectTransform parent,
            string name,
            string text,
            TMP_FontAsset font,
            float fontSize,
            Color color,
            TextAlignmentOptions alignment)
        {
            var rect = FindChildByName(parent, name);
            if (rect == null)
            {
                rect = MakeRect(name, parent, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, new Vector2(200, 32));
                Undo.RegisterCreatedObjectUndo(rect.gameObject, "Criar " + name);
            }
            var tmp = rect.GetComponent<TextMeshProUGUI>();
            if (tmp == null) tmp = Undo.AddComponent<TextMeshProUGUI>(rect.gameObject);
            tmp.font = font;
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static TMP_Text CreateTmp(
            string name,
            RectTransform parent,
            string text,
            TMP_FontAsset font,
            float fontSize,
            Color color,
            TextAlignmentOptions alignment,
            bool stretch,
            float padX = 12,
            float padY = 8)
        {
            var rect = MakeRect(name, parent, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, new Vector2(200, 32));
            if (stretch) Stretch(rect, padX, padY);
            var tmp = rect.gameObject.AddComponent<TextMeshProUGUI>();
            tmp.font = font;
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.textWrappingMode = stretch ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            tmp.overflowMode = stretch ? TextOverflowModes.Ellipsis : TextOverflowModes.Overflow;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static RectTransform MakeRect(string name, RectTransform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var obj = new GameObject(name, typeof(RectTransform));
            var rt = obj.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private static void Stretch(RectTransform rt, float padX, float padY)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(padX, padY);
            rt.offsetMax = new Vector2(-padX, -padY);
        }

        private static void PositionTopLeft(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static void PositionTopRight(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2(1, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(1, 1);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static RectTransform FindChildByName(Transform parent, string childName)
        {
            if (parent == null) return null;
            for (var i = 0; i < parent.childCount; i++)
            {
                var child = parent.GetChild(i);
                if (child.name == childName) return child as RectTransform;
            }
            return null;
        }

        private static void EnsureEventSystem(Scene scene)
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            SceneManager.MoveGameObjectToScene(go, scene);
            Undo.RegisterCreatedObjectUndo(go, "Criar EventSystem");
        }

        private static Canvas ResolveMainCanvas(Scene scene, params Component[] hints)
        {
            foreach (var hint in hints)
            {
                if (hint == null) continue;
                var canvas = hint.GetComponentInParent<Canvas>(true);
                if (canvas != null && canvas.gameObject.name != "PauseCanvas") return canvas;
            }
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var canvas in root.GetComponentsInChildren<Canvas>(true))
                    if (canvas.gameObject.name != "PauseCanvas") return canvas;
            }
            return null;
        }

        private static MemoryData ResolveAreaMemory(string sceneName, InvestigationHudView hudView)
        {
            var fromHud = GetObjectField<MemoryData>(hudView, "memory");
            if (fromHud != null) return fromHud;
            if (sceneName.IndexOf("Cafeteria", StringComparison.OrdinalIgnoreCase) >= 0)
                return AssetDatabase.LoadAssetAtPath<MemoryData>(MusicMemoryPath);
            if (sceneName.IndexOf("Tower", StringComparison.OrdinalIgnoreCase) >= 0)
                return AssetDatabase.LoadAssetAtPath<MemoryData>(TowerMemoryPath);
            return AssetDatabase.LoadAssetAtPath<MemoryData>(FriendshipMemoryPath);
        }

        private static void HideLegacyTopLeftPanels(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var canvas in root.GetComponentsInChildren<Canvas>(true))
                {
                    if (canvas.gameObject.name == "PauseCanvas") continue;
                    foreach (var legacyName in new[] { "Controls", "Instructions", "Title" })
                    {
                        var legacy = FindChildByName(canvas.transform, legacyName);
                        if (legacy != null && legacy.gameObject.activeSelf)
                        {
                            Undo.RecordObject(legacy.gameObject, "Ocultar " + legacyName + " legado");
                            legacy.gameObject.SetActive(false);
                        }
                    }
                }
            }
        }

        private static ScenePreset GetPreset(string sceneName)
        {
            if (sceneName.IndexOf("Cafeteria", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return new ScenePreset
                {
                    areaSubtitle = "Cafeteria · WASD mover · Esc pausa",
                    undiscoveredObjective = "Explore a cafeteria e procure fragmentos.",
                    readyObjective = "Mostre as pistas à Dona Marta.",
                    checklistReadyObjective = "Objetivo: mostre as pistas à Dona Marta.",
                    recoveredObjective = "Saia pela porta restaurada.",
                    showChecklistObjectiveLine = false
                };
            }
            if (sceneName.IndexOf("Tower", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return new ScenePreset
                {
                    areaSubtitle = "Torre de Aurora · WASD mover · Esc pausa",
                    undiscoveredObjective = "Explore a torre e procure fragmentos.",
                    readyObjective = "Mostre as pistas à Helena.",
                    checklistReadyObjective = "Objetivo: mostre as pistas à Helena.",
                    recoveredObjective = "A memória final foi restaurada.",
                    showChecklistObjectiveLine = false
                };
            }
            if (sceneName.IndexOf("PracaTeste", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return new ScenePreset
                {
                    areaSubtitle = "Praça de Aurora · WASD mover · Esc pausa",
                    undiscoveredObjective = "Explore a praça e procure fragmentos.",
                    readyObjective = "Mostre as pistas ao Caio.",
                    checklistReadyObjective = "Objetivo: mostre as pistas ao Caio.",
                    recoveredObjective = "Atravesse o portão ao sul, rumo à Cafeteria.",
                    showChecklistObjectiveLine = true
                };
            }
            return new ScenePreset
            {
                areaSubtitle = "Praça de Aurora · WASD mover · Esc pausa",
                undiscoveredObjective = "Explore a praça e procure fragmentos.",
                readyObjective = "Mostre as pistas ao Caio.",
                checklistReadyObjective = "Objetivo: mostre as pistas ao Caio.",
                recoveredObjective = "Atravesse o portão ao norte, rumo à Cafeteria.",
                showChecklistObjectiveLine = false
            };
        }

        private static T FindInScene<T>(Scene scene) where T : Component
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var found = root.GetComponentInChildren<T>(true);
                if (found != null) return found;
            }
            return null;
        }

        private static T GetObjectField<T>(Object target, string fieldName) where T : Object
        {
            if (target == null) return null;
            var prop = new SerializedObject(target).FindProperty(fieldName);
            return prop != null ? prop.objectReferenceValue as T : null;
        }

        private static void SetSerializedRefs(Object target, params (string name, Object value)[] refs)
        {
            var so = new SerializedObject(target);
            foreach (var (name, value) in refs)
            {
                var prop = so.FindProperty(name);
                if (prop != null) prop.objectReferenceValue = value;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static TMP_FontAsset ResolveDefaultFont()
        {
            if (TMP_Settings.defaultFontAsset != null) return TMP_Settings.defaultFontAsset;
            var matches = AssetDatabase.FindAssets("t:TMP_FontAsset");
            return matches.Length > 0
                ? AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(matches[0]))
                : null;
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            var slash = folder.LastIndexOf('/');
            var parent = folder.Substring(0, slash);
            var name = folder.Substring(slash + 1);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }

        private static Sprite CreateRoundedPanelSprite(string assetPath, bool borderOnly)
        {
            const int size = 64;
            const int radius = 12;
            const int borderWidth = 3;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var white = new Color32(255, 255, 255, 255);
            var clear = new Color32(0, 0, 0, 0);

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var outer = InsideRounded(x, y, size, size, radius);
                    var inner = InsideRounded(x - borderWidth, y - borderWidth, size - 2 * borderWidth, size - 2 * borderWidth, radius - borderWidth);
                    var paint = borderOnly ? (outer && !inner) : outer;
                    tex.SetPixel(x, y, paint ? white : clear);
                }
            }
            tex.Apply();
            return WriteAndImportSprite(assetPath, tex, new Vector4(15, 15, 15, 15), FilterMode.Point, 64f);
        }

        private static Sprite CreateDiamondIconSprite(string assetPath)
        {
            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var center = (size - 1) * 0.5f;
            const float outerR = 13f;
            const float innerR = 8.2f;

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var d = Mathf.Abs(x - center) + Mathf.Abs(y - center);
                    var alpha = Mathf.Clamp01(outerR - d) * Mathf.Clamp01(d - innerR);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            return WriteAndImportSprite(assetPath, tex, Vector4.zero, FilterMode.Bilinear, 32f);
        }

        private static Sprite CreateStarIconSprite(string assetPath)
        {
            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var center = (size - 1) * 0.5f;
            const float radius = 13.5f;

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var nx = Mathf.Abs(x - center) / radius;
                    var ny = Mathf.Abs(y - center) / radius;
                    // Astroid curve (x^0.65 + y^0.65 <= 1) gives a crisp 4-point sparkle star.
                    var dist = Mathf.Pow(nx, 0.65f) + Mathf.Pow(ny, 0.65f);
                    var alpha = Mathf.Clamp01((1f - dist) * 6f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            return WriteAndImportSprite(assetPath, tex, Vector4.zero, FilterMode.Bilinear, 32f);
        }

        private static Sprite CreateArrowDownIconSprite(string assetPath)
        {
            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var center = (size - 1) * 0.5f;

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    // Triangle pointing down: y from 6 (tip) to 24 (base).
                    var ny = (y - 6f) / 18f;
                    var halfWidth = ny * 11f;
                    var insideY = ny >= 0f && ny <= 1f;
                    var edgeDist = halfWidth - Mathf.Abs(x - center);
                    var alpha = insideY ? Mathf.Clamp01(edgeDist + 0.5f) : 0f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            return WriteAndImportSprite(assetPath, tex, Vector4.zero, FilterMode.Bilinear, 32f);
        }

        private static Sprite WriteAndImportSprite(string assetPath, Texture2D tex, Vector4 border, FilterMode filter, float ppu)
        {
            File.WriteAllBytes(assetPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = ppu;
                importer.spriteBorder = border;
                importer.filterMode = filter;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static bool InsideRounded(int x, int y, int w, int h, int r)
        {
            if (x < 0 || y < 0 || x >= w || y >= h) return false;
            var nx = Mathf.Clamp(x, r, w - 1 - r);
            var ny = Mathf.Clamp(y, r, h - 1 - r);
            var dx = x - nx;
            var dy = y - ny;
            return dx * dx + dy * dy <= r * r;
        }
    }
}
