using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Shop Item Set", menuName = "Scriptable Objects/Shop/Shop Item Set")]
public class ShopItemSetSO : ScriptableObject
{
    [SerializeField] private List<ShopItemSO> m_Items = new List<ShopItemSO>();
    [SerializeField] private ShopItemSO m_DefaultItem = null;

    public IReadOnlyList<ShopItemSO> ItemList => m_Items;
    public ShopItemSO DefaultItem => m_DefaultItem;
}
