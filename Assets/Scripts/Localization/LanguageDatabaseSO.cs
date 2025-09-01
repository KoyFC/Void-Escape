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
}
