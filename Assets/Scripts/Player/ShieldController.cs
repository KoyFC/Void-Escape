using DG.Tweening;
using UnityEngine;

public class ShieldController : MonoBehaviour
{
    [System.Serializable]
    public struct ShieldAttributes
    {
        public ShipType type;
        public Vector3 scale;
    }

    [SerializeField] private ShieldAttributes[] m_ShieldConfigurations;

    private ShipType m_CurrentShipType;
    private Vector3 m_TargetScale;

    void Awake()
    {
        m_CurrentShipType = GameManager.Instance.m_CurrentSpaceShip.shipType;

        AdjustShieldScale();
    }

    void OnEnable()
    {
        transform.DOScale(m_TargetScale, 0.15f).From(Vector3.zero).SetEase(Ease.OutBack);
    }

    void AdjustShieldScale()
    {
        foreach (ShieldAttributes shieldConfig in m_ShieldConfigurations)
        {
            if (shieldConfig.type == m_CurrentShipType)
            {
                m_TargetScale = shieldConfig.scale;
                break;
            }
        }
    }

    public void DisableShield()
    {
        transform.DOScale(Vector3.zero, 0.15f).SetEase(Ease.InBack).OnComplete(() =>
        {
            gameObject.SetActive(false);
        });
    }
}
