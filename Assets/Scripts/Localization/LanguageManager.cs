using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class LanguageManager
{
    #region Variables
    private static LanguageDatabaseSO m_LanguageDatabase;

    private static Dictionary<string, string> m_Dialogues = new Dictionary<string, string>();
    private static Dictionary<string, ItemDataSO.ItemLanguageData> m_Items = new Dictionary<string, ItemDataSO.ItemLanguageData>();
    private static LanguageDataSO m_CurrentLanguage = null;
    #endregion

    #region Properties
    public static LanguageDataSO CurrentLanguage => m_CurrentLanguage;
    public static string CurrentLanguageCode => m_CurrentLanguage != null ? m_CurrentLanguage.Code : string.Empty;
    #endregion

    #region Events
    public static event Action OnLanguageChanged = null;
    #endregion

    #region Methods
    public static void Initialize(LanguageDatabaseSO languageDatabase, LanguageDataSO defaultLanguage)
    {
        m_LanguageDatabase = languageDatabase;

        LoadLanguage(defaultLanguage);
    }

    public static void LoadLanguage(LanguageDataSO language)
    {
        if (language == null) return;
        m_Dialogues.Clear();
        m_CurrentLanguage = language;

        LoadTextsFromJson(language.Code);
        LoadItemsFromJson(language.Code);

        OnLanguageChanged?.Invoke();
    }

    public static void LoadLanguage(string languageCode)
    {
        m_Dialogues.Clear();
        m_CurrentLanguage = m_LanguageDatabase.GetLanguageSOByCode(languageCode);

        LoadTextsFromJson(languageCode);
        LoadItemsFromJson(languageCode);

        OnLanguageChanged?.Invoke();
    }

    private static void LoadTextsFromJson(string languageCode)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "Languages", $"{languageCode}_Text.json");

        if (!File.Exists(filePath))
        {
            Debug.LogError($"Dialogue file not found: {filePath}");
            return;
        }

        string json = File.ReadAllText(filePath);
        DialogueDataWrapper data = JsonUtility.FromJson<DialogueDataWrapper>(json);

        foreach (var entry in data.Entries)
        {
            string id = entry.ID.Trim();

            if (!m_Dialogues.ContainsKey(id))
                m_Dialogues.Add(id, entry.Text);
            else
                m_Dialogues[id] = entry.Text; // Update existing entry
        }

        Debug.Log($"Loaded {m_Dialogues.Count} dialogues for language: {languageCode}");
    }

    private static void LoadItemsFromJson(string languageCode)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "Languages", $"{languageCode}_Items.json");
        if (!File.Exists(filePath))
        {
            Debug.LogError($"Item file not found: {filePath}");
            return;
        }

        string json = File.ReadAllText(filePath);
        ItemDataWrapper data = JsonUtility.FromJson<ItemDataWrapper>(json);

        foreach (var entry in data.Items)
        {
            string id = entry.ID.Trim();

            if (!m_Items.ContainsKey(id))
                m_Items.Add(id, entry.LanguageData);
            else
                m_Items[id] = entry.LanguageData;
        }

        Debug.Log($"Loaded {m_Items.Count} items for language: {languageCode}");
    }
    #endregion

    #region Public Methods
    public static string GetLocalizedText(string id)
    {
        id = id.Trim();

        if (m_Dialogues.TryGetValue(id, out string text))
            return text;
        return $"[MISSING: {id}]";
    }

    public static string GetLocalizedItemName(string id)
    {
        id = id.Trim();

        if (m_Items.TryGetValue(id, out var data))
            return data.Name;
        return $"[MISSING ITEM: {id}]";
    }

    public static string GetLocalizedItemDescription(string id)
    {
        id = id.Trim();

        if (m_Items.TryGetValue(id, out var data))
            return data.Description;
        return $"[MISSING ITEM: {id}]";
    }

    public static LanguageDataSO GetNextLanguage()
    {
        var languageList = m_LanguageDatabase.GetAllLanguages();

        if (m_LanguageDatabase == null || languageList.Count == 0)
            return null;
        if (m_CurrentLanguage == null)
            return languageList[0];

        int currentIndex = languageList.IndexOf(m_CurrentLanguage);
        int nextIndex = (currentIndex + 1) % languageList.Count;
        return languageList[nextIndex];
    }
    #endregion
    }

[Serializable]
public class DialogueDataWrapper
{
    public List<DialogueEntry> Entries = new List<DialogueEntry>();
}

[Serializable]
public class DialogueEntry
{
    public string ID;
    public string Text;
}

[Serializable]
public class ItemDataWrapper
{
    public List<ItemEntry> Items = new List<ItemEntry>();
}

[Serializable]
public class ItemEntry
{
    public string ID;
    public ItemDataSO.ItemLanguageData LanguageData;
}