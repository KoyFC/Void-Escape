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
}
