using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Shop Item Set", menuName = "Scriptable Objects/Shop/Shop Item Set")]
public class ItemSetSO : ScriptableObject
{
    [SerializeField] private List<ItemDataSO> m_Items = new List<ItemDataSO>();
    [SerializeField] private ItemDataSO m_DefaultItem = null;

    public IReadOnlyList<ItemDataSO> ItemList => m_Items;
    public ItemDataSO DefaultItem => m_DefaultItem;
}
