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
    // UI04 + UI09 conciliation: uses development's pixel-art UI_Panel / UI_Button frames ("Noite de Aurora")
    // and overlays a 16x16 pixel-art UC_PixelBorder (border 5,5,5,5, PPU 100, scale 0.4) so borders and accents
    // transition smoothly from Before (lilac/lavender) to After (warm gold) when the area's memory is recovered.
    public static class UltimaChamadaUiBuilder
    {
        public const string Ui09Folder = "Assets/Art/UI";
        public const string SpriteFolder = "Assets/Art/UI/Generated";
        public const string PrefabFolder = "Assets/Prefabs/UI";
        public const string PrefabPath = PrefabFolder + "/UltimaChamadaHudCanvas.prefab";

        private const string Ui09PanelPath = Ui09Folder + "/UI_Panel.png";
        private const string Ui09ButtonPath = Ui09Folder + "/UI_Button.png";
        private const string PixelBorderSpritePath = SpriteFolder + "/UC_PixelBorder.png";
        private const string LegacyFillSpritePath = SpriteFolder + "/UC_PanelFill.png";
        private const string LegacyBorderSpritePath = SpriteFolder + "/UC_PanelBorder.png";
        private const string DiamondSpritePath = SpriteFolder + "/UC_IconDiamond.png";
        private const string StarSpritePath = SpriteFolder + "/UC_IconStar.png";
        private const string ArrowSpritePath = SpriteFolder + "/UC_IconArrowDown.png";

        private const float Ui09PixelScale = 0.4f;
        private static readonly Color Ui09ButtonNormal = new Color32(0x6D, 0x5F, 0x8A, 0xFF);
        private static readonly Color Ui09ButtonGold = new Color32(0xE0, 0xB4, 0x5A, 0xFF);
        private static readonly Color Ui09ButtonPressed = new Color32(0xB8, 0x8F, 0x40, 0xFF);

        private const string FriendshipMemoryPath = "Assets/ScriptableObjects/Investigation/Memory_friendship.asset";
        private const string MusicMemoryPath = "Assets/ScriptableObjects/Investigation/Cafeteria/Memory_music.asset";
        private const string TowerMemoryPath = "Assets/ScriptableObjects/Investigation/Tower/Memory_tower.asset";

        private struct UiSprites
        {
            public Sprite panel;
            public Sprite button;
            public Sprite pixelBorder;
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
                EditorUtility.DisplayDialog("Ultima Chamada UI", "UI pixel-art Before/After aplicada e salva em todas as cenas de gameplay.", "OK");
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
            if (AssetDatabase.LoadAssetAtPath<Object>(LegacyFillSpritePath) != null)
                AssetDatabase.DeleteAsset(LegacyFillSpritePath);
            if (AssetDatabase.LoadAssetAtPath<Object>(LegacyBorderSpritePath) != null)
                AssetDatabase.DeleteAsset(LegacyBorderSpritePath);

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
            Debug.Log("Ultima Chamada UI: sprites e prefab salvos em " + PrefabPath);
            if (showDialog)
                EditorUtility.DisplayDialog("Ultima Chamada UI", "Sprites pixel-art Before/After e prefab salvos em:\n" + PrefabPath, "OK");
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
            var interlude = FindInScene<VideoInterlude>(scene);
            var fader = FindInScene<SceneFader>(scene);
            var router = FindInScene<FoundationInputRouter>(scene);
            var interaction = FindInScene<PlayerInteraction>(scene);
            var inputReader = FindInScene<PlayerInputReader>(scene);

            var targetCanvas = ResolveMainCanvas(scene, dialogueView, hudView, promptView, notificationView);
            if (targetCanvas == null)
                throw new InvalidOperationException("Nenhum Canvas de HUD encontrado na cena ativa.");

            Undo.IncrementCurrentGroup();
            var undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Ultima Chamada: Aplicar UI Pixel-Art Reativa");

            var panelBorders = new List<Graphic>();
            var highlightBorders = new List<Graphic>();
            var accentGraphics = new List<Graphic>();

            ConfigureCanvasScaler(targetCanvas);
            var canvasRect = targetCanvas.GetComponent<RectTransform>();

            var areaMemory = ResolveAreaMemory(scene.name, hudView);

            // 1. Hide legacy Controls/Instructions panels in top-left across HUD canvases (excluding Pause/Video/Fade).
            HideLegacyTopLeftPanels(scene);

            // 2. Top-left Objective Banner.
            EnsureObjectiveBanner(
                canvasRect, sprites, font, state, areaMemory, preset,
                panelBorders, accentGraphics);

            // 3. Style InvestigationHud (top-right below MemoryButton, preserving 1 direct TMP_Text child and multi-memory array).
            if (hudView != null)
            {
                StyleInvestigationHud(hudView, sprites, preset, panelBorders);
            }

            // 4. Style Notification (top-center pill; NotificationAnimator owns Notification/UI04_Border).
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
                canvasRect, sprites, font, state, dialogueController, pauseMenu, interlude, fader, cancelRef,
                router, interaction, panelBorders, highlightBorders, accentGraphics);

            // Preserve development's PauseMenu UI (UI_Panel + UI_Button + VolumeSliders) untouched; only link journal.
            if (pauseMenu != null)
            {
                Undo.RecordObject(pauseMenu, "Vincular MemoryJournal ao PauseMenu");
                var soPause = new SerializedObject(pauseMenu);
                soPause.FindProperty("memoryJournal").objectReferenceValue = journal;
                soPause.ApplyModifiedProperties();
            }

            // 8. Theme Palette Controller (Before lilac -> After gold).
            var theme = targetCanvas.GetComponent<UiThemePaletteController>();
            if (theme == null) theme = Undo.AddComponent<UiThemePaletteController>(targetCanvas.gameObject);
            Undo.RecordObject(theme, "Configurar UiThemePaletteController");
            WireThemeController(theme, state, areaMemory, panelBorders, highlightBorders, accentGraphics);

            // 9. EventSystem with InputSystemUIInputModule.
            EnsureEventSystem(scene);

            Undo.CollapseUndoOperations(undoGroup);
            if (!EditorSceneManager.IsPreviewScene(scene))
                EditorSceneManager.MarkSceneDirty(scene);

            Debug.Log($"Ultima Chamada UI: estilo pixel-art Before/After aplicado em '{scene.name}' (bordas={panelBorders.Count}, destaques={highlightBorders.Count}, acentos={accentGraphics.Count}).");
            if (showDialog)
                EditorUtility.DisplayDialog("Ultima Chamada UI", $"UI aplicada na cena '{scene.name}'.\nSalve a cena (Ctrl+S) após inspecionar.", "OK");
        }

        private static UiSprites EnsureSprites(bool forceRegenerate = false)
        {
            EnsureFolder("Assets/Art");
            EnsureFolder(Ui09Folder);
            EnsureFolder(SpriteFolder);

            var panelSprite = EnsureUi09SpriteImported(Ui09PanelPath, new Vector4(5, 5, 5, 5));
            var buttonSprite = EnsureUi09SpriteImported(Ui09ButtonPath, new Vector4(4, 4, 4, 4));
            if (panelSprite == null || buttonSprite == null)
                throw new InvalidOperationException("Sprites UI09 (UI_Panel.png / UI_Button.png) não encontrados em Assets/Art/UI/.");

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
                panel = panelSprite,
                button = buttonSprite,
                pixelBorder = LoadOrCreate(PixelBorderSpritePath, CreatePixelFrameBorderSprite),
                diamond = LoadOrCreate(DiamondSpritePath, CreateDiamondIconSprite),
                star = LoadOrCreate(StarSpritePath, CreateStarIconSprite),
                arrowDown = LoadOrCreate(ArrowSpritePath, CreateArrowDownIconSprite)
            };
        }

        private static Sprite EnsureUi09SpriteImported(string path, Vector4 border)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return null;
            if (importer.textureType != TextureImporterType.Sprite || importer.spriteBorder != border || importer.filterMode != FilterMode.Point)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                importer.spriteBorder = border;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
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
            ApplyPanelVisual(hudRect, sprites, UiThemePalette.BeforePanelBorder, panelBorders, raycast: false);
            var hudLabel = CreateTmp("HudLabel", hudRect, "Pistas 0/3\n[ ] ???\n[ ] ???\n[ ] ???\nMemória: Amizade — não descoberta",
                font, 21, UiThemePalette.TextPrimary, TextAlignmentOptions.TopLeft, stretch: true, padX: 18, padY: 14);
            var hudView = root.AddComponent<InvestigationHudView>();
            SetSerializedRefs(hudView, ("label", hudLabel));

            // Notification pill (border owned exclusively by NotificationAnimator)
            var notifRect = MakeRect("Notification", parent, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -28), new Vector2(420, 54));
            var notifBorder = ApplyPanelVisual(notifRect, sprites, UiThemePalette.BeforeHighlightBorder, null, raycast: false);
            ConfigurePillLayout(notifRect, 20, 12, 10);
            var notifCg = notifRect.gameObject.AddComponent<CanvasGroup>();
            var notifLabel = CreateTmp("NotificationLabel", notifRect, "Pista descoberta", font, 22, UiThemePalette.TextPrimary, TextAlignmentOptions.Center, stretch: false);
            notifBorder.transform.SetAsLastSibling();
            var notifView = root.AddComponent<NotificationView>();
            SetSerializedRefs(notifView, ("contentRoot", notifRect.gameObject), ("label", notifLabel));
            var notifAnim = root.AddComponent<NotificationAnimator>();
            SetSerializedRefs(notifAnim, ("notificationView", notifView), ("canvasGroup", notifCg), ("animatedRoot", notifRect), ("borderGraphic", notifBorder), ("label", notifLabel));
            notifRect.gameObject.SetActive(false);

            // Prompt pill
            var promptRect = MakeRect("InteractionPrompt", parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -135), new Vector2(260, 56));
            var promptBorder = ApplyPanelVisual(promptRect, sprites, UiThemePalette.BeforeHighlightBorder, highlightBorders, raycast: false);
            ConfigurePillLayout(promptRect, 18, 11, 10);
            var promptCg = promptRect.gameObject.AddComponent<CanvasGroup>();
            var keyBadge = EnsureKeyBadge(promptRect, sprites, font, highlightBorders, accentGraphics);
            var promptLabel = CreateTmp("PromptLabel", promptRect, "Examinar", font, 23, UiThemePalette.TextPrimary, TextAlignmentOptions.Left, stretch: false);
            keyBadge.SetAsFirstSibling();
            promptBorder.transform.SetAsLastSibling();
            var promptView = root.AddComponent<InteractionPromptView>();
            SetSerializedRefs(promptView, ("contentRoot", promptRect.gameObject), ("label", promptLabel));
            var promptAnim = root.AddComponent<InteractionPromptAnimator>();
            SetSerializedRefs(promptAnim, ("promptView", promptView), ("canvasGroup", promptCg), ("animatedRoot", promptRect), ("keyBadgeRoot", keyBadge.gameObject), ("keyBadgeRect", keyBadge));
            promptRect.gameObject.SetActive(false);

            // Dialogue panel
            var dlgRect = MakeRect("DialoguePanel", parent, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 32), new Vector2(1240, 196));
            var dlgBorder = ApplyPanelVisual(dlgRect, sprites, UiThemePalette.BeforePanelBorder, panelBorders, raycast: false);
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
            dlgBorder.transform.SetAsLastSibling();
            var dlgView = root.AddComponent<DialogueView>();
            SetSerializedRefs(dlgView, ("contentRoot", dlgRect.gameObject), ("speakerLabel", speakerLabel), ("lineLabel", lineLabel));
            var dlgAnim = root.AddComponent<DialoguePanelAnimator>();
            SetSerializedRefs(dlgAnim, ("dialogueView", dlgView), ("canvasGroup", dlgCg), ("animatedRoot", dlgRect), ("continueIndicator", arrowRect.gameObject), ("continueRect", arrowRect), ("portraitImage", portraitImg), ("portraitContainer", portraitContainer));
            dlgRect.gameObject.SetActive(false);

            EnsureMemoryJournal(parent, sprites, font, null, null, null, null, null, null, null, null, panelBorders, highlightBorders, accentGraphics);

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
                bannerRect = MakeRect("UI04_ObjectiveBanner", canvasRect, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(28, -28), new Vector2(640, 82));
                Undo.RegisterCreatedObjectUndo(bannerRect.gameObject, "Criar ObjectiveBanner");
            }
            else
            {
                Undo.RecordObject(bannerRect, "Atualizar ObjectiveBanner");
                bannerRect.anchorMin = new Vector2(0, 1);
                bannerRect.anchorMax = new Vector2(0, 1);
                bannerRect.pivot = new Vector2(0, 1);
                bannerRect.anchoredPosition = new Vector2(28, -28);
                bannerRect.sizeDelta = new Vector2(640, 82);
            }

            var borderImg = ApplyPanelVisual(bannerRect, sprites, UiThemePalette.BeforePanelBorder, panelBorders, raycast: false);

            var iconRect = EnsureIconChild(bannerRect, "UI04_ObjectiveIcon", sprites.diamond, new Vector2(20, -20), new Vector2(24, 24), UiThemePalette.BeforeAccent, accentGraphics);

            var objLabel = EnsureTmpChild(bannerRect, "UI04_ObjectiveText", preset.undiscoveredObjective, font, 23, UiThemePalette.TextPrimary, TextAlignmentOptions.Left);
            objLabel.enableAutoSizing = true;
            objLabel.fontSizeMin = 17f;
            objLabel.fontSizeMax = 23f;
            objLabel.textWrappingMode = TextWrappingModes.NoWrap;
            PositionTopLeft(objLabel.rectTransform, 56, -12, 562, 34);

            var subLabel = EnsureTmpChild(bannerRect, "UI04_AreaSubtitle", preset.areaSubtitle, font, 17, UiThemePalette.TextSecondary, TextAlignmentOptions.Left);
            PositionTopLeft(subLabel.rectTransform, 56, -48, 562, 24);

            borderImg.transform.SetAsLastSibling();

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
            var memoriesProp = so.FindProperty("memories");
            var hasMultiMemories = memoriesProp != null && memoriesProp.arraySize > 1;
            var hudRect = label != null && label.transform.parent is RectTransform parentRect
                ? parentRect
                : hudView.GetComponent<RectTransform>();

            UnityEngine.UI.Image borderImg = null;
            if (hudRect != null)
            {
                Undo.RecordObject(hudRect, "Estilizar InvestigationHud");
                hudRect.anchorMin = new Vector2(1, 1);
                hudRect.anchorMax = new Vector2(1, 1);
                hudRect.pivot = new Vector2(1, 1);
                hudRect.anchoredPosition = new Vector2(-28, -98);
                var targetHeight = preset.showChecklistObjectiveLine
                    ? (hasMultiMemories ? 328 : 290)
                    : (hasMultiMemories ? 250 : 204);
                hudRect.sizeDelta = new Vector2(368, targetHeight);
                borderImg = ApplyPanelVisual(hudRect, sprites, UiThemePalette.BeforePanelBorder, panelBorders, raycast: false);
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
                lr.offsetMin = new Vector2(18, 14);
                lr.offsetMax = new Vector2(-18, -14);
            }

            if (borderImg != null) borderImg.transform.SetAsLastSibling();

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

            var border = ApplyPanelVisual(rect, sprites, UiThemePalette.BeforeHighlightBorder, null, raycast: false);
            ConfigurePillLayout(rect, 22, 12, 10);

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

            border.transform.SetAsLastSibling();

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

            var border = ApplyPanelVisual(rect, sprites, UiThemePalette.BeforeHighlightBorder, highlightBorders, raycast: false);
            ConfigurePillLayout(rect, 18, 11, 10);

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

            border.transform.SetAsLastSibling();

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

            var border = ApplyPanelVisual(rect, sprites, UiThemePalette.BeforePanelBorder, panelBorders, raycast: false);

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
            border.transform.SetAsLastSibling();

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
            VideoInterlude interlude,
            SceneFader fader,
            InputActionReference cancelAction,
            FoundationInputRouter router,
            PlayerInteraction interaction,
            List<Graphic> panelBorders,
            List<Graphic> highlightBorders,
            List<Graphic> accentGraphics)
        {
            // Top-right button (styled with UI_Button for UI09 consistency)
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

            var counterBtn = ApplyUi09ButtonVisual(btnRect, sprites);

            EnsureIconChild(btnRect, "UI04_MemoryStar", sprites.star, new Vector2(16, -18), new Vector2(24, 24), UiThemePalette.BeforeAccent, accentGraphics);
            var counterLabel = EnsureTmpChild(btnRect, "UI04_MemoryCounterText", "Memórias 0/3", font, 22, UiThemePalette.TextPrimary, TextAlignmentOptions.Left);
            PositionTopLeft(counterLabel.rectTransform, 50, -14, 178, 32);

            var mBadge = FindChildByName(btnRect, "UI04_ShortcutBadge");
            if (mBadge == null)
            {
                mBadge = MakeRect("UI04_ShortcutBadge", btnRect, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-14, 0), new Vector2(34, 32));
                Undo.RegisterCreatedObjectUndo(mBadge.gameObject, "Criar UI04_ShortcutBadge");
            }
            var mBadgeBorder = ApplyPanelVisual(mBadge, sprites, UiThemePalette.BeforeHighlightBorder, highlightBorders, raycast: false);
            var mLabel = EnsureTmpChild(mBadge, "UI04_ShortcutText", "M", font, 17, UiThemePalette.TextPrimary, TextAlignmentOptions.Center);
            Stretch(mLabel.rectTransform, 0, 0);
            mBadgeBorder.transform.SetAsLastSibling();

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

            var legacyOverlayButton = overlayRect.GetComponent<UnityEngine.UI.Button>();
            if (legacyOverlayButton != null) Object.DestroyImmediate(legacyOverlayButton);

            var dimImage = overlayRect.GetComponent<UnityEngine.UI.Image>();
            if (dimImage == null) dimImage = Undo.AddComponent<UnityEngine.UI.Image>(overlayRect.gameObject);
            dimImage.sprite = null;
            dimImage.color = UiThemePalette.OverlayDim;
            dimImage.raycastTarget = true;

            var overlayCg = overlayRect.GetComponent<CanvasGroup>();
            if (overlayCg == null) overlayCg = Undo.AddComponent<CanvasGroup>(overlayRect.gameObject);

            var backdrop = overlayRect.GetComponent<MemoryOverlayBackdrop>();
            if (backdrop == null) backdrop = Undo.AddComponent<MemoryOverlayBackdrop>(overlayRect.gameObject);

            var cardRect = FindChildByName(overlayRect, "UI04_MemoryJournal");
            if (cardRect == null)
            {
                cardRect = MakeRect("UI04_MemoryJournal", overlayRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800, 590));
                Undo.RegisterCreatedObjectUndo(cardRect.gameObject, "Criar UI04_MemoryJournal");
            }
            var cardBorder = ApplyPanelVisual(cardRect, sprites, UiThemePalette.BeforePanelBorder, panelBorders, raycast: true);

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
            var closeBtn = ApplyUi09ButtonVisual(closeRect, sprites);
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
                var slotBorder = ApplyPanelVisual(slotRect, sprites, UiThemePalette.BeforeHighlightBorder, highlightBorders, raycast: false);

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

                slotBorder.transform.SetAsLastSibling();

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

            cardBorder.transform.SetAsLastSibling();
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
            so.FindProperty("interlude").objectReferenceValue = interlude;
            so.FindProperty("fader").objectReferenceValue = fader;
            so.FindProperty("cancelAction").objectReferenceValue = cancelAction;
            so.FindProperty("overlayRoot").objectReferenceValue = overlayRect.gameObject;
            so.FindProperty("overlayCanvasGroup").objectReferenceValue = overlayCg;
            so.FindProperty("journalCardRect").objectReferenceValue = cardRect;
            so.FindProperty("counterButton").objectReferenceValue = counterBtn;
            so.FindProperty("closeButton").objectReferenceValue = closeBtn;
            so.FindProperty("backdropButton").objectReferenceValue = null;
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

            Undo.RecordObject(backdrop, "Configurar MemoryOverlayBackdrop");
            backdrop.Configure(journal);
            EditorUtility.SetDirty(backdrop);

            return journal;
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
                badge = MakeRect("UI04_KeyBadge", promptRect, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(36, 36));
                Undo.RegisterCreatedObjectUndo(badge.gameObject, "Criar UI04_KeyBadge");
            }

            var le = badge.GetComponent<LayoutElement>();
            if (le == null) le = Undo.AddComponent<LayoutElement>(badge.gameObject);
            le.minWidth = 36;
            le.minHeight = 36;
            le.preferredWidth = 36;
            le.preferredHeight = 36;

            var badgeBorder = ApplyPanelVisual(badge, sprites, UiThemePalette.BeforeHighlightBorder, highlightBorders, raycast: false);
            var keyText = EnsureTmpChild(badge, "UI04_KeyLabel", "E", font, 20, UiThemePalette.BeforeAccent, TextAlignmentOptions.Center);
            Stretch(keyText.rectTransform, 0, 0);
            badgeBorder.transform.SetAsLastSibling();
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
            var portraitBorder = ApplyPanelVisual(container, sprites, UiThemePalette.BeforePanelBorder, panelBorders, raycast: false);

            var imgRect = FindChildByName(container, "PortraitImage");
            if (imgRect == null)
            {
                imgRect = MakeRect("PortraitImage", container, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                Stretch(imgRect, 12, 12);
                Undo.RegisterCreatedObjectUndo(imgRect.gameObject, "Criar PortraitImage");
            }
            var img = imgRect.GetComponent<UnityEngine.UI.Image>();
            if (img == null) img = Undo.AddComponent<UnityEngine.UI.Image>(imgRect.gameObject);
            img.preserveAspect = true;
            img.raycastTarget = false;
            portraitBorder.transform.SetAsLastSibling();
            container.gameObject.SetActive(img.sprite != null);
            return (container.gameObject, img);
        }

        private static UnityEngine.UI.Image ApplyPanelVisual(
            RectTransform target,
            UiSprites sprites,
            Color borderColor,
            List<Graphic> borderRegistry,
            bool raycast)
        {
            var legacyOutline = target.GetComponent<Outline>();
            if (legacyOutline != null) Object.DestroyImmediate(legacyOutline);

            var fill = target.GetComponent<UnityEngine.UI.Image>();
            if (fill == null) fill = Undo.AddComponent<UnityEngine.UI.Image>(target.gameObject);
            Undo.RecordObject(fill, "Aplicar UI_Panel pixel-art");
            fill.sprite = sprites.panel;
            fill.type = UnityEngine.UI.Image.Type.Sliced;
            fill.pixelsPerUnitMultiplier = Ui09PixelScale;
            fill.color = Color.white;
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
            Undo.RecordObject(borderImg, "Aplicar UC_PixelBorder reativa");
            borderImg.sprite = sprites.pixelBorder;
            borderImg.type = UnityEngine.UI.Image.Type.Sliced;
            borderImg.pixelsPerUnitMultiplier = Ui09PixelScale;
            borderImg.color = borderColor;
            borderImg.raycastTarget = false;

            if (borderRegistry != null && !borderRegistry.Contains(borderImg))
                borderRegistry.Add(borderImg);

            return borderImg;
        }

        private static UnityEngine.UI.Button ApplyUi09ButtonVisual(RectTransform target, UiSprites sprites)
        {
            var oldBorder = FindChildByName(target, "UI04_Border");
            if (oldBorder != null) Object.DestroyImmediate(oldBorder.gameObject);

            var legacyOutline = target.GetComponent<Outline>();
            if (legacyOutline != null) Object.DestroyImmediate(legacyOutline);

            var image = target.GetComponent<UnityEngine.UI.Image>();
            if (image == null) image = Undo.AddComponent<UnityEngine.UI.Image>(target.gameObject);
            Undo.RecordObject(image, "Aplicar UI_Button pixel-art");
            image.sprite = sprites.button;
            image.type = UnityEngine.UI.Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = Ui09PixelScale;
            image.color = Color.white;
            image.raycastTarget = true;

            var button = target.GetComponent<UnityEngine.UI.Button>();
            if (button == null) button = Undo.AddComponent<UnityEngine.UI.Button>(target.gameObject);
            Undo.RecordObject(button, "Configurar cores UI_Button");
            button.targetGraphic = image;
            button.transition = Selectable.Transition.ColorTint;
            var colors = button.colors;
            colors.normalColor = Ui09ButtonNormal;
            colors.highlightedColor = Ui09ButtonGold;
            colors.selectedColor = Ui09ButtonGold;
            colors.pressedColor = Ui09ButtonPressed;
            colors.disabledColor = new Color(0.4f, 0.4f, 0.45f, 0.6f);
            button.colors = colors;
            return button;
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

        private static bool IsAuxiliaryCanvas(Canvas canvas)
        {
            if (canvas == null) return true;
            var n = canvas.gameObject.name;
            return n == "PauseCanvas" || n == "VideoCanvas" || n == "FadeCanvas";
        }

        private static Canvas ResolveMainCanvas(Scene scene, params Component[] hints)
        {
            foreach (var hint in hints)
            {
                if (hint == null) continue;
                var canvas = hint.GetComponentInParent<Canvas>(true);
                if (canvas != null && !IsAuxiliaryCanvas(canvas)) return canvas;
            }
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var canvas in root.GetComponentsInChildren<Canvas>(true))
                    if (!IsAuxiliaryCanvas(canvas)) return canvas;
            }
            return null;
        }

        private static MemoryData ResolveAreaMemory(string sceneName, InvestigationHudView hudView)
        {
            if (sceneName.IndexOf("Cafeteria", StringComparison.OrdinalIgnoreCase) >= 0)
                return AssetDatabase.LoadAssetAtPath<MemoryData>(MusicMemoryPath);
            if (sceneName.IndexOf("Tower", StringComparison.OrdinalIgnoreCase) >= 0)
                return AssetDatabase.LoadAssetAtPath<MemoryData>(TowerMemoryPath);
            var fromHud = GetObjectField<MemoryData>(hudView, "memory");
            if (fromHud != null) return fromHud;
            return AssetDatabase.LoadAssetAtPath<MemoryData>(FriendshipMemoryPath);
        }

        private static void HideLegacyTopLeftPanels(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var canvas in root.GetComponentsInChildren<Canvas>(true))
                {
                    if (IsAuxiliaryCanvas(canvas)) continue;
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
                    showChecklistObjectiveLine = true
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

        // 16x16 pixel-art reactive frame matching UI_Panel's exact geometry (2px frame + 4 corner 5x5 diamonds,
        // 1px top highlight, transparent 1px outer outline & 10x10 interior so UI_Panel's dark body & outline show through).
        private static Sprite CreatePixelFrameBorderSprite(string assetPath)
        {
            const int size = 16;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var clear = new Color32(0, 0, 0, 0);
            var frameTone = new Color32(232, 232, 240, 255);
            var bright = new Color32(255, 255, 255, 255);

            for (var y = 0; y < size; y++)
                for (var x = 0; x < size; x++)
                    tex.SetPixel(x, y, clear);

            // 2px frame inside the 1px outer outline (x,y in 1..14)
            for (var y = 1; y <= 14; y++)
            {
                for (var x = 1; x <= 14; x++)
                {
                    if (x <= 2 || x >= 13 || y <= 2 || y >= 13)
                        tex.SetPixel(x, y, frameTone);
                }
            }

            // 1px inner top highlight (Unity bottom-up y=12 corresponds to PNG top-down y=3)
            for (var x = 3; x <= 12; x++)
                tex.SetPixel(x, 12, bright);

            // 4 corner diamond ornaments (exact match to AgentScripts/generate_ui_sprites.py)
            foreach (var (cx, cy) in new[] { (0, 0), (11, 0), (0, 11), (11, 11) })
            {
                tex.SetPixel(cx + 2, cy + 1, bright);
                tex.SetPixel(cx + 1, cy + 2, bright);
                tex.SetPixel(cx + 2, cy + 2, bright);
                tex.SetPixel(cx + 3, cy + 2, bright);
                tex.SetPixel(cx + 2, cy + 3, bright);
            }

            tex.Apply();
            return WriteAndImportSprite(assetPath, tex, new Vector4(5, 5, 5, 5), FilterMode.Point, 100f);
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
            return WriteAndImportSprite(assetPath, tex, Vector4.zero, FilterMode.Point, 32f);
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
                    var dist = Mathf.Pow(nx, 0.65f) + Mathf.Pow(ny, 0.65f);
                    var alpha = Mathf.Clamp01((1f - dist) * 6f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            return WriteAndImportSprite(assetPath, tex, Vector4.zero, FilterMode.Point, 32f);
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
                    var ny = (y - 6f) / 18f;
                    var halfWidth = ny * 11f;
                    var insideY = ny >= 0f && ny <= 1f;
                    var edgeDist = halfWidth - Mathf.Abs(x - center);
                    var alpha = insideY ? Mathf.Clamp01(edgeDist + 0.5f) : 0f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            return WriteAndImportSprite(assetPath, tex, Vector4.zero, FilterMode.Point, 32f);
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
    }
}
