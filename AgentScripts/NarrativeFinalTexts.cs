using System;
using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UnityEditor;
using UnityEngine;

// Editor authoring only: textos finais de narrativa (Narrativa / Theo).
// Para rodar: copie este arquivo para Assets/Editor/, use o menu
// "Ultima Chamada > Narrativa Textos Finais" e apague SO a copia depois.
// So troca textos de assets que ja existem (mantem GUID, IDs e pistas obrigatorias).
// Pode rodar mais de uma vez.
public static class NarrativeFinalTexts
{
    private const string Data = "Assets/ScriptableObjects/Investigation/";
    private const string Cafe = Data + "Cafeteria/";
    private const string Tower = Data + "Tower/";

    [MenuItem("Ultima Chamada/Narrativa Textos Finais/Aplicar")]
    public static void ApplyMenu() => Debug.Log("[NarrativeFinalTexts] " + ApplyAll());

    public static string ApplyAll()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Pare o Play Mode antes de aplicar.");

        ApplyTower();
        ApplyCafeteria();

        Talk(Data + "CaioRecovered", "Caio",
            "Tenho a impressão de que fiquei esperando você num lugar bem mais alto que esta praça.",
            "Você e mais alguém. Eu estava nervoso, e nem era comigo...",
            "Obrigado por ter vindo me achar. Agora vai achar o resto.");

        AssetDatabase.SaveAssets();
        return "Textos aplicados: Torre (13), Cafeteria (14) e CaioRecovered (1).";
    }

    private static void ApplyTower()
    {
        Talk(Tower + "HelenaNoClues", "Helena",
            "Eu não sei quem estou esperando. Só sei que é aqui.",
            "Lembro de uma pergunta... e de uma luz. O resto não vem.",
            "Acendo a lamparina toda noite, na hora em que o sino tocava.");
        Talk(Tower + "HelenaPartial", "Helena",
            "Isso que você achou... meu coração disparou.",
            "Ainda falta alguma coisa. Olhe perto da entrada, dos dois lados.");
        Talk(Tower + "HelenaReady", "Helena",
            "A folha, a areia, os retratos... Espere.",
            "Você subiu comigo. Caio esperava aqui em cima, mais nervoso que você.",
            "Na hora da última chamada, você se ajoelhou e me fez a pergunta.",
            "Eu respondi que sim.",
            "E você desejou, com toda a força, que aquela noite nunca fosse esquecida.",
            "O sino tocou diferente, veio a luz, e a noite se partiu em todos nós.",
            "Foi o seu desejo, Elias. Por isso só você enxergava os pedaços.");
        Talk(Tower + "HelenaRecovered", "Helena",
            "Esperei sem saber o que esperava. Agora sei.",
            "Não precisa desejar que dure. Fica, e a gente lembra junto.");

        Talk(Tower + "ParchmentExamine", "Você",
            "Uma árvore desenhada numa folha. Embaixo, uma pergunta riscada e reescrita.",
            "A letra é minha. Eu não lembro de ter escrito isso.");
        Talk(Tower + "HourglassExamine", "Você",
            "Uma ampulheta ao lado de uma pena. A areia parou no meio da queda.",
            "Parece que um instante ficou preso aqui, e ninguém deixou passar.");
        Talk(Tower + "TowerPhotosExamine", "Você",
            "Retratos da Torre em festa. Num deles, uma moça segura a minha mão.",
            "Eu estou sorrindo. Quando foi isso?");
        Talk(Tower + "TowerGateLocked", "Você",
            "Ainda não posso descer. Falta alguma coisa aqui em cima.");
        Talk(Tower + "PlazaTowerGateLocked", "Você",
            "O portão da Torre está fechado.",
            "A melodia da cafeteria precisa voltar para abri-lo.");

        Clue(Tower + "Clue_tower_parchment", "A pergunta ensaiada",
            "Uma folha com uma árvore e uma pergunta reescrita várias vezes.", "Uma pergunta ensaiada");
        Clue(Tower + "Clue_tower_hourglass_quill", "Ampulheta parada",
            "A areia parou no meio da queda, ao lado de uma pena.", "um instante parado");
        Clue(Tower + "Clue_tower_framed_photos", "Retratos da Torre",
            "Num dos retratos, você e uma moça de mãos dadas.", "duas mãos dadas");

        Memory(Tower + "Memory_tower", "Memória Final", "Uma noite no alto da Torre",
            "No alto da Torre, na última chamada, alguém fez um pedido e desejou nunca esquecer aquela noite.");
    }

    private static void ApplyCafeteria()
    {
        Talk(Cafe + "MartaNoClues", "Dona Marta",
            "Entra, meu bem, senta onde quiser. A casa anda quieta, mas o café ainda é bom.",
            "Tem uma música que eu cantarolo o dia inteiro. Ela sobe, sobe... e some antes do fim.",
            "Arrumo a mesa do canto toda manhã, com duas xícaras. Não me pergunte pra quem.");
        Talk(Cafe + "MartaPartial", "Dona Marta",
            "Essa melodia eu sei de cor, meu bem. Só falta o final dela.",
            "Minha filha cantava uma assim. Ou era eu que cantava pra ela?",
            "Se achar o resto dessa música por aí, me traz. Eu fico aqui.");
        Talk(Cafe + "MartaReady", "Dona Marta",
            "Essa partitura, essa fotografia, o disco... Espera, meu bem.",
            "Era a música da Helena, minha filha. Ela cantava isso desde pequena.",
            "Naquela noite ela passou pela janela de braço dado com um rapaz da sua altura.",
            "Pus o disco pra ela ouvir. Ela acenou, e os dois subiram pra Torre.",
            "Na hora da última chamada o sino tocou diferente, e a música parou ali.",
            "Ela nunca mais desceu. Vai até a Torre, meu bem. Ela está esperando alguém.");
        Talk(Cafe + "MartaRecovered", "Dona Marta",
            "A vitrola voltou a tocar e o café voltou a ter cheiro. Senta, hoje é por conta da casa.",
            "Fico pensando naquele rapaz da janela. Às vezes acho que ele está bem na minha frente.");

        Talk(Cafe + "SheetMusicExamine", "Você",
            "Uma partitura dobrada. As notas sobem, sobem e param.",
            "Falta o pedaço do final.");
        Talk(Cafe + "CafePhotoExamine", "Você",
            "Uma senhora e uma moça ao lado da vitrola. A moça está cantando.");
        Talk(Cafe + "GramophoneExamine", "Você",
            "Uma velha vitrola. Parece familiar.",
            "O disco parou no meio da faixa, como se alguém tivesse tirado a agulha às pressas.");
        Talk(Cafe + "GramophoneAfterPhoto", "Você",
            "É a vitrola da fotografia. A moça cantava bem aqui.",
            "O disco parou no meio da faixa.");
        Talk(Cafe + "AntiqueGlobeExamine", "Você",
            "Um globo antigo. Alguém marcou uma viagem que parece nunca ter feito.");
        Talk(Cafe + "StorageChestExamine", "Você",
            "Um baú coberto de poeira. Faz tempo que ninguém procura nada aqui.");

        Clue(Cafe + "Clue_sheet_music", "Partitura dobrada",
            "Uma partitura antiga. A música para no meio.", "Uma melodia sem final");
        Clue(Cafe + "Clue_cafe_photo", "Fotografia da cafeteria",
            "Uma senhora e uma moça ao lado da vitrola. A moça canta.", "uma moça cantando");
        Clue(Cafe + "Clue_gramophone", "Disco na vitrola",
            "Um disco parado no meio da faixa.", "um disco interrompido");

        Memory(Cafe + "Memory_music", "Música", "Uma melodia esquecida",
            "Uma mãe pôs a música da filha na vitrola, e a filha passou cantando rumo à Torre.");
    }

    private static T Load<T>(string path) where T : UnityEngine.Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path + ".asset");
        if (asset == null) throw new InvalidOperationException("Falta o asset " + path);
        return asset;
    }

    private static void Talk(string path, string speaker, params string[] lines)
    {
        var asset = Load<DialogueData>(path);
        asset.Initialize(speaker, lines);
        EditorUtility.SetDirty(asset);
    }

    private static void Clue(string path, string title, string description, string fragment)
    {
        var asset = Load<ClueData>(path);
        asset.Initialize(asset.Id, title, description, fragment);
        EditorUtility.SetDirty(asset);
    }

    private static void Memory(string path, string title, string opening, string reconstructed)
    {
        var asset = Load<MemoryData>(path);
        var data = new SerializedObject(asset);
        data.FindProperty("title").stringValue = title;
        data.FindProperty("openingFragment").stringValue = opening;
        data.FindProperty("reconstructedText").stringValue = reconstructed;
        data.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(asset);
    }
}
