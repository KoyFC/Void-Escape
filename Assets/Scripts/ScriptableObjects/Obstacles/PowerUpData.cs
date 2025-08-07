using UnityEngine;

[CreateAssetMenu(fileName = "PowerUpData", menuName = "Scriptable Objects/PowerUpData")]
public class PowerUpData : ObstacleData
{
    #region Variables
    [Header("Power-Up Settings")]
    [SerializeField] private PowerUpType m_PowerUpType;
    #endregion

    #region Properties
    public override ObstacleType ObstacleType => ObstacleType.POWER_UP;

    public PowerUpType PowerUpType => m_PowerUpType;
    #endregion
}
