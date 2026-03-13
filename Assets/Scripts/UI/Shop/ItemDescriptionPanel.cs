using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDescriptionPanel : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField, Required, ChildGameObjectsOnly] private GameObject m_SelectedPanel;
    [SerializeField, Required, ChildGameObjectsOnly] private GameObject m_NotSelectedPanel;

    [Header("Description UI Elements")]
    [SerializeField, ChildGameObjectsOnly] private TextMeshProUGUI m_ItemNameText;
    [SerializeField, ChildGameObjectsOnly] private TextMeshProUGUI m_ItemDescriptionText;
    [SerializeField, ChildGameObjectsOnly] private TextMeshProUGUI m_ItemPriceText;
    [SerializeField, ChildGameObjectsOnly] private Image m_ItemIconImage;

    private ItemDataSO m_LastItem = null;

    private void Awake()
    {
        UpdateDescriptionUI(null); // Initialize with no item selected

        LanguageManager.OnLanguageChanged += () => UpdateDescriptionUI(m_LastItem);
    }

    private void OnDestroy()
    {
        LanguageManager.OnLanguageChanged -= () => UpdateDescriptionUI(m_LastItem);
    }

    private void Update()
    {
        if (m_LastItem is ColorDataSO colorData && colorData.IsRainbow && m_ItemIconImage != null)
        {
            m_ItemIconImage.color = Color.HSVToRGB((Time.unscaledTime * 0.2f) % 1f, 1f, 1f);
        }
    }

    public void UpdateDescriptionUI(ItemDataSO item)
    {
        if (item == null)
        {
            if (m_SelectedPanel is not null) m_SelectedPanel?.SetActive(false);
            if (m_NotSelectedPanel is not null) m_NotSelectedPanel?.SetActive(true);
            return;
        }

        m_LastItem = item;

        if (m_SelectedPanel is not null) m_SelectedPanel?.SetActive(true);
        if (m_NotSelectedPanel is not null) m_NotSelectedPanel?.SetActive(false);

        if (m_ItemNameText != null) m_ItemNameText.text = LanguageManager.GetLocalizedItemName(item.ID);
        if (m_ItemDescriptionText != null) m_ItemDescriptionText.text = LanguageManager.GetLocalizedItemDescription(item.ID);
        if (m_ItemIconImage != null)
        {
            UpdateItemIcon(item);
        }

        if (m_ItemPriceText != null)
        {
            if (GameData.IsItemUnlocked(item))
            {
                m_ItemPriceText.text = LanguageManager.GetLocalizedText("SHOPTEXT_UNLOCKED");
                m_ItemPriceText.color = Color.green;
                return;
            }
            else if (item.Price < 0)
            {
                m_ItemPriceText.text = LanguageManager.GetLocalizedText("SHOPTEXT_NOT_FOR_SALE");
            }
            else if (item.Price == 0)
            {
                m_ItemPriceText.text = LanguageManager.GetLocalizedText("SHOPTEXT_FREE");
            }
            else if (item.Price == 1)
            {
                m_ItemPriceText.text = LanguageManager.GetLocalizedText("SHOPTEXT_1_CREDIT");
            }
            else
            {
                m_ItemPriceText.text = $"{item.Price} {LanguageManager.GetLocalizedText("SHOPTEXT_N_CREDITS")}";
            }

            if (item.CanAfford(GameData.Credits))
            {
                m_ItemPriceText.color = Color.green;
            }
            else
            {
                m_ItemPriceText.color = Color.red;
            }
        }
    }

    private void UpdateItemIcon(ItemDataSO item)
    {
        m_ItemIconImage.sprite = item.Icon;

        if (item is ColorDataSO colorData)
        {
            if (!colorData.IsRainbow)
            {
                m_ItemIconImage.color = colorData.Tint;
            }
            // If it is rainbow, the Update() method handles the color assignment to ensure sync.
        }
        else
        {
            m_ItemIconImage.color = Color.white;
        }
    }
}
