using UnityEngine;
using DG.Tweening;

public class BlackHoleRotationScript : MonoBehaviour
{
    [SerializeField] private float m_RotationSpeed = 10f;
    private Vector3 m_InitialRotation = Vector3.zero;

    private void Start()
    {
        m_InitialRotation = transform.rotation.eulerAngles;

        transform.DORotate(new Vector3(m_InitialRotation.x, m_InitialRotation.y, m_InitialRotation.z + 360), m_RotationSpeed, RotateMode.FastBeyond360).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
    }
}
