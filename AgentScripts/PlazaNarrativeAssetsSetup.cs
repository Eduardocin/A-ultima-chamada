using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UltimaChamada.Investigation;
using UltimaChamada.NPC;

// Editor authoring for the approved Sprint 2 Plaza narrative alignment.
// Run with: unity command run_script --file AgentScripts/PlazaNarrativeAssetsSetup.cs --entry PlazaNarrativeAssetsSetup.Apply
public static class PlazaNarrativeAssetsSetup
{
    private const string MemoryPath = "Assets/ScriptableObjects/Investigation/Memory_friendship.asset";
    private const string FragmentPath = "Assets/ScriptableObjects/Investigation/Clue_fragment.asset";
    private const string NotePath = "Assets/ScriptableObjects/Investigation/Clue_note.asset";
    private const string PhotoPath = "Assets/ScriptableObjects/Investigation/Clue_photo.asset";
    private const string IdlePath = "Assets/Art/Characters/Caio_Idle.png";
    private const string EvidencePath = "docs/evidence/plaza-narrative-assets/authoring.txt";
    private const string ReviewPath = "docs/evidence/plaza-narrative-assets/visual-review.txt";

    public static string Apply()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode before authoring.");
        if (AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Characters/Caio_Wave.png"))
            throw new InvalidOperationException("Historical initializer superseded by PlazaInvestigationPolish.Apply; do not overwrite the north exit and greeting animation.");

        ImportIdleSheet();
        ConfigureStoryAssets();
        ConfigureScene("Assets/Scenes/PracaTeste.unity", false);
        ConfigureScene("Assets/Scenes/PlazaTerrainV2Prototype.unity", true);
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory(Path.GetDirectoryName(EvidencePath));
        File.WriteAllText(EvidencePath,
            "Applied through Unity Editor APIs on " + DateTime.UtcNow.ToString("u") + ".\n" +
            "Memory Amizade: required clue IDs fragment, note, photo; reconstructed text stored.\n" +
            "Both Plaza scenes: letter pickup discovers Amizade and registers fragment; HUD lists 3 clues.\n" +
            "V2: gate moved south and the south boundary collider leaves a 2-unit passage.\n" +
            "Caio: four-frame idle attached to the visible renderer at 2.5 frames/second.\n" +
            "No automated tests or gameplay route were run.");
        return File.ReadAllText(EvidencePath);
    }

    private static void ImportIdleSheet()
    {
        AssetDatabase.ImportAsset(IdlePath, ImportAssetOptions.ForceSynchronousImport);
        var importer = AssetImporter.GetAtPath(IdlePath) as TextureImporter;
        if (importer == null) throw new InvalidOperationException("Caio idle texture importer missing.");

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = 360f;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.maxTextureSize = 4096;

        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();

        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(IdlePath);
        if (!texture || texture.width % 4 != 0) throw new InvalidOperationException("Idle sheet must contain four equal frames.");

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
        provider.InitSpriteEditorDataProvider();
        var existingRects = provider.GetSpriteRects();
        var rects = new SpriteRect[4];
        int cellWidth = texture.width / 4;
        for (int i = 0; i < rects.Length; i++)
        {
            var previous = existingRects.FirstOrDefault(rect => rect.name == "Caio_Idle_" + i);
            rects[i] = previous ?? new SpriteRect
            {
                name = "Caio_Idle_" + i,
                spriteID = GUID.Generate(),
            };
            rects[i].rect = new Rect(i * cellWidth, 0, cellWidth, texture.height);
            rects[i].alignment = SpriteAlignment.Custom;
            rects[i].pivot = new Vector2(.5f, .1f);
        }
        provider.SetSpriteRects(rects);
        provider.Apply();
        importer.SaveAndReimport();
        AssetDatabase.ImportAsset(IdlePath, ImportAssetOptions.ForceSynchronousImport);

        var sprites = IdleSprites();
        if (sprites.Length != 4 || sprites.Any(sprite => !sprite))
            throw new InvalidOperationException("Expected four imported Caio idle frames.");
    }

    private static Sprite[] IdleSprites()
        => AssetDatabase.LoadAllAssetsAtPath(IdlePath).OfType<Sprite>()
            .Where(sprite => sprite.name.StartsWith("Caio_Idle_", StringComparison.Ordinal))
            .OrderBy(sprite => int.Parse(sprite.name.Substring("Caio_Idle_".Length))).ToArray();

    private static void ConfigureStoryAssets()
    {
        var fragment = AssetDatabase.LoadAssetAtPath<ClueData>(FragmentPath);
        var note = AssetDatabase.LoadAssetAtPath<ClueData>(NotePath);
        var photo = AssetDatabase.LoadAssetAtPath<ClueData>(PhotoPath);
        var memory = AssetDatabase.LoadAssetAtPath<MemoryData>(MemoryPath);
        if (!fragment || !note || !photo || !memory) throw new InvalidOperationException("Friendship content asset missing.");

        SetClue(fragment, "Uma praça e um sino", fragment.Description);
        SetClue(note, "um encontro ao pôr do sol", note.Description);
        SetClue(photo, "dois rapazes rindo", "Dois rapazes rindo perto da fonte. Um deles veste uma jaqueta azul-marinho.");

        var memoryObject = new SerializedObject(memory);
        var requirements = memoryObject.FindProperty("requiredClues");
        requirements.arraySize = 3;
        requirements.GetArrayElementAtIndex(0).objectReferenceValue = fragment;
        requirements.GetArrayElementAtIndex(1).objectReferenceValue = note;
        requirements.GetArrayElementAtIndex(2).objectReferenceValue = photo;
        memoryObject.FindProperty("reconstructedText").stringValue =
            "Uma praça e um sino. Dois amigos se encontravam ao pôr do sol, e um sempre chegava atrasado.";
        memoryObject.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(memory);

        SetDialogue("Assets/ScriptableObjects/Investigation/CaioNoClues.asset", "Caio", new[]
        {
            "Fico olhando o portão da praça como se alguém fosse chegar. Só não sei quem.",
            "Se você ver alguém com cara de atrasado, avisa que eu ainda estou aqui."
        });
        SetDialogue("Assets/ScriptableObjects/Investigation/CaioPartial.asset", "Caio", new[]
        {
            "Tá na ponta da língua. Fica por perto, que eu quase consigo.",
            "Ainda falta pedaço. Olha de novo os cantos da praça."
        });
        var ready = new[]
        {
            "Esse bilhete, essa carta, essa foto... Espera.",
            "Elias.",
            "Era você. Você sempre chegava atrasado e eu sempre fingia que não me importava.",
            "A gente se encontrava aqui antes de ir à cafeteria. Toda tarde. Como pude esquecer?",
            "A Dona Marta guardava a mesa do canto pra nós dois. Vai pelo portão ao sul, ela vai querer te ver."
        };
        SetDialogue("Assets/ScriptableObjects/Investigation/CaioReady.asset", "Caio", ready);
        SetDialogue("Assets/ScriptableObjects/Investigation/AuroraV2/CaioReadyNorth.asset", "Caio", ready);
        SetDialogue("Assets/ScriptableObjects/Investigation/CaioRecovered.asset", "Caio", new[]
        {
            "Tenho a impressão de que fiquei esperando você num lugar bem mais alto que esta praça.",
            "Obrigado por ter vindo me achar."
        });
        SetDialogue("Assets/ScriptableObjects/Investigation/BenchExamine.asset", "Você", new[]
        {
            "Duas iniciais riscadas no encosto: C e E. O C ainda está firme. O E quase sumiu.",
            "Sob o assento, um bilhete dobrado: ‘Aqui, ao pôr do sol.’"
        });
        SetDialogue("Assets/ScriptableObjects/Investigation/PhotoExamine.asset", "Você", new[]
        {
            "Uma fotografia desbotada.",
            "Dois rapazes rindo perto da fonte. Um deles veste uma jaqueta azul-marinho."
        });
    }

    private static void SetClue(ClueData clue, string memoryFragment, string description)
    {
        var serialized = new SerializedObject(clue);
        serialized.FindProperty("memoryFragment").stringValue = memoryFragment;
        serialized.FindProperty("description").stringValue = description;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(clue);
    }

    private static void SetDialogue(string path, string speaker, string[] lines)
    {
        var dialogue = AssetDatabase.LoadAssetAtPath<DialogueData>(path);
        if (!dialogue) throw new InvalidOperationException("Dialogue missing: " + path);
        var serialized = new SerializedObject(dialogue);
        serialized.FindProperty("speaker").stringValue = speaker;
        var values = serialized.FindProperty("lines");
        values.arraySize = lines.Length;
        for (int i = 0; i < lines.Length; i++) values.GetArrayElementAtIndex(i).stringValue = lines[i];
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(dialogue);
    }

    private static void ConfigureScene(string path, bool moveGateSouth)
    {
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        var all = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true)).ToArray();
        var pickups = all.OfType<MemoryPickup>().ToArray();
        var managers = all.OfType<ClueManager>().ToArray();
        if (pickups.Length != 1 || managers.Length != 1)
            throw new InvalidOperationException(path + ": expected one friendship pickup and one clue manager.");
        var pickupSource = new SerializedObject(pickups[0]);
        if (pickupSource.FindProperty("state").objectReferenceValue != new SerializedObject(managers[0])
                .FindProperty("state").objectReferenceValue)
            throw new InvalidOperationException(path + ": pickup and clue manager must share InvestigationState.");

        var fragment = AssetDatabase.LoadAssetAtPath<ClueData>(FragmentPath);
        var manager = managers[0];
        var pickup = new SerializedObject(pickups[0]);
        pickup.FindProperty("clue").objectReferenceValue = fragment;
        pickup.FindProperty("clueManager").objectReferenceValue = manager;
        pickup.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.RecordPrefabInstancePropertyModifications(pickups[0]);

        var hud = all.OfType<InvestigationHudView>().Single();
        var hudData = new SerializedObject(hud);
        var hudClues = hudData.FindProperty("clues");
        hudClues.arraySize = 3;
        hudClues.GetArrayElementAtIndex(0).objectReferenceValue = fragment;
        hudClues.GetArrayElementAtIndex(1).objectReferenceValue = AssetDatabase.LoadAssetAtPath<ClueData>(NotePath);
        hudClues.GetArrayElementAtIndex(2).objectReferenceValue = AssetDatabase.LoadAssetAtPath<ClueData>(PhotoPath);
        hudData.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.RecordPrefabInstancePropertyModifications(hud);

        var caio = all.OfType<InvestigationNpc>().Single(npc =>
            new SerializedObject(npc).FindProperty("npcId").stringValue == "caio");
        var caioData = new SerializedObject(caio);
        caioData.FindProperty("readyDialogue").objectReferenceValue = AssetDatabase.LoadAssetAtPath<DialogueData>(
            moveGateSouth ? "Assets/ScriptableObjects/Investigation/AuroraV2/CaioReadyNorth.asset"
                : "Assets/ScriptableObjects/Investigation/CaioReady.asset");
        caioData.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.RecordPrefabInstancePropertyModifications(caio);

        var renderers = caio.GetComponentsInChildren<SpriteRenderer>(true);
        var caioRenderer = renderers.Single(renderer => renderer.sprite && renderer.sprite.name.StartsWith("Caio_", StringComparison.Ordinal));
        var idle = IdleSprites();
        var idleAnimator = caioRenderer.GetComponent<CaioIdleAnimator>();
        if (!idleAnimator) idleAnimator = Undo.AddComponent<CaioIdleAnimator>(caioRenderer.gameObject);
        var animationData = new SerializedObject(idleAnimator);
        animationData.FindProperty("targetRenderer").objectReferenceValue = caioRenderer;
        var frames = animationData.FindProperty("idleFrames");
        frames.arraySize = idle.Length;
        for (int i = 0; i < idle.Length; i++) frames.GetArrayElementAtIndex(i).objectReferenceValue = idle[i];
        animationData.FindProperty("framesPerSecond").floatValue = 2.5f;
        animationData.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(idleAnimator);
        EditorUtility.SetDirty(caioRenderer);
        caioRenderer.sprite = idle[0];
        PrefabUtility.RecordPrefabInstancePropertyModifications(caioRenderer);
        PrefabUtility.RecordPrefabInstancePropertyModifications(idleAnimator);

        if (moveGateSouth) ConfigureSouthGate(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save scene: " + path);
        AssetDatabase.SaveAssets();
    }

    private static void ConfigureSouthGate(UnityEngine.SceneManagement.Scene scene)
    {
        var gates = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<MemoryGate>(true)).ToArray();
        if (gates.Length != 1) throw new InvalidOperationException("V2 must have exactly one MemoryGate.");
        var gate = gates[0];
        Undo.RecordObject(gate.transform, "Move Plaza exit south");
        gate.transform.position = new Vector3(0f, -22.15f, gate.transform.position.z);
        PrefabUtility.RecordPrefabInstancePropertyModifications(gate.transform);

        var boundaries = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Transform>(true))
            .Single(transform => transform.name == "South");
        var colliders = boundaries.GetComponents<BoxCollider2D>();
        if (colliders.Length != 1) throw new InvalidOperationException("Unexpected number of south boundary colliders.");
        Undo.RecordObject(colliders[0], "Open south gate passage");
        if (colliders.Length == 1)
        {
            colliders[0].size = new Vector2(31f, colliders[0].size.y);
            colliders[0].offset = new Vector2(-16.5f, colliders[0].offset.y);
            var rightSegment = Undo.AddComponent<BoxCollider2D>(boundaries.gameObject);
            rightSegment.size = new Vector2(31f, colliders[0].size.y);
            rightSegment.offset = new Vector2(16.5f, colliders[0].offset.y);
            PrefabUtility.RecordPrefabInstancePropertyModifications(rightSegment);
        }
        else if (colliders.Length == 2)
        {
            colliders[0].size = colliders[1].size = new Vector2(31f, colliders[0].size.y);
            colliders[0].offset = new Vector2(-16.5f, colliders[0].offset.y);
            colliders[1].offset = new Vector2(16.5f, colliders[1].offset.y);
        }
        else throw new InvalidOperationException("Unexpected number of south boundary colliders.");
        foreach (var collider in colliders) PrefabUtility.RecordPrefabInstancePropertyModifications(collider);
    }

    public static string Review()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Review in Edit Mode.");
        var report = new StringBuilder();
        var memory = AssetDatabase.LoadAssetAtPath<MemoryData>(MemoryPath);
        report.AppendLine("friendship.requiredClues=" + string.Join(",", memory.RequiredClues.Select(clue => clue.Id)));
        report.AppendLine("friendship.reconstructedText=" + memory.ReconstructedText);
        foreach (var clue in AssetDatabase.LoadAllAssetsAtPath(FragmentPath).OfType<ClueData>()
                     .Concat(AssetDatabase.LoadAllAssetsAtPath(NotePath).OfType<ClueData>())
                     .Concat(AssetDatabase.LoadAllAssetsAtPath(PhotoPath).OfType<ClueData>()))
            report.AppendLine("clue=" + clue.Id + " title=" + clue.Title + " fragment=" + clue.MemoryFragment);
        var sprites = IdleSprites();
        report.AppendLine("idle.frames=" + string.Join(",", sprites.Select(sprite => sprite.name)));
        report.AppendLine("idle.ppu=" + sprites[0].pixelsPerUnit + " frameSize=" + sprites[0].rect.size);

        foreach (var path in new[] { "Assets/Scenes/PracaTeste.unity", "Assets/Scenes/PlazaTerrainV2Prototype.unity" })
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            var all = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true)).ToArray();
            var pickup = all.OfType<MemoryPickup>().Single();
            var pickupData = new SerializedObject(pickup);
            var hud = all.OfType<InvestigationHudView>().Single();
            var hudData = new SerializedObject(hud);
            var npc = all.OfType<InvestigationNpc>().Single(value =>
                new SerializedObject(value).FindProperty("npcId").stringValue == "caio");
            var renderer = npc.GetComponentsInChildren<SpriteRenderer>(true).Single(value =>
                value.sprite && value.sprite.name.StartsWith("Caio_", StringComparison.Ordinal));
            var idle = renderer.GetComponent<CaioIdleAnimator>();
            var gate = all.OfType<MemoryGate>().Single();

            report.AppendLine("scene=" + path);
            report.AppendLine("  pickup.clue=" + ((ClueData)pickupData.FindProperty("clue").objectReferenceValue).Id
                + " manager=" + pickupData.FindProperty("clueManager").objectReferenceValue.name);
            report.AppendLine("  hud.clues=" + hudData.FindProperty("clues").arraySize);
            report.AppendLine("  caio.position=" + npc.transform.position + " visualScale=" + renderer.transform.lossyScale
                + " idleFrames=" + new SerializedObject(idle).FindProperty("idleFrames").arraySize
                + " sprite=" + renderer.sprite.name);
            report.AppendLine("  gate.position=" + gate.transform.position + " open=" + gate.IsOpen);

            if (path.EndsWith("PlazaTerrainV2Prototype.unity", StringComparison.Ordinal))
            {
                var south = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                    .Single(transform => transform.name == "South");
                report.AppendLine("  southColliders=" + string.Join(";", south.GetComponents<BoxCollider2D>()
                    .Select(collider => "size=" + collider.size + ",offset=" + collider.offset)));
                Capture("overview", Vector2.zero, 26f, 1600, 1200);
                Capture("caio", new Vector2(-20f, 3.5f), 4f, 1280, 720);
                Capture("south-gate", new Vector2(0f, -22.3f), 4f, 1280, 720);
            }
        }

        Directory.CreateDirectory(Path.GetDirectoryName(ReviewPath));
        File.WriteAllText(ReviewPath, report.ToString());
        return report.ToString();
    }

    private static void Capture(string label, Vector2 center, float size, int width, int height)
    {
        var source = GameObject.Find("Plaza/PlazaCamera").GetComponent<Camera>();
        var temporary = new GameObject("Narrative review camera") { hideFlags = HideFlags.HideAndDontSave };
        var camera = temporary.AddComponent<Camera>();
        camera.CopyFrom(source);
        camera.enabled = false;
        camera.transform.position = new Vector3(center.x, center.y, source.transform.position.z);
        camera.transform.rotation = source.transform.rotation;
        camera.orthographicSize = size;
        camera.aspect = (float)width / height;

        var target = RenderTexture.GetTemporary(width, height, 24);
        var previous = RenderTexture.active;
        Texture2D pixels = null;
        try
        {
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            pixels = new Texture2D(width, height, TextureFormat.RGB24, false);
            pixels.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            pixels.Apply();
            Directory.CreateDirectory("docs/evidence/plaza-narrative-assets");
            File.WriteAllBytes("docs/evidence/plaza-narrative-assets/" + label + ".png", pixels.EncodeToPNG());
        }
        finally
        {
            camera.targetTexture = null;
            RenderTexture.active = previous;
            if (pixels) UnityEngine.Object.DestroyImmediate(pixels);
            RenderTexture.ReleaseTemporary(target);
            UnityEngine.Object.DestroyImmediate(temporary);
        }
    }
}
