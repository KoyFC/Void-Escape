using UnityEngine;

[CreateAssetMenu(fileName = "LanguageData", menuName = "Scriptable Objects/Localization/LanguageData")]
public class LanguageDataSO : ScriptableObject
{
    [SerializeField] private string m_Code = "CODE";
    [SerializeField] private string m_LanguageName = "Name";
    [SerializeField] private Sprite m_Icon = null;

    public string Code => m_Code;
    public string Name => m_LanguageName;
    public Sprite Icon => m_Icon;

    public static LanguageDataSO NewLanguage(string code, string name, Sprite icon = null)
    {
        var newLang = CreateInstance<LanguageDataSO>();
        newLang.m_Code = code;
        newLang.m_LanguageName = name;
        newLang.m_Icon = icon;
        return newLang;
    }

    public void SetIcon(Sprite icon)
    {
        m_Icon = icon;
    }
}
