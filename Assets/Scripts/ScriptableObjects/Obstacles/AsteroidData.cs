using UnityEngine;

[CreateAssetMenu(fileName = "AsteroidData", menuName = "Scriptable Objects/AsteroidData")]
public class AsteroidData : ObstacleData
{
    #region Variables
    [Header("Asteroid Settings")]
    [SerializeField] private float m_GainedConfidenceOnDestroy = 7.5f;
    [SerializeField] private int m_ScoreOnDestroy = 10;
    [SerializeField] private float m_LostConfidenceOnCollision = 5f;
    [SerializeField] private int m_ScoreOnCollision = 25;
    #endregion

    #region Properties
    public override ObstacleType ObstacleType => ObstacleType.ASTEROID;

    public float GainedConfidenceOnDestroy => m_GainedConfidenceOnDestroy;
    public int ScoreOnDestroy => m_ScoreOnDestroy;
    public float LostConfidenceOnCollision => m_LostConfidenceOnCollision;
    public int ScoreOnCollision => m_ScoreOnCollision;
    #endregion
}
