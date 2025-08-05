using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using DG.Tweening;
using System.Collections.Generic;

public abstract class SequenceStep
{
    public abstract IEnumerator Run(SequenceController controller);
}

public class WaitStep : SequenceStep
{
    [SerializeField] private float m_WaitTime = 1f;

    public override IEnumerator Run(SequenceController controller)
    {
        yield return new WaitForSeconds(m_WaitTime);
    }
}

public class ExecuteActionStep : SequenceStep
{
    [SerializeField] private UnityEvent m_Action;

    public override IEnumerator Run(SequenceController controller)
    {
        m_Action?.Invoke();
        yield return null;
    }
}

public class MoveToPositionStep : SequenceStep
{
    [SerializeField] private Transform m_Target;
    [SerializeField] private Vector3 m_Destination;
    [SerializeField] private float m_MoveTime = 1f;
    [SerializeField] private Ease m_EaseType = Ease.Linear;
    [SerializeField] private bool m_TimescaleIndependent = false;

    [SerializeField] private bool m_WaitForCompletion = true;

    public override IEnumerator Run(SequenceController controller)
    {
        if (m_Target == null) yield break;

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

public class MoveToTransformStep : SequenceStep
{
    [SerializeField] private Transform m_Target;
    [SerializeField] private Transform m_Destination;
    [SerializeField] private float m_MoveTime = 1f;
    [SerializeField] private Ease m_MovementEaseType = Ease.Linear;
    [SerializeField] private Ease m_RotationEaseType = Ease.Linear;
    [SerializeField] private bool m_TimescaleIndependent = false;

    [SerializeField] private bool m_WaitForCompletion = true;

    public override IEnumerator Run(SequenceController controller)
    {
        if (m_Target == null || m_Destination == null) yield break;
        
        m_Target.DOMove(m_Destination.position, m_MoveTime).SetEase(m_MovementEaseType).SetUpdate(m_TimescaleIndependent);
        m_Target.DORotate(m_Destination.rotation.eulerAngles, m_MoveTime).SetEase(m_RotationEaseType).SetUpdate(m_TimescaleIndependent);

        yield return m_WaitForCompletion ? new WaitForSeconds(m_MoveTime) : null;
    }
}