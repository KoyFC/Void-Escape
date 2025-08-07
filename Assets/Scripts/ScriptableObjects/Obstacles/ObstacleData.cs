using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "ObstacleData", menuName = "Scriptable Objects/ObstacleData")]
public abstract class ObstacleData : ScriptableObject
{
    #region Variables
    [Header("Obstacle settings")]
    [SerializeField] private float m_LifeTime = 5f;

    [Header("Speed")]
    [SerializeField, MinMaxSlider(0f, 100f, true)] private Vector2 m_SpeedRange = new Vector2(20, 60f);

    [Header("Rotation")]
    [SerializeField, MinMaxSlider(0f, 720f, true)] private Vector2 m_RotationSpeedRange = new Vector2(0f, 360f);
    #endregion

    #region Properties
    public abstract ObstacleType ObstacleType { get; }
    public float LifeTime => m_LifeTime;

    public float MinSpeed => m_SpeedRange.x;
    public float MaxSpeed => m_SpeedRange.y;
    public float MinRotationSpeed => m_RotationSpeedRange.x;
    public float MaxRotationSpeed => m_RotationSpeedRange.y;

    #endregion
}

#region Structures
public enum ObstacleType
{
    ASTEROID,
    POWER_UP
}

public enum PowerUpType
{
    NO_FIRE_COOLDOWN,
    SHIELD,
    SLOW_MO,
    SCORE_MULTIPLIER
}
#endregion