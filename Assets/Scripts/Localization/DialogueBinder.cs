using UnityEngine;
using TMPro;
using Sirenix.OdinInspector;

public class DialogueBinder : MonoBehaviour
{
    [SerializeField] private string m_DialogueID;
    [SerializeField] private bool m_AutoGetText = true;
    [SerializeField, HideIf("@m_AutoGetText")] private TMP_Text m_TextComponent = null;

    private void Awake()
    {
        if (m_AutoGetText) m_TextComponent = GetComponent<TMP_Text>();

        if (m_TextComponent == null)
        {
            m_TextComponent = GetComponentInChildren<TMP_Text>();
            if (m_TextComponent == null) Debug.LogError($"DialogueBinder on {gameObject.name} has no TMP_Text component assigned or found.");
        }

        UpdateText();

        LanguageManager.OnLanguageChanged += UpdateText;
    }

    private void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= UpdateText;
    }

    private void UpdateText()
    {
        if (m_TextComponent != null && !string.IsNullOrEmpty(m_DialogueID))
        {
            m_TextComponent.text = LanguageManager.GetLocalizedText(m_DialogueID);
        }
    }

    private void OnValidate()
    {
        if (m_AutoGetText && m_TextComponent == null)
        {
            m_TextComponent = GetComponent<TMP_Text>();
            if (m_TextComponent == null)
            {
                m_TextComponent = GetComponentInChildren<TMP_Text>();
            }
        }
    }
}