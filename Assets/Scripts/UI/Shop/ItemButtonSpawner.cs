using System;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

public class ItemButtonSpawner : MonoBehaviour
{
    #region Variables
    [Header("Parent Transform")]
    [Tooltip("The parent transform to which the upgrade buttons will be added. If not set, the buttons will be instantiated under as children of this GameObject.")]
    [SerializeField] private Transform m_ParentTransform;

    [Header("Items")]
    [SerializeField, Required] private ItemButton m_ItemButtonPrefab;
    private List<ItemButton> m_AllItemButtons = new List<ItemButton>();
    // This dictionary contains the item set as key and a list of buttons for that item set as value.
    private Dictionary<ShopItemSetSO, List<ItemButton>> m_ItemSetButtons = new Dictionary<ShopItemSetSO, List<ItemButton>>();
    #endregion

    #region Events
    public static event Action<ShopItemSO> OnEquippedItemActivated = null;
    #endregion

    public void SetItemList(ShopItemSetSO itemSet)
    {
        if (itemSet == null)
        {
            Debug.LogWarning("Item list is null in ItemButtonSpawner.", this);
            return;
        }

        SetCurrentItemButtons(itemSet);
    }

    private void SetCurrentItemButtons(ShopItemSetSO itemSet)
    {
        // Disable all previous buttons
        DisableItemButtons();

        // Activate only the ones for the current item set and instantiate new ones if necessary
        if (m_ItemSetButtons.TryGetValue(itemSet, out List<ItemButton> buttonList))
        {
            foreach (var button in buttonList)
            {
                if (button != null)
                {
                    button.gameObject.SetActive(true);

                    if (CurrentSpaceship.IsCurrentPart(button.CurrentItem.Item))
                    {
                        OnEquippedItemActivated?.Invoke(button.CurrentItem);
                    }
                }
            }
        }
        else
        {
            SpawnItemButtons(itemSet);
        }
    }
    
    private void DisableItemButtons()
    {
        foreach (var button in m_AllItemButtons)
        {
            if (button != null)
            {
                button.gameObject.SetActive(false);
            }
        }
    }

    private void SpawnItemButtons(ShopItemSetSO itemSet)
    {
        Transform parentTransform = m_ParentTransform != null ? m_ParentTransform : transform;

        if (!m_ItemSetButtons.ContainsKey(itemSet))
        {
            m_ItemSetButtons.Add(itemSet, new List<ItemButton>(itemSet.ItemList.Count));
        }

        foreach (ShopItemSO item in itemSet.ItemList)
        {
            if (item == null)
            {
                Debug.LogWarning("Found a null value for an ItemSO in ItemButtonSpawner.", this);
                continue;
            }

            ItemButton button = Instantiate(m_ItemButtonPrefab, parentTransform);
            button.CurrentItem = item; // This operation will call UpdateButtonUI in ItemButton
            button.gameObject.name = item.ItemName + " Button"; // Set a unique name for the button

            m_AllItemButtons.Add(button);
            m_ItemSetButtons[itemSet].Add(button);

            if (CurrentSpaceship.IsCurrentPart(item.Item))
            {
                OnEquippedItemActivated?.Invoke(item);
            }
        }
    }
}
