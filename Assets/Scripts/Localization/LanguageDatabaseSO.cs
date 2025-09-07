using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;

[CreateAssetMenu(fileName = "LanguageDatabase", menuName = "Scriptable Objects/Localization/LanguageDatabase")]
public class LanguageDatabaseSO : ScriptableObject
{
    [ListDrawerSettings(ShowFoldout = true, ShowPaging = false)]
    [SerializeField] private List<LanguageDataSO> m_Languages = new List<LanguageDataSO>();

    private Dictionary<string, LanguageDataSO> m_LanguageDict = null;

    public LanguageDataSO GetLanguageSOByCode(string code)
    {
        if (m_LanguageDict == null)
            InitializeDictionary();

        m_LanguageDict.TryGetValue(code, out var language);
        return language;
    }

    public List<LanguageDataSO> GetAllLanguages()
    {
        return m_Languages;
    }

    private void InitializeDictionary()
    {
        ClearNullLanguages();
        
        m_LanguageDict = new Dictionary<string, LanguageDataSO>();
        foreach (var lang in m_Languages)
        {
            if (lang == null) continue;

            if (!m_LanguageDict.ContainsKey(lang.Code))
                m_LanguageDict.Add(lang.Code, lang);
            else
                Debug.LogWarning($"Duplicate language code in LanguageDatabase: {lang.Code}");
        }
    }

    public void AddLanguage(LanguageDataSO newLanguage)
    {
        if (newLanguage == null)
        {
            Debug.LogWarning("Cannot add null language to LanguageDatabase.");
            return;
        }

        if (m_Languages.Contains(newLanguage))
        {
            Debug.LogWarning($"Language {newLanguage.Code} already exists in the database.");
            return;
        }

        m_Languages.Add(newLanguage);
        if (m_LanguageDict != null && !m_LanguageDict.ContainsKey(newLanguage.Code))
            m_LanguageDict.Add(newLanguage.Code, newLanguage);
    }

    private void ClearNullLanguages()
    {
        for (int i = m_Languages.Count - 1; i >= 0; i--)
        {
            if (m_Languages[i] == null)
            {
                m_Languages.RemoveAt(i);
            }
        }
    }

    private void OnValidate()
    {
        ClearNullLanguages();
    }
}
