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
using UnityEngine.Video;
using Object = UnityEngine.Object;

// Editor authoring only (UI04): the plaza audio and pause of UI03 for any plaza scene, plus the main flow
// (title, videos, fade, exit) for the V2 plaza. UI05-SETUP: the same wiring for Eduardo's Cafeteria
// (ConfigureCafeteria), once that scene and Iasmin's Memory_music exist, and UI06-SETUP the same for the
// Tower (ConfigureTower). Idempotent: it deletes and recreates the objects it owns.
// Batch: copy this file and Ui03Setup.cs to Assets/Editor/_AgentTemp/, run
//   Unity -batchmode -projectPath . -executeMethod Ui04Setup.ConfigureAll -quit
// then delete Assets/Editor/_AgentTemp. Audio from generate_placeholder_sfx.py, video from
// generate_placeholder_videos.sh. Builds: Ui02Setup.ConfigureBuild / BuildMac / BuildWindows.
public static class Ui04Setup
{
    public const string PracaTeste = "Assets/Scenes/PracaTeste.unity";
    public const string V2 = "Assets/Scenes/PlazaTerrainV2Prototype.unity";
    public const string Title = "Assets/Scenes/Title.unity";
    public const string Coming = "Assets/Scenes/CafeteriaEmBreve.unity";
    public const string TitleName = "Title";
    public const string V2Name = "PlazaTerrainV2Prototype";
    public const string ComingName = "CafeteriaEmBreve";
    public const string Ending = "Assets/Scenes/Ending.unity";
    public const string EndingName = "Ending";
    // UI04-EXIT: the gate leads here once a scene with this name is in the build (Eduardo, S4).
    public const string CafeteriaName = "Cafeteria";
    public const string Cafeteria = "Assets/Scenes/Cafeteria.unity";
    public const string FriendshipId = "friendship";
    public const string MusicId = "music";
    // UI06: the Tower scene name comes from Eduardo (S5-ED-01) and the final memory id from Iasmin (S5-IA-01).
    public const string Tower = "Assets/Scenes/Tower.unity";
    // The final memory as Iasmin/Eduardo authored it in the Tower (PR #22); was "final" in the UI06 draft.
    public const string FinalId = "memory_tower";

    private const string Audio = "Assets/Audio/";
    private const string Video = "Assets/Video/";
    private const string PlayerPrefab = "Assets/Prefabs/Player/PlazaPlayer.prefab";
    private static readonly Color Lilac = new Color32(0x6D, 0x5F, 0x8A, 0xFF);
    private static readonly Color Gold = new Color32(0xE0, 0xB4, 0x5A, 0xFF);
    private static readonly Color Night = new Color32(0x12, 0x10, 0x1A, 0xFF);
    private static readonly string[] Owned =
        { "AudioManager", "PlazaAudio", "PauseCanvas", "VideoCanvas", "FadeCanvas", "MemoryFlow" };
    // The scene exits (the plaza GateExit and the Cafeteria's return door) belong to S4-FE (Door prefab, arrival
    // points, travel state). This setup creates the plaza exit only when there is none, and rebinds every exit to the
    // fader it recreates, so running it again never breaks a door (UI04-EXIT after PR #16).

    // What the area plays: no base track, so each area starts with its ambience alone (UI03-SILENCE,
    // UI05 decision 6) and its music enters with the memory.
    private sealed class AreaSound
    {
        public string RecoveredMusic, Ambience, RecoveredAmbience;
    }

    private static readonly AreaSound PlazaSound = new AreaSound
        { RecoveredMusic = "Music/MUS_plaza_recovered", Ambience = "Ambience/AMB_plaza", RecoveredAmbience = "Ambience/AMB_plaza_recovered" };
    // UI05-MUSIC (S4-MA-02): the gramophone is the Cafeteria's recovered music, on the same PlazaMusic.
    private static readonly AreaSound CafeSound = new AreaSound
        { RecoveredMusic = "Music/MUS_cafe_gramophone", Ambience = "Ambience/AMB_cafe", RecoveredAmbience = "Ambience/AMB_cafe_recovered" };
    // UI06-TOWER (S5-MA-02): the final theme enters with the last memory; the wind gains the city below.
    private static readonly AreaSound TowerSound = new AreaSound
        { RecoveredMusic = "Music/MUS_final", Ambience = "Ambience/AMB_tower", RecoveredAmbience = "Ambience/AMB_tower_recovered" };

    private sealed class Plaza
    {
        public PlayerInputReader Reader;
        public FoundationInputRouter Router;
        public PlayerInteraction Interaction;
        public DialogueController Dialogue;
        public InvestigationState State;
        public MemoryGate Gate;
        public MemoryData Memory;
        public AudioManager Manager;
        public PlazaMusic Music;
        public GateSfx Creak;
        public InvestigationSfx InvestigationSfx;
        public PauseMenu Pause;
        public SceneFader Fader;
        public VideoInterlude Interlude;
        public Behaviour[] Input => new Behaviour[] { Router, Interaction };
    }

    public static void ConfigureAll()
    {
        ConfigurePracaTeste();
        ConfigureV2();
        CreateTitle();
        CreateComingSoon();
        CreateEnding();
    }

    // UI03 in PracaTeste: audio and pause only, the reward right on the recovery.
    public static void ConfigurePracaTeste()
    {
        var scene = Open(PracaTeste);
        ConfigurePlaza(PlazaSound);
        Save(scene);
    }

    // UI04-AUDIO + UI04-VIDEO/FADE/EXIT in the V2 plaza.
    public static void ConfigureV2() => ConfigureV2(V2, V2);

    public static void ConfigureV2(string scenePath, string savePath)
    {
        var scene = Open(scenePath);
        var plaza = ConfigurePlaza(PlazaSound);
        ConfigureFlow(plaza, VideoClip("VID_memory_friendship"));
        EnsureExitPastGate("GateExit", plaza.Gate, plaza.Fader, plaza.State, CafeteriaName, ComingName, "from_plaza");
        WireDoorSounds(plaza.Manager);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, savePath);
        Debug.Log("UI04 configured " + savePath);
    }

    // UI05-SETUP / UI06-SETUP: a later area gets the plaza wiring with its own sounds, the flow (fade, optional
    // memory video, pause back to the title) and the HUD listing every memory so far. Everything it needs is
    // checked before anything is created, so a missing piece fails with a clear error and nothing is saved.
    public static void ConfigureCafeteria() => ConfigureCafeteria(Cafeteria, Cafeteria);

    public static void ConfigureCafeteria(string scenePath, string savePath) => ConfigureArea(CafeArea, scenePath, savePath);

    public static void ConfigureTower() => ConfigureTower(Tower, Tower);

    public static void ConfigureTower(string scenePath, string savePath) => ConfigureArea(TowerArea, scenePath, savePath);

    // UI12-END: only the Tower's objective texts (the HUD's memory lines and Eduardo's objective banner), leaving the
    // rest of the scene (rebuilt by PR #25) untouched. ConfigureTower recreates the fader, the video and the memory flow.
    public const string TowerBannerRecovered = "Examine o sino.";

    public static void UpdateTowerHud()
    {
        var scene = Open(Tower);
        var memories = TowerArea.Hud.Select(line => MemoryById(line.Id)).ToArray();
        ConfigureHud(One<InvestigationState>(), TowerArea.Hud, memories);
        var banner = new SerializedObject(One<ObjectiveBannerView>());
        banner.FindProperty("recoveredObjective").stringValue = TowerBannerRecovered;
        banner.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(banner.targetObject);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("UI12 updated the Tower HUD lines.");
    }

    // UI14-WIRE: Theo's Música and final videos arrived after the areas were configured. Only the video of each
    // MemoryPresentation changes; ConfigureArea would recreate the fader and the flow (and break the Tower bell).
    public static void UpdateMemoryVideos()
    {
        foreach (var (path, area) in new[] { (Cafeteria, CafeArea), (Tower, TowerArea) })
        {
            var scene = Open(path);
            var presentation = One<MemoryPresentation>();
            var settings = new SerializedObject(presentation);
            var memory = (MemoryData)settings.FindProperty("memory").objectReferenceValue;
            if (memory == null || memory.Id != area.MemoryId)
                throw new InvalidOperationException($"UI14: {path} presents '{memory?.Id}', expected '{area.MemoryId}'.");
            settings.FindProperty("video").objectReferenceValue = VideoClip(area.Video);
            settings.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(presentation);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"UI14 {area.Name} now presents its memory with {area.Video}.");
        }
    }

    // One HUD entry: the memory by id, plus its own objective phrases (UI05-OBJ); null keeps the defaults.
    private sealed class HudLine
    {
        public string Id, Explore, Ready, Recovered;
    }

    private sealed class Area
    {
        public string Name, Owner, MemoryId, Video;
        public AreaSound Sound;
        public HudLine[] Hud;
    }

    private static readonly HudLine FriendshipLine = new HudLine { Id = FriendshipId };
    private static readonly HudLine MusicLine = new HudLine
    {
        Id = MusicId, Explore = "Objetivo: investigue a cafeteria.", Ready = "Objetivo: mostre as pistas à Dona Marta.",
        Recovered = "Objetivo: siga o caminho até a Torre."
    };
    // UI06 decision 6: the ready phrase waits for Theo's revelation (S5-TH-02); the game ends after the recovery.
    // UI06 decision 6, now that the owner is known (Helena, PR #22). UI12-END: since PR #25 the bell ends the game
    // (S06-ENDING-ALTAR) and the door leads back to the plaza.
    private static readonly HudLine FinalLine = new HudLine
    {
        Id = FinalId, Explore = "Objetivo: suba até o alto da Torre.", Ready = "Objetivo: mostre as pistas à Helena.",
        Recovered = "Objetivo: examine o sino."
    };

    private static readonly Area CafeArea = new Area
    {
        Name = "Cafeteria", Owner = "S4-ED-01", MemoryId = MusicId, Video = "VID_memory_music", Sound = CafeSound,
        Hud = new[] { FriendshipLine, MusicLine }
    };
    private static readonly Area TowerArea = new Area
    {
        Name = "Torre", Owner = "S5-ED-01", MemoryId = FinalId, Video = "VID_memory_final", Sound = TowerSound,
        Hud = new[] { FriendshipLine, MusicLine, FinalLine }
    };

    private static void ConfigureArea(Area area, string scenePath, string savePath)
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null)
            throw new InvalidOperationException($"UI05: scene not found: {scenePath}. The {area.Name} comes from {area.Owner}.");
        // Look the memories up only after opening: opening a scene unloads unreferenced assets, and an unloaded
        // memory compares equal to null, which would silently fall back to the gate's memory.
        var scene = Open(scenePath);
        var memories = area.Hud.Select(line => MemoryById(line.Id)).ToArray();
        var memory = MemoryById(area.MemoryId);
        var states = Object.FindObjectsByType<InvestigationState>(FindObjectsInactive.Include).Length;
        var huds = Object.FindObjectsByType<InvestigationHudView>(FindObjectsInactive.Include).Length;
        if (states != 1 || huds != 1)
            throw new InvalidOperationException($"UI05: {scenePath} needs one InvestigationState and one InvestigationHudView (found {states} and {huds}).");

        var plaza = ConfigurePlaza(area.Sound, memory);
        // UI05 decision 7 / UI06: the memory video is optional; without one the reward comes when the dialogue closes.
        var video = AssetDatabase.LoadAssetAtPath<VideoClip>(Video + area.Video + ".webm");
        ConfigureFlow(plaza, video);
        WireDoorSounds(plaza.Manager);
        ConfigureHud(plaza.State, area.Hud, memories);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, savePath);
        Debug.Log($"UI05 configured {area.Name} at {savePath} (video: {(video != null ? video.name : "none")}).");
    }

    // UI05-HUD/OBJ: in game order, so each earlier memory collapses to one line once the state carries it.
    private static void ConfigureHud(InvestigationState state, HudLine[] lines, MemoryData[] memories)
    {
        var hud = One<InvestigationHudView>();
        var label = new SerializedObject(hud).FindProperty("label").objectReferenceValue as TMPro.TMP_Text;
        if (label == null) throw new InvalidOperationException("UI05: the HUD has no label.");
        hud.Configure(state, label, lines.Select((line, i) => new InvestigationHudView.Entry(memories[i],
            memories[i].RequiredClues.ToArray(), line.Explore, line.Recovered, line.Ready)).ToArray());
        EditorUtility.SetDirty(hud);
    }

    // UI04 flow in an area: fade, memory video, and the rewards waiting for it (decision 8, path A).
    private static void ConfigureFlow(Plaza plaza, VideoClip video)
    {
        plaza.Fader = CreateFader(plaza.Input, plaza.Manager);
        plaza.Interlude = CreateInterlude(plaza.Input, plaza.Manager, SkipActions(plaza.Reader));
        var flow = new GameObject("MemoryFlow");
        flow.SetActive(false);
        var presentation = flow.AddComponent<MemoryPresentation>();
        presentation.Configure(plaza.State, plaza.Memory, plaza.Dialogue, plaza.Interlude, video);
        EditorUtility.SetDirty(presentation);
        flow.SetActive(true);
        plaza.Music.WaitFor(presentation);
        if (plaza.Creak != null) plaza.Creak.WaitFor(presentation);
        plaza.InvestigationSfx.WaitFor(presentation);
        plaza.Pause.ConfigureFlow(plaza.Interlude, plaza.Fader, TitleName);
        foreach (var component in new Object[] { plaza.Music, plaza.Creak, plaza.InvestigationSfx, plaza.Pause })
            if (component != null) EditorUtility.SetDirty(component);
        RebindExits(plaza.Fader, plaza.State);
    }

    // S6-MA-03 (door): the door sound listens to every passage of the scene, from the owned PlazaAudio object, so
    // S4-FE's Door prefab instances get no overrides.
    private static void WireDoorSounds(AudioManager manager)
    {
        var exits = Object.FindObjectsByType<SceneExit>(FindObjectsInactive.Include);
        var host = GameObject.Find("PlazaAudio");
        if (host == null) throw new InvalidOperationException("PlazaAudio missing: run ConfigurePlaza first.");
        host.SetActive(false);
        var door = host.GetComponent<DoorSfx>();
        if (door == null) door = host.AddComponent<DoorSfx>(); // Unity objects: no ?? (fake null)
        door.Configure(exits, manager, Clip("SFX/SFX_door"));
        EditorUtility.SetDirty(door);
        host.SetActive(true);
        Debug.Log($"S6 door sound on {exits.Length} exit(s).");
    }

    // Every SceneExit keeps its target, gate and arrival; only the fader (recreated above) and a missing state change.
    // UI12-END: the Tower bell (SceneEndingInteractable, PR #25) also fades through that fader.
    private static void RebindExits(SceneFader fader, InvestigationState state)
    {
        foreach (var ending in Object.FindObjectsByType<SceneEndingInteractable>(FindObjectsInactive.Include))
        {
            var settings = new SerializedObject(ending);
            settings.FindProperty("fader").objectReferenceValue = fader;
            settings.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(ending);
        }
        foreach (var exit in Object.FindObjectsByType<SceneExit>(FindObjectsInactive.Include))
        {
            var settings = new SerializedObject(exit);
            settings.FindProperty("fader").objectReferenceValue = fader;
            var stateField = settings.FindProperty("state");
            if (stateField.objectReferenceValue == null) stateField.objectReferenceValue = state;
            settings.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.RecordPrefabInstancePropertyModifications(exit);
            EditorUtility.SetDirty(exit);
        }
    }

    private static MemoryData MemoryById(string id)
    {
        var matches = AssetDatabase.FindAssets("t:MemoryData")
            .Select(guid => AssetDatabase.LoadAssetAtPath<MemoryData>(AssetDatabase.GUIDToAssetPath(guid)))
            .Where(memory => memory != null && memory.Id == id).ToArray();
        if (matches.Length != 1)
            throw new InvalidOperationException($"UI05: expected one MemoryData with id '{id}', found {matches.Length}.");
        return matches[0];
    }

    // The plaza's own gate: the only one, or (since PR #22 added the Tower passage to the V2) the one the
    // plaza exit leads past.
    private static MemoryGate PlazaGate()
    {
        var gates = Object.FindObjectsByType<MemoryGate>(FindObjectsInactive.Include);
        if (gates.Length == 1) return gates[0];
        var exit = GameObject.Find("GateExit");
        var gate = exit != null && exit.GetComponent<SceneExit>() != null
            ? new SerializedObject(exit.GetComponent<SceneExit>()).FindProperty("gate").objectReferenceValue as MemoryGate
            : null;
        if (gate == null) throw new InvalidOperationException($"Expected one plaza MemoryGate or a GateExit naming it; found {gates.Length} gates.");
        return gate;
    }

    // memory: the area's memory; null takes it from the scene's plaza gate (PlazaGate). With a memory
    // given, the gate is optional (the Cafeteria's way to the Tower is S4-ED-04).
    private static Plaza ConfigurePlaza(AreaSound sound, MemoryData memory = null)
    {
        ConfigureLoopImport();
        foreach (var name in Owned)
        {
            var old = GameObject.Find(name);
            if (old != null) Object.DestroyImmediate(old);
        }

        var plaza = new Plaza
        {
            Reader = One<PlayerInputReader>(),
            Router = One<FoundationInputRouter>(),
            Interaction = One<PlayerInteraction>(),
            Dialogue = One<DialogueController>(),
            State = One<InvestigationState>(),
            Gate = memory == null ? PlazaGate()
                : Object.FindObjectsByType<MemoryGate>(FindObjectsInactive.Include).SingleOrDefault()
        };
        var body = plaza.Interaction.GetComponent<Rigidbody2D>();
        plaza.Memory = memory != null ? memory
            : (MemoryData)new SerializedObject(plaza.Gate).FindProperty("memory").objectReferenceValue;
        if (body == null || plaza.Memory == null) throw new InvalidOperationException("Player body or gate memory missing.");
        if (Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include).Length == 0)
            throw new InvalidOperationException("The plaza has no AudioListener.");

        // UI03-AUDIO: one manager with two music sources, two ambience sources and effects.
        var manager = CreateAudioManager(0.35f); // UI03-SILENCE: the wind carries the plaza alone
        plaza.Manager = manager;

        // UI02's investigation sounds go through the effects channel; the recovery is a bell (UI03-ALIGN).
        plaza.InvestigationSfx = InvestigationSounds(plaza.State, manager);

        // UI03-MUSIC and UI03-SFX. No base track, so the music only enters with the memory (UI03-SILENCE).
        var plazaAudio = new GameObject("PlazaAudio");
        plazaAudio.SetActive(false);
        plaza.Music = plazaAudio.AddComponent<PlazaMusic>();
        plaza.Music.Configure(plaza.State, plaza.Memory, manager, null, Clip(sound.RecoveredMusic),
            Clip(sound.Ambience), Clip(sound.RecoveredAmbience), 4f);
        var steps = plazaAudio.AddComponent<FootstepSfx>();
        steps.Configure(body, manager, new[] { Clip("SFX/SFX_step_1"), Clip("SFX/SFX_step_2") });
        var click = plazaAudio.AddComponent<InteractionSfx>();
        click.Configure(ReaderAction(plaza.Reader, "interactAction"), plaza.Interaction, manager, Clip("SFX/SFX_interact"));
        if (plaza.Gate != null)
        {
            plaza.Creak = plazaAudio.AddComponent<GateSfx>();
            plaza.Creak.Configure(plaza.Gate, manager, Clip("SFX/SFX_gate_open"));
            EditorUtility.SetDirty(plaza.Creak);
        }
        foreach (var component in new Object[] { plaza.Music, steps, click }) EditorUtility.SetDirty(component);
        plazaAudio.SetActive(true);

        EnsureEventSystem();
        plaza.Pause = BuildPauseMenu(ReaderAction(plaza.Reader, "cancelAction"), plaza.Dialogue, plaza.Input, manager);
        return plaza;
    }

    private static InvestigationSfx InvestigationSounds(InvestigationState state, AudioManager manager)
    {
        var sfx = Object.FindObjectsByType<InvestigationSfx>(FindObjectsInactive.Include).SingleOrDefault();
        if (sfx == null)
        {
            var host = new GameObject("InvestigationAudio");
            host.SetActive(false);
            sfx = host.AddComponent<InvestigationSfx>();
            sfx.Configure(state, manager.SfxSource, Clip("SFX/SFX_clue"), Clip("SFX/SFX_memory_found"), Clip("SFX/SFX_bell_toll"));
            host.SetActive(true);
        }
        var settings = new SerializedObject(sfx);
        var ownSource = settings.FindProperty("source").objectReferenceValue as AudioSource;
        settings.FindProperty("source").objectReferenceValue = manager.SfxSource;
        settings.FindProperty("memoryRecoveredClip").objectReferenceValue = Clip("SFX/SFX_bell_toll");
        settings.FindProperty("presentation").objectReferenceValue = null;
        settings.ApplyModifiedPropertiesWithoutUndo();
        if (ownSource != null && ownSource != manager.SfxSource) Object.DestroyImmediate(ownSource);
        EditorUtility.SetDirty(sfx);
        return sfx;
    }

    // UI04-EXIT: a trigger just past the gate's blocker, on the side away from the plaza (north in the V2).
    // UI04-EXIT / UI07: a trigger just past a gate's blocker, on the side away from the player (north of the plaza
    // gate, south of the Tower's entrance). Kept when it already exists (S4-FE's Door: RebindExits updates it).
    private static void EnsureExitPastGate(string name, MemoryGate gate, SceneFader fader, InvestigationState state,
        string target, string fallback, string arrival)
    {
        var existing = GameObject.Find(name);
        if (existing != null && existing.GetComponent<SceneExit>() != null) return;
        if (existing != null) Object.DestroyImmediate(existing);
        var blocker = new SerializedObject(gate).FindProperty("blocker").objectReferenceValue as BoxCollider2D;
        if (blocker == null) throw new InvalidOperationException("The gate blocker is not a BoxCollider2D.");
        var t = blocker.transform;
        var center = (Vector2)t.TransformPoint(blocker.offset);
        var size = Vector2.Scale(blocker.size, (Vector2)t.lossyScale);
        var player = One<PlayerMovement>().transform.position;
        var away = player.y < center.y ? Vector2.up : Vector2.down;
        const float depth = 1f; // deep enough that a walk past the gate cannot step over it
        var exit = new GameObject(name);
        exit.transform.position = center + away * (Mathf.Abs(size.y) + depth) * 0.5f;
        var trigger = exit.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(Mathf.Abs(size.x), depth);
        var sceneExit = exit.AddComponent<SceneExit>();
        sceneExit.Configure(gate, fader, target, fallback);
        var settings = new SerializedObject(sceneExit);
        settings.FindProperty("state").objectReferenceValue = state;
        settings.FindProperty("arrivalId").stringValue = arrival;
        settings.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(sceneExit);
        Debug.Log($"UI07 exit {name} -> {target} at {exit.transform.position} size {trigger.size} (blocker at {center}, player at {player}).");
    }

    // UI04-TITLE
    public static void CreateTitle()
    {
        var scene = NewScene();
        var canvas = CreateCanvas("TitleCanvas", 10);
        var background = Stretch("Background", canvas.transform);
        background.AddComponent<Image>().color = Night;
        var font = Font();
        Label(canvas.transform, "Title", "Última Chamada", font, 120f, new Vector2(0f, 220f), new Vector2(1400f, 160f), Gold);
        Label(canvas.transform, "Subtitle", "Aurora", font, 40f, new Vector2(0f, 120f), new Vector2(800f, 60f), Color.white);
        var play = MenuButton(canvas.transform, "Play", "Jogar", font, new Vector2(0f, -80f));
        var options = MenuButton(canvas.transform, "Options", "Opções", font, new Vector2(0f, -190f));
        var quit = MenuButton(canvas.transform, "Quit", "Sair", font, new Vector2(0f, -300f));
        Vertical(play, options, quit);

        // UI08-VOLUME: "Opções" opens the two volume sliders over the menu.
        var optionsPanel = Stretch("OptionsPanel", canvas.transform);
        optionsPanel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f);
        var optionsBox = Rect("Box", optionsPanel.transform, new Vector2(560f, 420f));
        ((RectTransform)optionsBox.transform).anchoredPosition = new Vector2(0f, -110f); // below the game title
        Ui09Setup.StylePanel(optionsBox.AddComponent<Image>()); // UI09: pixel-art frame
        Label(optionsBox.transform, "Title", "Opções", font, 56f, new Vector2(0f, 140f), new Vector2(460f, 80f), Gold);
        var titleMusic = VolumeRow(optionsBox.transform, "MusicVolume", "Música", font, new Vector2(0f, 40f), AudioPreferences.Channel.Music);
        var titleSounds = VolumeRow(optionsBox.transform, "SoundsVolume", "Sons", font, new Vector2(0f, -35f), AudioPreferences.Channel.Sounds);
        var back = MenuButton(optionsBox.transform, "Back", "Voltar", font, new Vector2(0f, -140f));
        Vertical(titleMusic, titleSounds, back);
        var optionsController = canvas.AddComponent<OptionsPanel>();
        optionsController.Configure(options, optionsPanel, titleMusic, back, new[] { play, options, quit });
        EditorUtility.SetDirty(optionsController);
        optionsPanel.SetActive(false);

        // UI08-MENU: the plaza base without its bells, fading in; the intro video and the fade lower it.
        var manager = CreateAudioManager(0f);
        var menuMusic = canvas.AddComponent<SceneMusic>();
        menuMusic.Configure(manager, Clip("Music/MUS_plaza_base"), 2f);
        EditorUtility.SetDirty(menuMusic);

        var fader = CreateFader(new Behaviour[0], manager);
        var interlude = CreateInterlude(new Behaviour[0], manager, SkipActions(PrefabReader()));
        var menu = canvas.AddComponent<TitleMenu>();
        menu.Configure(play, quit, interlude, VideoClip("VID_intro"), fader, V2Name);
        EditorUtility.SetDirty(menu);
        EditorSceneManager.SaveScene(scene, Title);
    }

    // UI07 (S5-MA-01): the ending; texts provisional until Theo (S5-TH-04). UI13, style B: the lit city of the
    // title screen (Eduardo, PR #25) darkened behind the credits, darkest across the middle where they pass.
    private const string UiArt = "Assets/Art/UI/";
    private const string EndingTextMaterial = UiArt + "UI_EndingText.mat";
    private static readonly Color CreditsLilac = new Color32(0xB9, 0xA8, 0xDA, 0xFF);
    private static readonly (string role, string name)[] Credits =
    {
        ("Gameplay", "Fernanda"), ("Narrativa", "Theo"), ("Mundo", "Eduardo"), ("Sistemas", "Iasmin"),
        ("UI, Áudio e Integração", "Marcos")
    };

    public static void CreateEnding()
    {
        var scene = NewScene();
        var manager = CreateAudioManager(0f);
        var canvas = CreateCanvas("EndingCanvas", 10);
        var city = Stretch("Background", canvas.transform).AddComponent<Image>();
        city.sprite = UiSprite("Generated/TitlePauseBackground.png");
        city.color = new Color(0.6f, 0.6f, 0.62f, 1f);
        city.raycastTarget = false;
        var fitter = city.gameObject.AddComponent<AspectRatioFitter>(); // covers any screen without stretching the art
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = city.sprite.rect.width / city.sprite.rect.height;
        var shade = Stretch("Shade", canvas.transform).AddComponent<Image>();
        shade.sprite = ShadeSprite();
        shade.raycastTarget = false;
        var font = Font();
        var shadow = ShadowMaterial(font);

        var closingLabel = Label(canvas.transform, "Closing", "", font, 56f, new Vector2(0f, 40f), new Vector2(1500f, 200f),
            Color.white);
        closingLabel.fontSharedMaterial = shadow;
        var closing = closingLabel.gameObject.AddComponent<CanvasGroup>();
        closing.alpha = 0f;

        var creditsLabel = Label(canvas.transform, "Credits", "", font, 40f, new Vector2(0f, -950f), new Vector2(1200f, 760f),
            Color.white);
        creditsLabel.alignment = TMPro.TextAlignmentOptions.Top;
        creditsLabel.fontSharedMaterial = shadow;
        // UI13-CREDITS: each person under their axis (lilac, small capitals); the gap under the title holds the diamonds.
        var gold = ColorUtility.ToHtmlStringRGB(Gold);
        var lilac = ColorUtility.ToHtmlStringRGB(CreditsLilac);
        var creditsText = $"<size=84><color=#{gold}>Última Chamada</color></size>\n<size=56> </size>\n" +
            string.Join("\n<size=14> </size>\n", Credits.Select(c =>
                $"<size=24><cspace=0.12em><color=#{lilac}>{c.role.ToUpperInvariant()}</color></cspace></size>\n{c.name}")) +
            $"\n<size=36> </size>\n<color=#{gold}>Obrigado por jogar</color>";
        var diamond = UiSprite("Generated/UC_IconDiamond.png");
        for (var i = 0; i < 3; i++)
        {
            var icon = Rect("Diamond" + i, creditsLabel.transform, new Vector2(24f, 24f));
            var rect = (RectTransform)icon.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2((i - 1) * 48f, -128f);
            var image = icon.AddComponent<Image>();
            image.sprite = diamond;
            image.raycastTarget = false;
        }

        var back = MenuButton(canvas.transform, "Back", "Voltar ao início", font, new Vector2(0f, -420f), 460f);
        var fader = CreateFader(new Behaviour[0], manager);
        var sceneButton = back.gameObject.AddComponent<SceneButton>();
        sceneButton.Configure(back, fader, TitleName);
        EditorUtility.SetDirty(sceneButton);

        var skip = SkipActions(PrefabReader());
        var interlude = CreateInterlude(new Behaviour[0], manager, skip);
        // UI07-AUDIO: Theo's ending video is optional.
        var video = AssetDatabase.LoadAssetAtPath<VideoClip>(Video + "VID_ending.webm");
        var screen = canvas.AddComponent<EndingScreen>();
        screen.Configure(manager, Clip(TowerSound.RecoveredMusic), interlude, video, closing, closingLabel,
            (RectTransform)creditsLabel.transform, creditsLabel, creditsText, back, skip);
        var rise = new SerializedObject(screen); // UI13: rise from below the screen to the top margin
        rise.FindProperty("creditsStartY").floatValue = -940f;
        rise.FindProperty("creditsEndY").floatValue = 90f;
        rise.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(screen);
        EditorSceneManager.SaveScene(scene, Ending);
        Debug.Log($"UI07 created {Ending} (video: {(video != null ? video.name : "none")}).");
    }

    private static Sprite UiSprite(string path)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(UiArt + path);
        if (sprite == null) throw new InvalidOperationException($"UI13: {UiArt + path} is not a sprite.");
        return sprite;
    }

    // UI13-BG: generate_ui_sprites.py writes it; stretched over the screen, so bilinear and clamped.
    private static Sprite ShadeSprite()
    {
        const string path = UiArt + "UI_EndingShade.png";
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) throw new InvalidOperationException($"UI13: missing {path}; run generate_ui_sprites.py.");
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.filterMode = FilterMode.Bilinear;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
        return UiSprite("UI_EndingShade.png");
    }

    // UI13-CREDITS: the font's own material with a soft dark underlay, so the text reads over any part of the city.
    private static Material ShadowMaterial(TMPro.TMP_FontAsset font)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(EndingTextMaterial);
        if (material == null)
        {
            material = new Material(font.material) { name = "UI_EndingText" };
            AssetDatabase.CreateAsset(material, EndingTextMaterial);
        }
        material.CopyPropertiesFromMaterial(font.material);
        material.EnableKeyword("UNDERLAY_ON");
        material.SetColor("_UnderlayColor", new Color(0.04f, 0.02f, 0.08f, 0.9f));
        material.SetFloat("_UnderlayOffsetX", 0.5f);
        material.SetFloat("_UnderlayOffsetY", -0.5f);
        material.SetFloat("_UnderlayDilate", 0.3f);
        material.SetFloat("_UnderlaySoftness", 0.4f);
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssets();
        return material;
    }

    // UI04-EXIT: stands in for the Cafeteria until it exists.
    public static void CreateComingSoon()
    {
        var scene = NewScene();
        var canvas = CreateCanvas("ComingSoonCanvas", 10);
        Stretch("Background", canvas.transform).AddComponent<Image>().color = Night;
        var font = Font();
        Label(canvas.transform, "Message", "A Cafeteria chega na próxima versão", font, 64f, new Vector2(0f, 120f),
            new Vector2(1600f, 100f), Gold);
        Label(canvas.transform, "Thanks", "Obrigado por jogar.", font, 36f, new Vector2(0f, 30f), new Vector2(1200f, 60f), Color.white);
        var back = MenuButton(canvas.transform, "Back", "Voltar ao início", font, new Vector2(0f, -140f), 460f);
        var fader = CreateFader(new Behaviour[0], null);
        var sceneButton = canvas.AddComponent<SceneButton>();
        sceneButton.Configure(back, fader, TitleName);
        EditorUtility.SetDirty(sceneButton);
        EditorSceneManager.SaveScene(scene, Coming);
    }

    private static UnityEngine.SceneManagement.Scene NewScene()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Night;
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        cameraObject.AddComponent<AudioListener>();
        EnsureEventSystem();
        return scene;
    }

    private static SceneFader CreateFader(Behaviour[] input, AudioManager manager)
    {
        var canvas = CreateCanvas("FadeCanvas", 300); // above the video and the pause
        var curtain = Stretch("Curtain", canvas.transform);
        var image = curtain.AddComponent<Image>();
        image.color = Color.black;
        image.raycastTarget = true;
        var group = curtain.AddComponent<CanvasGroup>();
        group.alpha = 1f;
        group.blocksRaycasts = false;
        var fader = canvas.AddComponent<SceneFader>();
        fader.Configure(group, 0.6f, input, manager);
        EditorUtility.SetDirty(fader);
        return fader;
    }

    private static VideoInterlude CreateInterlude(Behaviour[] input, AudioManager manager, InputActionReference[] skip)
    {
        var canvas = CreateCanvas("VideoCanvas", 200); // above the HUD and the pause
        var root = Stretch("Screen", canvas.transform);
        root.AddComponent<Image>().color = Color.black;
        var picture = Stretch("Picture", root.transform);
        var raw = picture.AddComponent<RawImage>();
        raw.raycastTarget = false;
        var fitter = picture.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        fitter.aspectRatio = 16f / 9f;
        var hint = Label(root.transform, "SkipHint", "Pular: E", Font(), 28f, Vector2.zero, new Vector2(260f, 50f),
            new Color(1f, 1f, 1f, 0.7f));
        var hintRect = (RectTransform)hint.transform;
        hintRect.anchorMin = hintRect.anchorMax = hintRect.pivot = new Vector2(1f, 0f);
        hintRect.anchoredPosition = new Vector2(-40f, 30f);
        hint.alignment = TMPro.TextAlignmentOptions.Right;
        var player = canvas.AddComponent<VideoPlayer>();
        player.playOnAwake = false;
        player.isLooping = false;
        player.renderMode = VideoRenderMode.RenderTexture;
        player.audioOutputMode = VideoAudioOutputMode.Direct;
        var interlude = canvas.AddComponent<VideoInterlude>();
        interlude.Configure(player, raw, root, skip, input, manager);
        EditorUtility.SetDirty(interlude);
        root.SetActive(false);
        return interlude;
    }

    // UI04 decision 5: E (Interact), Esc (Cancel) and Enter (UI Submit) skip a video.
    private static InputActionReference[] SkipActions(PlayerInputReader reader)
    {
        var module = Object.FindObjectsByType<InputSystemUIInputModule>(FindObjectsInactive.Include).Single();
        if (module.submit == null) throw new InvalidOperationException("UI input module has no submit action.");
        return new[] { ReaderAction(reader, "interactAction"), ReaderAction(reader, "cancelAction"), module.submit };
    }

    private static PlayerInputReader PrefabReader()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefab);
        var reader = prefab != null ? prefab.GetComponentInChildren<PlayerInputReader>(true) : null;
        if (reader == null) throw new InvalidOperationException("PlazaPlayer prefab has no PlayerInputReader.");
        return reader;
    }

    // UI03-PAUSE: the plaza had no EventSystem, so buttons would never receive input.
    // AddComponent in the Editor runs Reset(), which references the package's default UI actions;
    // AssignDefaultActions() would instead embed a copy of them in the scene.
    private static void EnsureEventSystem()
    {
        var own = GameObject.Find("EventSystem");
        if (own != null && own.GetComponent<InputSystemUIInputModule>() != null) Object.DestroyImmediate(own);
        if (Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include).Length > 0) return;
        var eventSystem = new GameObject("EventSystem", typeof(EventSystem));
        var module = eventSystem.AddComponent<InputSystemUIInputModule>();
        if (module.actionsAsset == null) throw new InvalidOperationException("UI input module has no actions.");
    }

    // Music and ambience loops are preloaded, unnormalized PCM: no decode hitch when the recovered pair
    // first plays, and each pair keeps the sample-identical base the in-place crossfade relies on.
    private static void ConfigureLoopImport()
    {
        foreach (var name in new[] { "Music/MUS_plaza_base", "Music/MUS_plaza_recovered",
                     "Ambience/AMB_plaza", "Ambience/AMB_plaza_recovered",
                     CafeSound.RecoveredMusic, CafeSound.Ambience, CafeSound.RecoveredAmbience,
                     TowerSound.RecoveredMusic, TowerSound.Ambience, TowerSound.RecoveredAmbience })
        {
            var importer = (AudioImporter)AssetImporter.GetAtPath(Audio + name + ".wav");
            var settings = importer.defaultSampleSettings;
            if (settings.compressionFormat == AudioCompressionFormat.PCM && settings.preloadAudioData
                && new SerializedObject(importer).FindProperty("m_Normalize").boolValue == false) continue;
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

    private static PauseMenu BuildPauseMenu(InputActionReference cancel, DialogueController dialogue,
        Behaviour[] input, AudioManager manager)
    {
        var font = Font();
        var canvasObject = CreateCanvas("PauseCanvas", 100); // above dialogue, prompt and HUD
        canvasObject.SetActive(false);
        var panel = Stretch("Panel", canvasObject.transform);
        panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f);
        var box = Rect("Box", panel.transform, new Vector2(560f, 560f));
        Ui09Setup.StylePanel(box.AddComponent<Image>()); // UI09: pixel-art frame
        Label(box.transform, "Title", "Pausado", font, 56f, new Vector2(0f, 200f), new Vector2(460f, 80f), Gold);
        var resume = MenuButton(box.transform, "Continue", "Continuar", font, new Vector2(0f, 90f));
        var quit = MenuButton(box.transform, "Quit", "Sair", font, new Vector2(0f, -20f));
        // UI08-VOLUME: up/down walks the buttons and the sliders; left/right moves a slider.
        var musicSlider = VolumeRow(box.transform, "MusicVolume", "Música", font, new Vector2(0f, -130f), AudioPreferences.Channel.Music);
        var soundsSlider = VolumeRow(box.transform, "SoundsVolume", "Sons", font, new Vector2(0f, -205f), AudioPreferences.Channel.Sounds);
        Vertical(resume, quit, musicSlider, soundsSlider);
        var menu = canvasObject.AddComponent<PauseMenu>();
        menu.Configure(cancel, dialogue, input, manager, panel, resume, quit);
        menu.ConfigureFlow(null, null, "");
        EditorUtility.SetDirty(menu);
        panel.SetActive(false);
        canvasObject.SetActive(true);
        return menu;
    }

    private static GameObject CreateCanvas(string name, int sortingOrder)
    {
        var canvasObject = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        return canvasObject;
    }

    private static void Vertical(params Selectable[] controls)
    {
        foreach (var control in controls)
        {
            var nav = control.navigation;
            nav.mode = Navigation.Mode.Vertical;
            control.navigation = nav;
        }
    }

    // UI08-VOLUME: "label ———o" row; the slider is bound to the player's volume for that channel.
    private static Slider VolumeRow(Transform parent, string name, string text, TMPro.TMP_FontAsset font, Vector2 position,
        AudioPreferences.Channel channel)
    {
        var row = Rect(name, parent, new Vector2(460f, 60f));
        ((RectTransform)row.transform).anchoredPosition = position;
        var label = Label(row.transform, "Label", text, font, 32f, new Vector2(-140f, 0f), new Vector2(180f, 50f), Color.white);
        label.alignment = TMPro.TextAlignmentOptions.Left;

        var sliderObject = Rect("Slider", row.transform, new Vector2(260f, 22f));
        ((RectTransform)sliderObject.transform).anchoredPosition = new Vector2(90f, 0f);
        var background = Stretch("Background", sliderObject.transform).AddComponent<Image>();
        background.color = new Color(Lilac.r, Lilac.g, Lilac.b, 0.6f);
        var fillArea = Stretch("Fill Area", sliderObject.transform);
        var fill = Stretch("Fill", fillArea.transform).AddComponent<Image>();
        fill.color = Gold;
        var handleArea = Stretch("Handle Slide Area", sliderObject.transform);
        var handle = Rect("Handle", handleArea.transform, new Vector2(22f, 40f)).AddComponent<Image>();
        handle.color = Color.white;

        var slider = sliderObject.AddComponent<Slider>();
        slider.fillRect = (RectTransform)fill.transform;
        slider.handleRect = (RectTransform)handle.transform;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        var colors = slider.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = Gold;
        colors.selectedColor = Gold;
        slider.colors = colors;
        var binding = sliderObject.AddComponent<VolumeSlider>();
        binding.Configure(slider, channel);
        EditorUtility.SetDirty(binding);
        Ui09Setup.StyleSlider(slider); // UI09: pixel-art track and handle
        return slider;
    }

    private static Button MenuButton(Transform parent, string name, string text, TMPro.TMP_FontAsset font,
        Vector2 position, float width = 320f)
    {
        var buttonObject = Rect(name, parent, new Vector2(width, 80f));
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
        colors.disabledColor = new Color(0.4f, 0.4f, 0.45f, 0.6f);
        button.colors = colors;
        Label(buttonObject.transform, "Label", text, font, 36f, Vector2.zero, new Vector2(width - 20f, 70f), Color.white);
        Ui09Setup.StyleButton(button); // UI09: pixel-art frame
        return button;
    }

    private static TMPro.TextMeshProUGUI Label(Transform parent, string name, string text, TMPro.TMP_FontAsset font,
        float size, Vector2 position, Vector2 box, Color color)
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
        return label;
    }

    private static GameObject Stretch(string name, Transform parent)
    {
        var stretched = Rect(name, parent, Vector2.zero);
        var rect = (RectTransform)stretched.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        return stretched;
    }

    private static GameObject Rect(string name, Transform parent, Vector2 size)
    {
        var rectObject = new GameObject(name, typeof(RectTransform));
        rectObject.transform.SetParent(parent, false);
        ((RectTransform)rectObject.transform).sizeDelta = size;
        return rectObject;
    }

    // UI03-AUDIO: one manager with two music sources, two ambience sources and effects.
    private static AudioManager CreateAudioManager(float ambienceVolume)
    {
        var managerObject = new GameObject("AudioManager");
        managerObject.SetActive(false);
        var manager = managerObject.AddComponent<AudioManager>();
        manager.Configure(Source(managerObject, "MusicA"), Source(managerObject, "MusicB"),
            Source(managerObject, "AmbienceA"), Source(managerObject, "AmbienceB"), Source(managerObject, "Sfx"));
        manager.AmbienceVolume = ambienceVolume;
        EditorUtility.SetDirty(manager);
        managerObject.SetActive(true);
        return manager;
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

    private static TMPro.TMP_FontAsset Font()
    {
        var font = Object.FindObjectsByType<TMPro.TMP_Text>(FindObjectsInactive.Include)
            .Select(t => t.font).FirstOrDefault(f => f != null) ?? TMPro.TMP_Settings.defaultFontAsset;
        if (font == null) throw new InvalidOperationException("No TMP font.");
        return font;
    }

    private static UnityEngine.SceneManagement.Scene Open(string path)
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        return EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
    }

    private static void Save(UnityEngine.SceneManagement.Scene scene)
    {
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("UI04 configured " + scene.path);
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

    private static VideoClip VideoClip(string name)
    {
        var clip = AssetDatabase.LoadAssetAtPath<VideoClip>(Video + name + ".webm");
        if (clip == null) throw new InvalidOperationException("Missing video " + name);
        return clip;
    }
}
