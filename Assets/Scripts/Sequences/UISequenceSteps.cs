using UnityEngine;
using System.Collections;
using DG.Tweening;
using Sirenix.OdinInspector;

[Title("UI Fade", "Fades the selected UI canvas group to the set alpha value.", TitleAlignments.Centered)]
public class UIFadeStep : SequenceStep
{
    [Header("Target")]
    [SerializeField] private CanvasGroup m_CanvasGroup = null;

    [Header("Fade Settings")]
    [SerializeField] private float m_FadeDuration = 1.0f;
    [SerializeField, Range(0f, 1f)] private float m_StartAlpha = 1f;
    [SerializeField, Range(0f, 1f)] private float m_TargetAlpha = 0f;
    [SerializeField] private Ease m_FadeEase = Ease.InOutQuad;
    [SerializeField] private bool m_IgnoreTimeScale = true;

    [Header("Completion")]
    [SerializeField] private bool m_WaitForCompletion = true;

    public override IEnumerator Run(SequenceController controller)
    {
        if (m_CanvasGroup == null)
        {
            Debug.LogError("CanvasGroup is not assigned in UIFadeStep.", controller);
            yield break;
        }

        Tween fade = m_CanvasGroup.DOFade(m_TargetAlpha, m_FadeDuration).From(m_StartAlpha).SetEase(m_FadeEase).SetUpdate(m_IgnoreTimeScale);

        if (m_WaitForCompletion) yield return fade.WaitForCompletion();
    }
}