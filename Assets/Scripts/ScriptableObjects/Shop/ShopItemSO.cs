using UnityEngine;

[CreateAssetMenu(fileName = "Shop Item", menuName = "Scriptable Objects/Shop/Shop Item")]
public class ShopItemSO : ScriptableObject
{
    #region Variables
    [Header("Item Details")]
    [SerializeField] private ItemDataSO m_Item;
    [SerializeField] private string m_ItemName = "Item Name";
    [SerializeField] private Sprite m_ItemIcon;
    [SerializeField, TextArea(10, 30)] private string m_ItemDescription = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.";

    [Header("Item Cost")]
    [SerializeField, Min(0)] private int m_ItemPrice = 0;
    #endregion

    #region Properties
    public ItemDataSO Item => m_Item;
    public string ItemName => m_ItemName;
    public Sprite Icon => m_ItemIcon;
    public string ItemDescription => m_ItemDescription;

    public int Price => m_ItemPrice;
    #endregion

    #region Methods
    public bool CanAfford(int availableCredits)
    {
        return availableCredits >= m_ItemPrice;
    }
    #endregion
}
