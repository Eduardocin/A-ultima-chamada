using System;
using System.Linq;
using TMPro;
using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Editor authoring only (UI01): provisional memory texts and the memory card + objective in PracaTeste.
// Full regeneration order: PlazaSetup.CreateContent -> MemoryCardSetup.CreateContent -> PlazaSetup.BuildScene -> MemoryCardSetup.BuildScene.
// PlazaSetup.BuildScene no longer creates the old checklist HUD.
// Batch: copy to Assets/Editor/_AgentTemp/, then
//   Unity -batchmode -projectPath . -executeMethod MemoryCardSetup.CreateContent -quit
//   Unity -batchmode -projectPath . -executeMethod MemoryCardSetup.BuildScene -quit
// and delete Assets/Editor/_AgentTemp afterwards.
public static class MemoryCardSetup
{
    private const string Data = "Assets/ScriptableObjects/Investigation/";
    private const string ScenePath = "Assets/Scenes/PracaTeste.unity";
    private static readonly Color Background = new Color32(0x18, 0x13, 0x28, 0xEB);
    private static readonly Color RestBorder = new Color32(0x6D, 0x5F, 0x8A, 0xFF);
    private static readonly Color Lilac = new Color32(0x9D, 0x8F, 0xC4, 0xFF);

    // Texts from Theo (Narrativa), S2-TH-02 "cartão de memória da Amizade" (UI03-ALIGN).
    public static void CreateContent()
    {
        // Adendo UI01 (ADR-006): the letter discovers the memory, so the letter's fragment opens the card.
        SetText(Data + "Memory_friendship.asset", "openingFragment", "Uma praça e um sino");
        SetText(Data + "Clue_fragment.asset", "memoryFragment", "Uma praça e um sino");
        SetText(Data + "Clue_note.asset", "memoryFragment", "um encontro ao pôr do sol");
        SetText(Data + "Clue_photo.asset", "memoryFragment", "dois rapazes rindo");
        SetText(Data + "Clue_photo.asset", "description", "Dois rapazes rindo diante da fonte.");
        SetText(Data + "Memory_friendship.asset", "reconstructedText",
            "Uma praça e um sino. Dois amigos se encontravam ao pôr do sol, e um sempre chegava atrasado.");
        AssetDatabase.SaveAssets();
        Debug.Log("UI01 content created.");
    }

    public static void BuildScene()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var ui = GameObject.Find("FoundationUI").transform;
        var memory = AssetDatabase.LoadAssetAtPath<MemoryData>(Data + "Memory_friendship.asset");
        BuildCardUi(ui, Object.FindAnyObjectByType<InvestigationState>(), memory, Object.FindAnyObjectByType<DialogueController>());
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("UI01 PracaTeste wired.");
    }

    public static void BuildCardUi(Transform ui, InvestigationState state, MemoryData memory, DialogueController dialogue)
    {
        foreach (var name in new[] { "InvestigationHud", "MemoryCard", "Objective" })
        {
            var old = ui.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
        }

        var card = Rect(ui, "MemoryCard", new Vector2(1, 1), new Vector2(-24, -24), new Vector2(480, 96));
        card.gameObject.SetActive(false);
        var frame = card.gameObject.AddComponent<Image>();
        frame.color = Background;
        frame.raycastTarget = false;
        var outline = card.gameObject.AddComponent<Outline>();
        outline.effectColor = RestBorder;
        outline.effectDistance = new Vector2(3, 3);

        var content = Rect(card, "Content", Vector2.zero, Vector2.zero, Vector2.zero);
        content.anchorMin = Vector2.zero;
        content.anchorMax = Vector2.one;
        content.offsetMin = content.offsetMax = Vector2.zero;

        var count = memory.RequiredClues.Count;
        var pieces = new Image[count];
        for (var i = 0; i < count; i++)
        {
            var piece = Rect(content, "Piece" + i, new Vector2(0, 1), new Vector2(16 + i * 34, -16), new Vector2(28, 20));
            pieces[i] = piece.gameObject.AddComponent<Image>();
            pieces[i].color = Lilac;
            pieces[i].raycastTarget = false;
        }

        var kicker = Label(content, "Kicker", 24, Lilac);
        var kickerRect = (RectTransform)kicker.transform;
        kickerRect.anchorMin = new Vector2(0, 1);
        kickerRect.anchorMax = new Vector2(1, 1);
        kickerRect.pivot = new Vector2(0, 1);
        kickerRect.offsetMin = new Vector2(16 + count * 34 + 8, -44);
        kickerRect.offsetMax = new Vector2(-16, -10);

        var phrase = Label(content, "Phrase", 28, Color.white);
        var phraseRect = (RectTransform)phrase.transform;
        phraseRect.anchorMin = Vector2.zero;
        phraseRect.anchorMax = Vector2.one;
        phraseRect.offsetMin = new Vector2(16, 10);
        phraseRect.offsetMax = new Vector2(-16, -46);

        var view = card.gameObject.AddComponent<MemoryCardView>();
        view.Configure(state, memory, dialogue, content.gameObject, frame, kicker, phrase, pieces);
        EditorUtility.SetDirty(view);
        card.gameObject.SetActive(true);

        var objective = Rect(ui, "Objective", new Vector2(0, 1), new Vector2(24, -104), new Vector2(860, 48)); // below the Controls hint band and the centered notification
        objective.gameObject.SetActive(false);
        var objectiveBackground = objective.gameObject.AddComponent<Image>();
        objectiveBackground.color = new Color(Background.r, Background.g, Background.b, 0.6f);
        objectiveBackground.raycastTarget = false;
        var objectiveLabel = Label(objective, "Label", 28, Color.white);
        var objectiveRect = (RectTransform)objectiveLabel.transform;
        objectiveRect.anchorMin = Vector2.zero;
        objectiveRect.anchorMax = Vector2.one;
        objectiveRect.offsetMin = new Vector2(16, 6);
        objectiveRect.offsetMax = new Vector2(-16, -6);
        objectiveLabel.alignment = TextAlignmentOptions.MidlineLeft;
        var objectiveView = objective.gameObject.AddComponent<ObjectiveView>();
        objectiveView.Configure(state, memory, objectiveLabel);
        EditorUtility.SetDirty(objectiveView);
        objective.gameObject.SetActive(true);
    }

    private static RectTransform Rect(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static TMP_Text Label(Transform parent, string name, float size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        text.fontSize = size;
        text.color = color;
        text.alignment = TextAlignmentOptions.TopLeft;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.raycastTarget = false;
        return text;
    }

    private static void SetText(string path, string field, string value)
    {
        var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
        if (asset == null) throw new InvalidOperationException("Missing asset " + path);
        var so = new SerializedObject(asset);
        so.FindProperty(field).stringValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(asset);
    }
}
