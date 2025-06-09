using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;

public class PlayerItemController : MonoBehaviour
{
    #region Variables
    private PlayerController m_PlayerController = null;
    private PlayerShootingScript m_PlayerShooting = null;
    private ShieldController m_Shield = null;

    private Coroutine m_NoCooldownCoroutine = null;
    private Coroutine m_ShieldCoroutine = null;
    private Coroutine m_SlowMoCoroutine = null;
    private Coroutine m_ScoreMultiplierCoroutine = null;

    private List<float> m_ScoreMultiplierTimers = new();
    #endregion

    #region Events
    public static event Action<float> OnNoCooldwnTimeChanged;
    public static event Action<float> OnShieldTimeChanged;
    public static event Action<float> OnSlowMoTimeChanged;
    public static event Action<int> OnScoreMultiplierChanged;
    public static event Action<float> OnScoreMultiplierTimeChanged;
    #endregion

    #region Unity Methods
    void Start()
    {
        m_PlayerController = GetComponent<PlayerController>();
        m_PlayerShooting = m_PlayerController.PlayerShooting;
    }

    private void OnEnable()
    {
        ObstacleController.OnItemCollected += HandleItemCollected;
    }

    private void OnDisable()
    {
        ObstacleController.OnItemCollected -= HandleItemCollected;
    }
    #endregion

    #region Item Collection
    private void HandleItemCollected(PowerUpType type)
    {
        // In some of them we account for Time.timeScale, but in others we don't. This is intentional.
        switch (type)
        {
            case PowerUpType.NO_FIRE_COOLDOWN:
                if (m_NoCooldownCoroutine != null) StopCoroutine(m_NoCooldownCoroutine);
                m_NoCooldownCoroutine = StartCoroutine(NoFireCooldown(7.5f));
                break;

            case PowerUpType.SHIELD:
                if (m_ShieldCoroutine != null) StopCoroutine(m_ShieldCoroutine);
                m_ShieldCoroutine = StartCoroutine(SpawnShield(10f));
                break;

            case PowerUpType.SLOW_MO:
                if (m_SlowMoCoroutine != null) StopCoroutine(m_SlowMoCoroutine);
                m_SlowMoCoroutine = StartCoroutine(SlowMo(10f));
                break;

            case PowerUpType.SCORE_MULTIPLIER:
                if (m_ScoreMultiplierCoroutine != null) StopCoroutine(m_ScoreMultiplierCoroutine);
                m_ScoreMultiplierCoroutine = StartCoroutine(ScoreMultiplier(10f));
                break;
        }
    }
    #endregion

    #region PowerUp Coroutines
    private IEnumerator NoFireCooldown(float duration)
    {
        Debug.Log("No fire cooldown activated");
        m_PlayerShooting.m_CurrentFireRate = 0.005f;

        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            while (InGameManager.Instance.IsGamePaused()) yield return null; // Wait until the game is unpaused

            elapsedTime += Time.unscaledDeltaTime;
            OnNoCooldwnTimeChanged?.Invoke(duration - elapsedTime);
            yield return null;
        }

        m_PlayerShooting.m_CurrentFireRate = m_PlayerShooting.m_UnmodifiedCurrentFireRate;
    }

    private IEnumerator SpawnShield(float duration)
    {
        Debug.Log("Shield activated");
        if (m_Shield == null)
        {
            m_Shield = Instantiate(InGameManager.Instance.m_ShieldPrefab, transform.position, Quaternion.identity).GetComponent<ShieldController>();
            m_Shield.transform.SetParent(transform);
            m_Shield.EnableShield();
        }
        else if (!m_Shield.gameObject.activeSelf)
        {
            m_Shield.gameObject.SetActive(true);
            m_Shield.EnableShield();
        }

        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            // This one doesn't need to check for the game paused since it uses normal deltaTime instead of unscaledDeltaTime
            elapsedTime += Time.deltaTime;
            OnShieldTimeChanged?.Invoke(duration - elapsedTime);
            yield return null;
        }

        m_Shield.DisableShield();
    }

    private IEnumerator SlowMo(float duration)
    {
        Time.timeScale = 0.33f;

        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            while (InGameManager.Instance.IsGamePaused()) yield return null; // THIS ONE ESPECIALLY CAN BREAK THE PAUSE MENU

            elapsedTime += Time.unscaledDeltaTime;
            OnSlowMoTimeChanged?.Invoke(duration - elapsedTime);
            yield return null;
        }

        Time.timeScale = 1f;
    }

    // Coroutine that doesn't need events since it has no associated UI element
    // It also doesn't need to check for the game paused for the same reason as the SlowMo coroutine
    private IEnumerator ScoreMultiplier(float duration)
    {
        m_ScoreMultiplierTimers.Add(duration);

        InGameManager.Instance.MultiplyScoreMultiplier(2);
        OnScoreMultiplierChanged?.Invoke(InGameManager.Instance.ScoreMultiplier);

        while (true)
        {
            for (int i = m_ScoreMultiplierTimers.Count - 1; i >= 0; i--)
            {
                float timer = m_ScoreMultiplierTimers[i];
                if (timer <= 0f)
                {
                    m_ScoreMultiplierTimers.RemoveAt(i);
                    InGameManager.Instance.MultiplyScoreMultiplier(0.5f);
                    OnScoreMultiplierChanged?.Invoke(InGameManager.Instance.ScoreMultiplier);
                    continue;
                }
                else
                {
                    m_ScoreMultiplierTimers[i] -= Time.deltaTime;
                }
            }
            
            if (m_ScoreMultiplierTimers.Count == 0) break;
            
            OnScoreMultiplierTimeChanged?.Invoke(m_ScoreMultiplierTimers[0]);
            yield return null;
        }
    }
    #endregion
}
