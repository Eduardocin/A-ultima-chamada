using System;
using System.Collections.Generic;
using System.IO;
using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Editor authoring only: sprint 2 narrative content (Narrativa / Theo).
// Para rodar sem o run_script: copie este arquivo para Assets/Editor/ (pasta temporaria),
// use o menu "Ultima Chamada > Narrativa Sprint 2" e apague a copia depois.
// Cada passo pode ser repetido sem duplicar nada.
public static class NarrativeContentSetup
{
    private const string Data = "Assets/ScriptableObjects/Investigation/";
    private const string Characters = "Assets/Art/Characters/";
    private const string SourceScene = "Assets/Scenes/PracaTeste.unity";
    private const string TestScene = "Assets/Scenes/NarrativaTeste.unity";
    private static readonly string[] Rows = { "Down", "Left", "Right", "Up" };

    [MenuItem("Ultima Chamada/Narrativa Sprint 2/1 Atualizar falas existentes")]
    public static void UpdateExistingMenu() => Log(UpdateExistingDialogues());

    [MenuItem("Ultima Chamada/Narrativa Sprint 2/2 Importar sprites Osvaldo e Lucia")]
    public static void ImportSpritesMenu() => Log(ImportSprites());

    [MenuItem("Ultima Chamada/Narrativa Sprint 2/3 Criar falas dos moradores")]
    public static void CreateResidentDialoguesMenu() => Log(CreateResidentDialogues());

    [MenuItem("Ultima Chamada/Narrativa Sprint 2/4 Montar cena NarrativaTeste")]
    public static void BuildTestSceneMenu() => Log(BuildTestScene());

    private static void Log(string message) => Debug.Log("[NarrativeContentSetup] " + message);

    // 1. Falas do Caio e exames da Praca. CaioFoundation, LetterExamine e GateLocked ficam como estao.
    public static string UpdateExistingDialogues()
    {
        Apply("CaioNoClues", "Caio",
            "Fico olhando o portão da praça como se alguém fosse chegar. Só não sei quem.",
            "Se você ver alguém com cara de atrasado, avisa que eu ainda estou aqui.");
        Apply("CaioPartial", "Caio",
            "Tá na ponta da língua. Fica por perto, que eu quase consigo.",
            "Ainda falta pedaço. Olha de novo os cantos da praça.");
        Apply("CaioReady", "Caio",
            "Esse bilhete, essa carta, essa foto... Espera.",
            "Elias.",
            "Era você. Você sempre chegava atrasado e eu sempre fingia que não me importava.",
            "A gente se encontrava aqui antes de ir à cafeteria. Toda tarde. Como pude esquecer?",
            "A Dona Marta guardava a mesa do canto pra nós dois. Vai pelo portão ao sul, ela vai querer te ver.");
        Apply("CaioRecovered", "Caio",
            "Tenho a impressão de que fiquei esperando você num lugar bem mais alto que esta praça.",
            "Obrigado por ter vindo me achar.");
        Apply("BenchExamine", "Você",
            "Duas iniciais riscadas no encosto: C e E. O C ainda está firme. O E quase sumiu.",
            "Sob o assento, um bilhete dobrado: \"Aqui, ao pôr do sol.\"");
        Apply("PhotoExamine", "Você",
            "Uma fotografia desbotada.",
            "Dois rapazes rindo perto da fonte. Um deles veste uma jaqueta azul-marinho.");
        AssetDatabase.SaveAssets();
        return "6 falas atualizadas.";
    }

    // 2. Folhas 4x4 dos dois moradores, mesmo padrao do PracaTesteSetup (grade de 313 px, pivo 0.5/0.12).
    public static string ImportSprites()
    {
        foreach (var name in new[] { "Osvaldo", "Lucia" })
        {
            var path = Characters + name + ".png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer == null) throw new InvalidOperationException("Falta " + path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = 256f;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            const int cell = 313;
            var existing = new List<SpriteRect>(provider.GetSpriteRects());
            var rects = new List<SpriteRect>();
            for (var row = 0; row < 4; row++)
                for (var col = 0; col < 4; col++)
                {
                    var frameName = $"{name}_{Rows[row]}_{col}";
                    var previous = existing.Find(rect => rect.name == frameName);
                    rects.Add(previous ?? new SpriteRect
                    {
                        name = frameName,
                        spriteID = GUID.Generate(),
                        rect = new Rect(col * cell, texture.height - (row + 1) * cell, cell, cell),
                        alignment = SpriteAlignment.Custom,
                        pivot = new Vector2(0.5f, 0.12f)
                    });
                }
            provider.SetSpriteRects(rects.ToArray());
            provider.Apply();
            importer.SaveAndReimport();
        }
        return "Sprites Osvaldo e Lucia importados (16 frames cada).";
    }

    // 3. Falas de antes e depois da Memoria da Amizade.
    public static string CreateResidentDialogues()
    {
        Apply("OsvaldoBefore", "Seu Osvaldo",
            "Varro esta praça todo dia e já nem sei por quê. O hábito é mais forte que a memória.",
            "O rapaz do banco chega antes de mim e passa o dia olhando o portão. Nunca vi ninguém passar por ele.",
            "A fonte parou faz meses. Acho que alguém gostava de ouvi-la. Não lembro quem.");
        Apply("OsvaldoAfter", "Seu Osvaldo",
            "Olha só, o rapaz do banco levantou! Fazia meses que eu não via ele de pé.",
            "A fonte voltou a correr e os postes acenderam. Agora dá gosto varrer por aqui.");
        Apply("LuciaBefore", "Lúcia",
            "Eu e o Seu Osvaldo conversávamos toda manhã. Hoje a gente só se olha e acena.",
            "É como se alguém tivesse apagado o assunto. Sobrou só o silêncio.");
        Apply("LuciaAfter", "Lúcia",
            "Seu Osvaldo, vem cá! A gente tinha uma conversa pela metade.",
            "Algo mudou na praça. Parece que o silêncio foi embora.");
        AssetDatabase.SaveAssets();
        return "4 falas de moradores criadas ou atualizadas.";
    }

    // 4. Copia da PracaTeste com os dois moradores. A PracaTeste original nao e alterada.
    public static string BuildTestScene()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Pare o Play Mode primeiro.");
        if (File.Exists(TestScene)) return "NarrativaTeste ja existe; apague a cena para gerar de novo.";
        for (var i = 0; i < SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Salve a cena aberta antes (Ctrl/Cmd+S).");
        if (!AssetDatabase.CopyAsset(SourceScene, TestScene)) throw new InvalidOperationException("Falha ao copiar a PracaTeste.");

        var scene = EditorSceneManager.OpenScene(TestScene, OpenSceneMode.Single);
        var controller = Object.FindAnyObjectByType<DialogueController>();
        var state = Object.FindAnyObjectByType<InvestigationState>();
        var memory = AssetDatabase.LoadAssetAtPath<MemoryData>(Data + "Memory_friendship.asset");
        var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/FoundationSprite.mat");
        var environment = GameObject.Find("Environment").transform;

        Resident(environment, "SeuOsvaldo", "osvaldo", "Osvaldo", new Vector2(-3.6f, 2.7f), "OsvaldoBefore", "OsvaldoAfter", memory, state, controller, material);
        Resident(environment, "Lucia", "lucia", "Lucia", new Vector2(-6.6f, 2.7f), "LuciaBefore", "LuciaAfter", memory, state, controller, material);

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, TestScene)) throw new InvalidOperationException("Falha ao salvar a cena.");
        return "NarrativaTeste criada com Seu Osvaldo e Lucia.";
    }

    private static void Resident(Transform parent, string objectName, string npcId, string sheet, Vector2 position,
        string before, string after, MemoryData memory, InvestigationState state, DialogueController controller, Material material)
    {
        var root = new GameObject(objectName);
        root.transform.SetParent(parent, false);
        root.transform.localPosition = position;
        var renderer = root.AddComponent<SpriteRenderer>();
        renderer.sprite = Frame(sheet, "Down_0");
        renderer.sharedMaterial = material;
        renderer.sortingOrder = 10;
        var body = root.AddComponent<BoxCollider2D>();
        body.size = new Vector2(0.9f, 0.6f);
        body.offset = new Vector2(0, 0.05f);

        // Reaproveita o InvestigationNpc: "antes" ate a memoria ser recuperada, "depois" na entrega.
        // O npcId nao e o do dono da memoria, entao a conversa nunca reconstroi a memoria.
        var npc = root.AddComponent<UltimaChamada.Investigation.InvestigationNpc>();
        var beforeDialogue = Load<DialogueData>(before);
        var afterDialogue = Load<DialogueData>(after);
        var so = new SerializedObject(npc);
        so.FindProperty("npcId").stringValue = npcId;
        so.FindProperty("memory").objectReferenceValue = memory;
        so.FindProperty("state").objectReferenceValue = state;
        so.FindProperty("dialogueController").objectReferenceValue = controller;
        so.FindProperty("noCluesDialogue").objectReferenceValue = beforeDialogue;
        so.FindProperty("partialDialogue").objectReferenceValue = beforeDialogue;
        so.FindProperty("readyDialogue").objectReferenceValue = beforeDialogue;
        so.FindProperty("recoveredDialogue").objectReferenceValue = afterDialogue;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Sprite Frame(string character, string frame)
    {
        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(Characters + character + ".png"))
            if (asset is Sprite sprite && sprite.name == $"{character}_{frame}") return sprite;
        throw new InvalidOperationException("Falta o sprite " + character + "_" + frame + " (rode o passo 2).");
    }

    private static T Load<T>(string name) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(Data + name + ".asset");
        if (asset == null) throw new InvalidOperationException("Falta o asset " + name + " (rode o passo 3).");
        return asset;
    }

    // Cria o asset se nao existir; se existir, troca so o texto (mantem GUID e referencias).
    private static void Apply(string name, string speaker, params string[] lines)
    {
        var path = Data + name + ".asset";
        var asset = AssetDatabase.LoadAssetAtPath<DialogueData>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<DialogueData>();
            asset.Initialize(speaker, lines);
            AssetDatabase.CreateAsset(asset, path);
            return;
        }
        asset.Initialize(speaker, lines);
        EditorUtility.SetDirty(asset);
    }
}
