using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;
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

[Title("Wait Until (-)", "Pauses the sequence until a given value is true\nThe value getter must be implemented as an IWaitable or IMultiWaitable interface", TitleAlignments.Centered)]
public class WaitUntilConditionStep : SequenceStep
{
    [Required, SerializeField, ValidateInput("ValidateWaitableScript", "The selected script must implement IWaitable or IMultiWaitable interface. The currently selected script is not valid.\nThe sequence will skip this step.")]
    private MonoBehaviour m_WaitableScript = null;
    
    [SerializeField, ShowIf("@IsMultiWaitable()"), ValueDropdown("GetWaitableKeys")]
    private string m_WaitableKey = string.Empty;

    private bool ValidateWaitableScript(MonoBehaviour script)
    {
        return script == null || script is IWaitable || script is IMultiWaitable;
    }
    
    private bool IsMultiWaitable()
    {
        return m_WaitableScript != null && m_WaitableScript is IMultiWaitable;
    }
    
    private IEnumerable<string> GetWaitableKeys()
    {
        if (m_WaitableScript is IMultiWaitable multiWaitable)
        {
            return multiWaitable.GetWaitableKeys();
        }
        return new string[0];
    }

    public override IEnumerator Run(SequenceController controller)
    {
        if (m_WaitableScript == null) yield break;
        
        if (m_WaitableScript is IWaitable waitable)
        {
            yield return new WaitUntil(() => waitable.WaitableValue);
        }
        else if (m_WaitableScript is IMultiWaitable multiWaitable && !string.IsNullOrEmpty(m_WaitableKey))
        {
            yield return new WaitUntil(() => multiWaitable.GetWaitableValue(m_WaitableKey));
        }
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

    [Required, SerializeField] private Animator m_Animator = null;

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