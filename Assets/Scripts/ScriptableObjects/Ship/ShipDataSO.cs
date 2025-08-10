using UnityEngine;
using Sirenix.OdinInspector;

[CreateAssetMenu(fileName = "Ship Data", menuName = "Scriptable Objects/Ship Data", order = 1)]
public class ShipDataSO : ItemDataSO
{
    #region Variables
    [Header("Ship Data")]
    [BoxGroup("Ship Data", order: 0), SerializeField] private GameObject m_Prefab = null;
    [BoxGroup("Ship Data"), SerializeField] private Vector3 m_SpawnOffset = Vector3.zero;

    [Header("Shield Settings")]
    [BoxGroup("Ship Data"), SerializeField] private Vector3 m_ShieldOffset = Vector3.zero;
    [BoxGroup("Ship Data"), SerializeField] private Vector3 m_ShieldScale = Vector3.one;
    #endregion

    #region Properties
    public override ItemType Type => ItemType.Ship;
    public GameObject Prefab => m_Prefab;
    public Vector3 SpawnOffset => m_SpawnOffset;

    public Vector3 ShieldOffset => m_ShieldOffset;
    public Vector3 ShieldScale => m_ShieldScale;
    #endregion
}