using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class DialogueManager
{
    #region Variables
    private static LanguageDatabaseSO m_LanguageDatabase;

    private static Dictionary<string, string> m_Dialogues = new Dictionary<string, string>();
    private static LanguageDataSO m_CurrentLanguage = null;

    public static LanguageDataSO CurrentLanguage => m_CurrentLanguage;
    public static string CurrentLanguageCode => m_CurrentLanguage != null ? m_CurrentLanguage.Code : string.Empty;

    public static event Action OnLanguageChanged;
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

        LoadDialoguesFromJson(language.Code);
    }

    public static void LoadLanguage(string languageCode)
    {
        m_Dialogues.Clear();
        m_CurrentLanguage = m_LanguageDatabase.GetLanguageSOByCode(languageCode);

        LoadDialoguesFromJson(languageCode);
    }

    private static void LoadDialoguesFromJson(string languageCode)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "Dialogues", $"{languageCode}.json");

        if (!File.Exists(filePath))
        {
            Debug.LogError($"Dialogue file not found: {filePath}");
            return;
        }

        string json = File.ReadAllText(filePath);
        DialogueData data = JsonUtility.FromJson<DialogueData>(json);

        foreach (var entry in data.Entries)
        {
            if (!m_Dialogues.ContainsKey(entry.ID))
                m_Dialogues.Add(entry.ID, entry.Text);
            else
                Debug.LogWarning($"Duplicate dialogue ID '{entry.ID}' in {languageCode}.json");
        }

        Debug.Log($"Loaded {m_Dialogues.Count} dialogues for language: {languageCode}");
    }

    public static string GetText(string id)
    {
        if (m_Dialogues.TryGetValue(id, out string text))
            return text;

        return $"[MISSING: {id}]";
    }
    #endregion
}

[Serializable]
public class DialogueData
{
    public List<DialogueEntry> Entries = new List<DialogueEntry>();
}

[Serializable]
public class DialogueEntry
{
    public string ID;
    public string Text;
}