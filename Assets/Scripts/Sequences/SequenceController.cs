using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;

public class SequenceController : MonoBehaviour
{
    private Coroutine m_SequenceCoroutine = null;
    private static List<SequenceController> m_PlayingSequences = new List<SequenceController>();

    [Header("Sequence Settings")]
    [SerializeField] private bool m_PlayOnStart = true;
    [Tooltip("If any of the sequences in this list are currently playing, this sequence will not be played.")]
    [SerializeField] private SequenceController[] m_WillNotPlayWith = null;

    [Space, SerializeField, Min(0f)] private float m_StartDelay = 0f;

    [Space, SerializeField] private bool m_Loop = false;

    [Tooltip("Number of times the sequence will be executed. -1 for infinite loops.")]
    [ShowIf("@m_Loop == true"), SerializeField, Min(-1)] private int m_LoopCount = 1;

    [Header("Sequence Steps")]
    [SerializeField] private UnityEvent OnSequenceStart = null;

    [Space, SerializeReference, HideReferenceObjectPicker]
    public List<SequenceStep> m_Steps = new(); // NEEDS to be a PUBLIC SERIALIZE REFERENCE for it to not reset on reload

    [Tooltip("This event is invoked when the sequence ends. It is not invoked if the sequence is stopped manually nor if the sequence loops.")]
    [Space, SerializeField, HideIf("@m_Loop == true && m_LoopCount < 0")] private UnityEvent OnSequenceEnd = null;

    public bool IsPlaying => m_SequenceCoroutine != null;  

    private void Awake()
    {
        if (m_PlayingSequences.Count != 0) m_PlayingSequences = new List<SequenceController>();
    }

    private void Start()
    {
        if (m_PlayOnStart)
        {
            Play();
        }
    }

    [Button("Play Sequence")]
    public void Play()
    {
        if (m_WillNotPlayWith != null && m_WillNotPlayWith.Length > 0)
        {
            foreach (var sequence in m_WillNotPlayWith)
            {
                if (sequence != null && sequence.IsPlaying)
                {
                    Debug.Log($"Sequence {name} is mutually exclusive with {sequence.name}. Not playing.");
                    return;
                }
            }
        }

        if (m_PlayingSequences.Contains(this)) return; // Prevents playing the same sequence multiple times

        m_PlayingSequences.Add(this);

        if (m_SequenceCoroutine != null) StopCoroutine(m_SequenceCoroutine);

        m_SequenceCoroutine = StartCoroutine(RunSequence());
        OnSequenceStart?.Invoke();
    }

    public void Kill(bool doOnSequenceEnd = false)
    {
        if (m_SequenceCoroutine == null) return; // Nothing to kill

        if (m_PlayingSequences.Contains(this)) m_PlayingSequences.Remove(this);

        if (m_SequenceCoroutine != null)
        {
            StopCoroutine(m_SequenceCoroutine);
            m_SequenceCoroutine = null;
        }

        if (doOnSequenceEnd)
        {
            OnSequenceEnd?.Invoke();
        }
    }

    public void KillAll()
    {
        for (int i = m_PlayingSequences.Count - 1; i >= 0; i--)
        {
            m_PlayingSequences[i].Kill(true);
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

        if (m_PlayingSequences.Contains(this)) m_PlayingSequences.Remove(this);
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