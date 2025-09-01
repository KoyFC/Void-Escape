using UnityEngine;
using UnityEngine.UI;

public class LanguageSwitcher : MonoBehaviour
{
    [SerializeField] private Image m_FlagImage;
    private Button m_SwitchButton;

    private void Awake()
    {
        m_SwitchButton = GetComponent<Button>();
        if (m_SwitchButton != null)
        {
            m_SwitchButton.onClick.AddListener(OnSwitchLanguage);
        }

        UpdateIcon();
    }

    private void OnDestroy()
    {
        if (m_SwitchButton != null)
        {
            m_SwitchButton.onClick.RemoveListener(OnSwitchLanguage);
        }
    }

    private void OnSwitchLanguage()
    {
        LanguageManager.LoadLanguage(LanguageManager.GetNextLanguage());
        UpdateIcon();
    }

    private void UpdateIcon()
    {
        if (m_FlagImage != null && LanguageManager.CurrentLanguage != null)
        {
            m_FlagImage.sprite = LanguageManager.CurrentLanguage.Icon;
        }
    }
}