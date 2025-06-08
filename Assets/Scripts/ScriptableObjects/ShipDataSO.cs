using UnityEngine;

[CreateAssetMenu(fileName = "Ship Data", menuName = "Scriptable Objects/Ship Data", order = 1)]
public class ShipDataSO : ItemDataSO
{
    [SerializeField] private ShipType m_ShipType;

    public override ItemType Type => ItemType.Ship;
    public override int ID => (int)m_ShipType;
}