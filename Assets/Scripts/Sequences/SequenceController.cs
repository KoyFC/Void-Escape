using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;

public class SequenceController : MonoBehaviour
{
    [Header("Sequence Settings")]
    [SerializeField] private bool m_PlayOnAwake = true;

    [Space, SerializeField, Min(0f)] private float m_StartDelay = 0f;

    [Space, SerializeField] private bool m_Loop = false;

    [Tooltip("Number of times the sequence will be executed. -1 for infinite loops.")]
    [ShowIf("@m_Loop == true"), SerializeField, Min(-1)] private int m_LoopCount = 1;

    [Header("Sequence Steps")]
    [SerializeReference] private List<SequenceStep> m_Steps = new();
    [Space, SerializeField] private UnityEvent OnSequenceEnd;

    private Coroutine m_SequenceCoroutine;

    private void Start()
    {
        if (m_PlayOnAwake)
        {
            Play();
        }
    }

    public void Play()
    {
        if (m_SequenceCoroutine != null) StopCoroutine(m_SequenceCoroutine);

        m_SequenceCoroutine = StartCoroutine(RunSequence());
    }

    public void Stop()
    {
        if (m_SequenceCoroutine != null)
        {
            StopCoroutine(m_SequenceCoroutine);
            m_SequenceCoroutine = null;
        }
    }

    private IEnumerator RunSequence()
    {
        if (m_StartDelay > 0) yield return new WaitForSeconds(m_StartDelay);

        if (!m_Loop)
        {
            yield return RunSequenceSteps();
        }
        else
        {
            int loops = 0;

            while (m_LoopCount < 0 || loops < m_LoopCount)
            {
                yield return RunSequenceSteps();
                loops++;
            }
        }

        OnSequenceEnd?.Invoke();
        m_SequenceCoroutine = null;
    }

    private IEnumerator RunSequenceSteps()
    {
        foreach (var step in m_Steps)
        {
            if (step != null)
            {
                yield return step.Run(this);
            }
        }
    }
}