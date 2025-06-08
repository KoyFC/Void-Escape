using DG.Tweening;
using UnityEngine;

public class ShieldController : MonoBehaviour
{
    private Vector3 m_TargetScale;

    void Awake()
    {
        m_TargetScale = SpaceshipRegistry.Instance.GetShipSO().ShieldScale;
    }

    void Start()
    {
        transform.localPosition = SpaceshipRegistry.Instance.GetShipSO().ShieldOffset;
    }

    // Methods called from the PlayerItemController
    public void EnableShield()
    {
        transform.DOKill();
        gameObject.SetActive(true);
        transform.DOScale(m_TargetScale, 0.15f).From(Vector3.zero).SetEase(Ease.OutBack);
    }

    public void DisableShield()
    {
        transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBack).OnComplete(() =>
        {
            gameObject.SetActive(false);
        });
    }
}
