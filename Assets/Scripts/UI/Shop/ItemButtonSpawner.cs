using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections.Generic;

public class ItemButtonSpawner : MonoBehaviour
{
    #region Variables
    [Header("Parent Transform")]
    [Tooltip("The parent transform to which the upgrade buttons will be added. If not set, the buttons will be instantiated under as children of this GameObject.")]
    [SerializeField] private Transform m_ParentTransform;

    [Header("Items")]
    [SerializeField, Required] private ItemButton m_ItemButtonPrefab;
    private List<ShopItemSO> m_ItemList = new List<ShopItemSO>();
    private List<ItemButton> m_ItemButtons = new List<ItemButton>();
    #endregion

    public void SetItemList(IReadOnlyList<ShopItemSO> itemList)
    {
        if (itemList == null)
        {
            Debug.LogWarning("Item list is null in ItemButtonSpawner.", this);
            return;
        }

        m_ItemList.Clear();
        m_ItemList.AddRange(itemList);

        SpawnItemButtons();
    }

    private void SpawnItemButtons()
    {
        DestroyItemButtons(); // We clear existing buttons before spawning new ones since we re-use the UI container

        Transform parentTransform = m_ParentTransform != null ? m_ParentTransform : transform;

        foreach (ShopItemSO item in m_ItemList)
        {
            if (item == null)
            {
                Debug.LogWarning("Found a null value for an ItemSO in ItemButtonSpawner.", this);
                continue;
            }

            ItemButton button = Instantiate(m_ItemButtonPrefab, parentTransform);
            button.CurrentItem = item; // This operation will call UpdateUI in ItemButton
            button.gameObject.name = item.ItemName + " Button"; // Set a unique name for the button

            m_ItemButtons.Add(button);
        }
    }
    
    private void DestroyItemButtons()
    {
        foreach (var button in m_ItemButtons)
        {
            if (button != null)
            {
                Destroy(button.gameObject);
            }
        }

        m_ItemButtons.Clear();
    }
}
