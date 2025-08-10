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

        if (m_ItemPriceText != null)
        {
            if (item.Price <= 0)
                m_ItemPriceText.text = "Free";
            else if (item.Price == 1)
                m_ItemPriceText.text = "1 Credit";
            else
                m_ItemPriceText.text = item.Price.ToString() + " Credits";

            if (item.CanAfford(CurrencyManager.Instance.Credits))
                m_ItemPriceText.color = Color.green;
            else
                m_ItemPriceText.color = Color.red;
        }

        if (m_ItemIconImage != null) m_ItemIconImage.sprite = item.Icon;
    }
}
