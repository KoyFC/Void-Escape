using UnityEngine;
using System.Collections;
using DG.Tweening;

public class PlayerHealthScript : MonoBehaviour
{
    #region Variables
    private PlayerMovementScript m_PlayerMovement = null;

    private bool m_Hit = false;
    private float m_HitDisplacement = 5.5f;
    private Vector3 m_PunchVector = Vector3.zero;
    private float m_HitDuration = 0.075f;
    #endregion

    #region Properties
    public bool Hit => m_Hit;
    #endregion

    #region Initialization
    public void Initialize(PlayerController playerController)
    {
        m_PlayerMovement = playerController.PlayerMovement;
        
        m_PunchVector = new Vector3(0, 0, -m_HitDisplacement);
    }
    #endregion

    #region Collision
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            StartCoroutine(HitCoroutine());
        }
    }

    private IEnumerator HitCoroutine()
    {
        m_Hit = true;
        m_PlayerMovement.SetCanMove(false);
        m_PlayerMovement.PauseAllTweens();

        // Use DOPunchPosition to punch backwards in the Z axis
        yield return m_PlayerMovement.PlayerShakeObject.DOPunchPosition(m_PunchVector, m_HitDuration * 2f, 1, 0).WaitForCompletion();
        m_PlayerMovement.SetCanMove(true);
        m_PlayerMovement.ResumeAllTweens();

        // We wait a frame to reset the hit state for the movement script to properly handle the next movement (returning to the previous position)
        yield return null;
        m_Hit = false;
    }
    #endregion
}
