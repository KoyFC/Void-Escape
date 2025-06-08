using UnityEngine;

[CreateAssetMenu(fileName = "Ship Data", menuName = "Scriptable Objects/Ship Data", order = 1)]
public class ShipDataSO : ItemDataSO
{
    [Header("Ship Data")]
    [SerializeField] private ShipType m_ShipType = ShipType.BIRD;
    [SerializeField] private GameObject m_Prefab = null;
    // [SerializeField] private Sprite m_ShipSprite = null;

    public override int ID => (int)m_ShipType;

    public override ItemType Type => ItemType.Ship;
    public ShipType ShipType => m_ShipType;
    public GameObject Prefab => m_Prefab;
}