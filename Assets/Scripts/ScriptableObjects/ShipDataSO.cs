using UnityEngine;

[CreateAssetMenu(fileName = "Ship Data", menuName = "Scriptable Objects/Ship Data", order = 1)]
public class ShipDataSO : ItemDataSO
{
    #region Variables
    [Header("Ship Data")]
    [SerializeField] private ShipType m_ShipType = ShipType.BIRD;
    [SerializeField] private GameObject m_Prefab = null;
    [SerializeField] private Vector3 m_SpawnOffset = Vector3.zero;

    [Header("Shield Settings")]
    [SerializeField] private Vector3 m_ShieldOffset = Vector3.zero;
    [SerializeField] private Vector3 m_ShieldScale = Vector3.one;
    // [SerializeField] private Sprite m_ShipSprite = null;
    #endregion

    #region Properties
    public override int ID => (int)m_ShipType;

    public override ItemType Type => ItemType.Ship;
    public ShipType ShipType => m_ShipType;
    public GameObject Prefab => m_Prefab;
    public Vector3 SpawnOffset => m_SpawnOffset;

    public Vector3 ShieldOffset => m_ShieldOffset;
    public Vector3 ShieldScale => m_ShieldScale;
    #endregion
}