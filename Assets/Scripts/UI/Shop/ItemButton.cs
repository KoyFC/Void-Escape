using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Sirenix.OdinInspector;
using System;

public class ItemButton : MonoBehaviour
{
    #region Variables
    [Header("References")]
    private ShopItemSO m_CurrentItem = null;

    [Header("UI Elements")]
    [SerializeField, ChildGameObjectsOnly] private TextMeshProUGUI m_ItemNameText;
    [SerializeField, ChildGameObjectsOnly] private Image m_ItemIcon;

    [Header("Bought Indicator")]
    [SerializeField, ChildGameObjectsOnly] private GameObject m_ItemLockedIndicator;
    private bool m_ItemBought = false;

    [Header("Equipped Indicator")]
    [SerializeField, ChildGameObjectsOnly] private GameObject m_ItemEquippedIndicator;
    #endregion

    #region Properties
    public ShopItemSO CurrentItem
    {
        get => m_CurrentItem;
        set
        {
            m_CurrentItem = value;
            UpdateButtonUI();
        }
    }
    #endregion

    #region Events
    public static event Action<ShopItemSO> OnItemSelected = null;
    #endregion

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => OnItemSelected?.Invoke(m_CurrentItem));
    }

    private void UpdateButtonUI()
    {
        if (m_CurrentItem == null)
        {
            Debug.LogWarning("CurrentItem is null in ItemButton.", this);
            return;
        }

        if (m_ItemNameText != null) m_ItemNameText.text = m_CurrentItem.ItemName;
        if (m_ItemIcon != null) m_ItemIcon.sprite = m_CurrentItem.Icon;

        // TODO: Check if the item is bought and update m_ItemBought accordingly

        if (GameManager.Instance != null)
        {
            m_ItemBought = GameManager.Instance.IsItemUnlocked(m_CurrentItem.Item);
            Debug.Log($"Item bought status for {m_CurrentItem.ItemName}: {m_ItemBought}", this);
        }

        if (m_ItemLockedIndicator != null) m_ItemLockedIndicator.SetActive(!m_ItemBought);

        if (m_ItemEquippedIndicator != null)
        {
            bool isEquipped = CurrentSpaceship.IsCurrentPart(m_CurrentItem.Item);
            m_ItemEquippedIndicator.SetActive(isEquipped);
        }
    }
}
