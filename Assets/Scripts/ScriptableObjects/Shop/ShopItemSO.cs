using UnityEngine;

[CreateAssetMenu(fileName = "Shop Item", menuName = "Scriptable Objects/Shop/Shop Item")]
public class ShopItemSO : ScriptableObject
{
    #region Variables
    [Header("Item Details")]
    [SerializeField] private string m_ItemName = "Item Name";
    [SerializeField] private Sprite m_ItemIcon = null;
    [SerializeField, TextArea(10, 30)] private string m_ItemDescription = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.";

    [Header("Item Cost")]
    [SerializeField] private int m_ItemPrice = 0;
    #endregion

    #region Properties
    public string ItemName => m_ItemName;
    public Sprite Icon => m_ItemIcon;
    public string ItemDescription => m_ItemDescription;
    #endregion
}
