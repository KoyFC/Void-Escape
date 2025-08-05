using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using Sirenix.OdinInspector;

[Title("Wait for Seconds", "Pauses the sequence for a specified duration", TitleAlignments.Centered)]
public class WaitForSecondsStep : SequenceStep
{
    [SerializeField] private float m_WaitTime = 1f;

    public override IEnumerator Run(SequenceController controller)
    {
        yield return new WaitForSeconds(m_WaitTime);
    }
}

[Title("Invoke Event", "Triggers a UnityEvent when executed", TitleAlignments.Centered)]
public class InvokeEventStep : SequenceStep
{
    [SerializeField] private UnityEvent m_Event = null;

    public override IEnumerator Run(SequenceController controller)
    {
        m_Event?.Invoke();
        yield return null;
    }
}

[Title("Set Animator Parameter", "Sets a parameter value on an Animator component", TitleAlignments.Centered)]
public class SetAnimatorParameterStep : SequenceStep
{
    private enum ParameterType
    {
        Trigger,
        Bool,
        Integer,
        Float
    }

    [SerializeField] private Animator m_Animator = null;

    [Space, SerializeField, EnumButtons] private ParameterType m_Type = ParameterType.Trigger;
    [Space, SerializeField] private string m_ParameterName = string.Empty;
    [ShowIf("@m_Type == ParameterType.Bool"), SerializeField] private bool m_BoolValue;
    [ShowIf("@m_Type == ParameterType.Integer"), SerializeField] private int m_IntValue;
    [ShowIf("@m_Type == ParameterType.Float"), SerializeField] private float m_FloatValue;

    public override IEnumerator Run(SequenceController controller)
    {
        if (m_Animator == null) yield break;

        switch (m_Type)
        {
            case ParameterType.Trigger:
                m_Animator.SetTrigger(m_ParameterName);
                break;
            case ParameterType.Bool:
                m_Animator.SetBool(m_ParameterName, m_BoolValue);
                break;
            case ParameterType.Integer:
                m_Animator.SetInteger(m_ParameterName, m_IntValue);
                break;
            case ParameterType.Float:
                m_Animator.SetFloat(m_ParameterName, m_FloatValue);
                break;
        }

        yield return null;
    }
}