using UnityEngine;

[CreateAssetMenu(fileName = "Ship Data", menuName = "Scriptable Objects/Ship Data", order = 1)]
public class ShipDataSO : ItemDataSO
{
    [Header("Ship Data")]
    [SerializeField] private ShipType m_ShipType = ShipType.BIRD;

    public override int ID => (int)m_ShipType;

    public override ItemType Type => ItemType.Ship;
    public ShipType ShipType => m_ShipType;
}