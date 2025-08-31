using UnityEngine;
using System.Collections;
using DG.Tweening;
using Sirenix.OdinInspector;

[Title("Move to Position", "Moves a transform to a specific world position", TitleAlignments.Centered)]
public class MoveToPositionStep : SequenceStep
{
    [SerializeField] private Transform m_Target;
    [SerializeField] private Vector3 m_Destination;
    [SerializeField] private bool m_AccountShipOffset = false;
    [SerializeField] private float m_MoveTime = 1f;
    [SerializeField] private Ease m_EaseType = Ease.Linear;
    [SerializeField] private bool m_TimescaleIndependent = false;

    [SerializeField] private bool m_WaitForCompletion = true;

    public override IEnumerator Run(SequenceController controller)
    {
        if (m_Target == null) yield break;

        if (m_AccountShipOffset) m_Destination += CurrentSpaceship.ShipDataSO.SpawnOffset;

        if (m_WaitForCompletion)
        {
            yield return m_Target.DOMove(m_Destination, m_MoveTime).SetEase(m_EaseType).SetUpdate(m_TimescaleIndependent).WaitForCompletion();
        }
        else
        {
            m_Target.DOMove(m_Destination, m_MoveTime).SetEase(m_EaseType).SetUpdate(m_TimescaleIndependent);
            yield return null;
        }
    }
}

[Title("Move to Transform", "Moves and rotates a transform to match another transform", TitleAlignments.Centered)]
public class MoveToTransformStep : SequenceStep
{
    [SerializeField] private Transform m_Target;
    [SerializeField] private Transform m_Destination;
    [SerializeField] private bool m_AccountShipOffset = false;
    [SerializeField] private float m_MoveTime = 1f;
    [SerializeField] private Ease m_MovementEaseType = Ease.Linear;
    [SerializeField] private Ease m_RotationEaseType = Ease.Linear;
    [SerializeField] private bool m_TimescaleIndependent = false;

    [SerializeField] private bool m_WaitForCompletion = true;

    public override IEnumerator Run(SequenceController controller)
    {
        if (m_Target == null || m_Destination == null) yield break;

        Vector3 offset = m_AccountShipOffset ? CurrentSpaceship.ShipDataSO.SpawnOffset : Vector3.zero;
        
        m_Target.DOMove(m_Destination.position + offset, m_MoveTime).SetEase(m_MovementEaseType).SetUpdate(m_TimescaleIndependent);
        // m_Target.DORotate(m_Destination.rotation.eulerAngles, m_MoveTime).SetEase(m_RotationEaseType).SetUpdate(m_TimescaleIndependent);

        yield return m_WaitForCompletion ? new WaitForSeconds(m_MoveTime) : null;
    }
}
