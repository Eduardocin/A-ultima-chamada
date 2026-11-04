using System;
using System.Linq;
using UltimaChamada.Audio;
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
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Editor authoring only (UI03): audio, music and pause wiring in PracaTeste. Idempotent: it deletes and
// recreates the objects it owns, so it can run again after the plaza map changes (PR #8).
// Run after Ui02Setup.ConfigureScenes. Batch: copy to Assets/Editor/_AgentTemp/, run
//   Unity -batchmode -projectPath . -executeMethod Ui03Setup.ConfigureScene -quit
// then delete Assets/Editor/_AgentTemp. Audio files come from AgentScripts/generate_placeholder_sfx.py.
public static class Ui03Setup
{
    private const string Plaza = "Assets/Scenes/PracaTeste.unity";
    private const string Audio = "Assets/Audio/";
    private static readonly Color Lilac = new Color32(0x6D, 0x5F, 0x8A, 0xFF);
    private static readonly Color Gold = new Color32(0xE0, 0xB4, 0x5A, 0xFF);

    public static void ConfigureScene()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        var scene = EditorSceneManager.OpenScene(Plaza, OpenSceneMode.Single);
        ConfigureLoopImport();
        foreach (var name in new[] { "AudioManager", "PlazaAudio", "PauseCanvas" })
        {
            var old = GameObject.Find(name);
            if (old != null) Object.DestroyImmediate(old);
        }

        var reader = One<PlayerInputReader>();
        var router = One<FoundationInputRouter>();
        var interaction = One<PlayerInteraction>();
        var body = interaction.GetComponent<Rigidbody2D>();
        var dialogue = One<DialogueController>();
        var state = One<InvestigationState>();
        var gate = One<MemoryGate>();
        var memory = (MemoryData)new SerializedObject(gate).FindProperty("memory").objectReferenceValue;
        if (body == null || memory == null) throw new InvalidOperationException("Player body or gate memory missing.");

        // UI03-AUDIO: one manager with two music sources, ambience and effects.
        var managerObject = new GameObject("AudioManager");
        managerObject.SetActive(false);
        var manager = managerObject.AddComponent<AudioManager>();
        manager.Configure(Source(managerObject, "MusicA"), Source(managerObject, "MusicB"),
            Source(managerObject, "AmbienceA"), Source(managerObject, "AmbienceB"), Source(managerObject, "Sfx"));
        manager.AmbienceVolume = 0.35f; // UI03-SILENCE: the wind carries the plaza alone
        EditorUtility.SetDirty(manager);
        managerObject.SetActive(true);

        // UI02's investigation sounds now go through the effects channel.
        var investigationSfx = One<InvestigationSfx>();
        var sfxSettings = new SerializedObject(investigationSfx);
        var ownSource = sfxSettings.FindProperty("source").objectReferenceValue as AudioSource;
        sfxSettings.FindProperty("source").objectReferenceValue = manager.SfxSource;
        // UI03-ALIGN: the recovery is announced by a bell ("quando o sino tocar").
        sfxSettings.FindProperty("memoryRecoveredClip").objectReferenceValue = Clip("SFX/SFX_bell_toll");
        sfxSettings.ApplyModifiedPropertiesWithoutUndo();
        if (ownSource != null && ownSource != manager.SfxSource) Object.DestroyImmediate(ownSource);

        // UI03-MUSIC and UI03-SFX.
        var plazaAudio = new GameObject("PlazaAudio");
        plazaAudio.SetActive(false);
        var music = plazaAudio.AddComponent<PlazaMusic>();
        // UI03-SILENCE: no base track, so the music only enters with the memory.
        music.Configure(state, memory, manager, null, Clip("Music/MUS_plaza_recovered"),
            Clip("Ambience/AMB_plaza"), Clip("Ambience/AMB_plaza_recovered"), 4f);
        var steps = plazaAudio.AddComponent<FootstepSfx>();
        steps.Configure(body, manager, new[] { Clip("SFX/SFX_step_1"), Clip("SFX/SFX_step_2") });
        var click = plazaAudio.AddComponent<InteractionSfx>();
        click.Configure(ReaderAction(reader, "interactAction"), interaction, manager, Clip("SFX/SFX_interact"));
        var creak = plazaAudio.AddComponent<GateSfx>();
        creak.Configure(gate, manager, Clip("SFX/SFX_gate_open"));
        foreach (var component in new Object[] { music, steps, click, creak }) EditorUtility.SetDirty(component);
        plazaAudio.SetActive(true);

        // UI03-PAUSE: the plaza had no EventSystem, so buttons would never receive input.
        // AddComponent in the Editor runs Reset(), which references the package's default UI actions;
        // AssignDefaultActions() would instead embed a copy of them in the scene.
        var ownEventSystem = GameObject.Find("EventSystem");
        if (ownEventSystem != null && ownEventSystem.GetComponent<InputSystemUIInputModule>() != null)
            Object.DestroyImmediate(ownEventSystem);
        if (Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include).Length == 0)
        {
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem));
            var module = eventSystem.AddComponent<InputSystemUIInputModule>();
            if (module.actionsAsset == null) throw new InvalidOperationException("UI input module has no actions.");
        }
        BuildPauseMenu(ReaderAction(reader, "cancelAction"), dialogue, router, interaction, manager);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("UI03 scene configured.");
    }

    // Music and ambience loops are preloaded, unnormalized PCM: no decode hitch when the recovered pair
    // first plays, and each pair keeps the sample-identical base the in-place crossfade relies on.
    private static void ConfigureLoopImport()
    {
        foreach (var name in new[] { "Music/MUS_plaza_base", "Music/MUS_plaza_recovered",
                     "Ambience/AMB_plaza", "Ambience/AMB_plaza_recovered" })
        {
            var importer = (AudioImporter)AssetImporter.GetAtPath(Audio + name + ".wav");
            var settings = importer.defaultSampleSettings;
            settings.compressionFormat = AudioCompressionFormat.PCM;
            settings.loadType = AudioClipLoadType.DecompressOnLoad;
            settings.preloadAudioData = true;
            importer.defaultSampleSettings = settings;
            // Peak normalization would scale each file differently and break the shared base.
            var serialized = new SerializedObject(importer);
            var normalize = serialized.FindProperty("m_Normalize");
            if (normalize == null) throw new InvalidOperationException("AudioImporter has no m_Normalize.");
            normalize.boolValue = false;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            importer.SaveAndReimport();
        }
    }

    private static void BuildPauseMenu(InputActionReference cancel, DialogueController dialogue,
        FoundationInputRouter router, PlayerInteraction interaction, AudioManager manager)
    {
        var font = Object.FindObjectsByType<TMPro.TMP_Text>(FindObjectsInactive.Include)
            .Select(t => t.font).FirstOrDefault(f => f != null) ?? TMPro.TMP_Settings.defaultFontAsset;
        var canvasObject = new GameObject("PauseCanvas", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
        canvasObject.SetActive(false);
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100; // above dialogue, prompt and memory card
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        var panel = Rect("Panel", canvasObject.transform, Vector2.zero);
        var panelRect = (RectTransform)panel.transform;
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;
        panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f);

        var box = Rect("Box", panel.transform, new Vector2(520f, 380f));
        box.AddComponent<Image>().color = new Color32(0x1E, 0x1A, 0x2B, 0xF2);
        box.AddComponent<Outline>().effectColor = Lilac;
        Label(box.transform, "Title", "Pausado", font, 56f, new Vector2(0f, 110f), new Vector2(460f, 80f), Gold);
        var resume = MenuButton(box.transform, "Continue", "Continuar", font, new Vector2(0f, 0f));
        var quit = MenuButton(box.transform, "Quit", "Sair", font, new Vector2(0f, -110f));
        var nav = resume.navigation;
        nav.mode = Navigation.Mode.Vertical;
        resume.navigation = nav;
        quit.navigation = nav;

        var menu = canvasObject.AddComponent<PauseMenu>();
        menu.Configure(cancel, dialogue, new Behaviour[] { router, interaction }, manager, panel, resume, quit);
        EditorUtility.SetDirty(menu);
        panel.SetActive(false);
        canvasObject.SetActive(true);
    }

    private static Button MenuButton(Transform parent, string name, string text, TMPro.TMP_FontAsset font, Vector2 position)
    {
        var buttonObject = Rect(name, parent, new Vector2(320f, 80f));
        ((RectTransform)buttonObject.transform).anchoredPosition = position;
        var image = buttonObject.AddComponent<Image>();
        image.color = Color.white;
        var button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.normalColor = Lilac;
        colors.highlightedColor = Gold;
        colors.selectedColor = Gold;
        colors.pressedColor = new Color32(0xB8, 0x8F, 0x40, 0xFF);
        button.colors = colors;
        Label(buttonObject.transform, "Label", text, font, 36f, Vector2.zero, new Vector2(300f, 70f), Color.white);
        return button;
    }

    private static void Label(Transform parent, string name, string text, TMPro.TMP_FontAsset font, float size,
        Vector2 position, Vector2 box, Color color)
    {
        var labelObject = Rect(name, parent, box);
        ((RectTransform)labelObject.transform).anchoredPosition = position;
        var label = labelObject.AddComponent<TMPro.TextMeshProUGUI>();
        label.font = font;
        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.alignment = TMPro.TextAlignmentOptions.Center;
        label.raycastTarget = false;
    }

    private static GameObject Rect(string name, Transform parent, Vector2 size)
    {
        var rectObject = new GameObject(name, typeof(RectTransform));
        rectObject.transform.SetParent(parent, false);
        ((RectTransform)rectObject.transform).sizeDelta = size;
        return rectObject;
    }

    private static AudioSource Source(GameObject parent, string name)
    {
        var child = new GameObject(name);
        child.transform.SetParent(parent.transform, false);
        return child.AddComponent<AudioSource>();
    }

    private static InputActionReference ReaderAction(PlayerInputReader reader, string field)
    {
        var reference = new SerializedObject(reader).FindProperty(field).objectReferenceValue as InputActionReference;
        if (reference == null) throw new InvalidOperationException("Reader has no " + field);
        return reference;
    }

    private static T One<T>() where T : Object
    {
        var found = Object.FindObjectsByType<T>(FindObjectsInactive.Include);
        if (found.Length != 1) throw new InvalidOperationException($"Expected one {typeof(T).Name}, found {found.Length}.");
        return found[0];
    }

    private static AudioClip Clip(string path)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Audio + path + ".wav");
        if (clip == null) throw new InvalidOperationException("Missing clip " + path);
        return clip;
    }
}
