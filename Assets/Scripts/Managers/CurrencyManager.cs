using System;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    #region Variables
    private static CurrencyManager m_Instance = null;
    public static CurrencyManager Instance => m_Instance;

    [SerializeField] int m_StartingCredits = 120;
    public int Credits { get; private set; } = 0;
    #endregion

    #region Events
    public event Action<int> OnCreditsChanged;
    #endregion

    #region Unity Methods
    private void Awake()
    {
        if (m_Instance == null)
        {
            m_Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        ResetCredits();
    }
    #endregion

    #region Credit Methods
    // Method called in the awake function of this script and in the GameManager script to reset Player Data
    public void ResetCredits()
    {
        SetCredits(m_StartingCredits);
    }

    public void SetCredits(int amount)
    {
        Credits = amount;
        OnCreditsChanged?.Invoke(Credits);
    }

    public void AddCredits(int amount)
    {
        Credits += amount;
        OnCreditsChanged?.Invoke(Credits);
    }

    public void RemoveCredits(int amount)
    {
        Credits -= amount;
        OnCreditsChanged?.Invoke(Credits);
    }
    #endregion
}