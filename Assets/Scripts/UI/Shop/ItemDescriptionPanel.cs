using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Sirenix.OdinInspector;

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

    private void Awake()
    {
        UpdateDescriptionUI(null); // Initialize with no item selected
    }

    public void UpdateDescriptionUI(ShopItemSO item)
    {
        if (item == null)
        {
            m_SelectedPanel.SetActive(false);
            m_NotSelectedPanel.SetActive(true);
            return;
        }

        m_SelectedPanel.SetActive(true);
        m_NotSelectedPanel.SetActive(false);

        if (m_ItemNameText != null) m_ItemNameText.text = item.ItemName;
        if (m_ItemDescriptionText != null) m_ItemDescriptionText.text = item.ItemDescription;
        if (m_ItemPriceText != null) m_ItemPriceText.text = item.Price.ToString() + " Credits";
        if (m_ItemIconImage != null) m_ItemIconImage.sprite = item.Icon;
    }
}
