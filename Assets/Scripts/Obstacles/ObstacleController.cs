using UnityEngine;
using System;
using System.Collections;
using DG.Tweening;
#if UNITY_ANDROID || UNITY_IOS
using CandyCoded.HapticFeedback;
#endif

public class ObstacleController : MonoBehaviour
{
    #region Variables
    [SerializeField] private ObstacleData m_ObstacleData;
    [SerializeField] private Vector3 m_Scale = Vector3.one;
    private float m_LocalDifficulty = 1;

    public static event Action<float> OnAsteroidDestroyed; // Event that gives or takes confidence
    public static event Action<PowerUpType> OnItemCollected; // Event that gives the player the ability to use an item
    public static event Action<int> OnAddScore;
    
    [Header("Movement")]
    private float m_Speed = 0f;
    private float m_RotationSpeed = 0f;
    private Vector3 m_RotationAxis = Vector3.zero;

    [Header("Particles")]
    private Color m_MaterialColor = Color.white;
    private ParticleSystem m_AsteroidParticles = null;
    private ParticleSystem m_ItemCollectedParticles = null;
    private ParticleSystem m_ItemDestroyedParticles = null;
    private ParticleSystem m_ShieldParticles = null;
    #endregion

    #region Main Methods
    private void Start()
    {
        // We don't want to get some particles if the obstacle won't use them
        if (m_ObstacleData.ObstacleType == ObstacleType.ASTEROID)
        {
            m_AsteroidParticles = ObstaclePoolManager.Instance.GetAsteroidParticles();
            m_ShieldParticles = ObstaclePoolManager.Instance.GetShieldParticles();
        }
        else if (m_ObstacleData.ObstacleType == ObstacleType.POWER_UP)
        {
            m_ItemCollectedParticles = ObstaclePoolManager.Instance.GetItemCollectedParticles();
            m_ItemDestroyedParticles = ObstaclePoolManager.Instance.GetItemDestroyedParticles();
            m_MaterialColor = GetComponent<Renderer>().material.color;
            m_MaterialColor.a = 1f;
        }
    }

    private void OnEnable()
    {
        // We determine the speed and rotation axis of the obstacle based on the difficulty level
        InGameManager.Instance.OnDifficultyChanged += HandleDifficultyChange;

        m_RotationAxis = new Vector3(
            UnityEngine.Random.Range(-1f, 1f),
            UnityEngine.Random.Range(-1f, 1f),
            UnityEngine.Random.Range(-1f, 1f));

        m_Speed = m_LocalDifficulty * UnityEngine.Random.Range(m_ObstacleData.MinSpeed, m_ObstacleData.MaxSpeed);
        m_RotationSpeed = UnityEngine.Random.Range(m_ObstacleData.MinRotationSpeed, m_ObstacleData.MaxRotationSpeed);

        // We start the coroutine to deactivate the obstacle after a certain time
        StartCoroutine(DeactivateObstacle());

        // We start a scale animation so that it appears the obstacle spawns from the portal
        transform.DOScale(m_Scale, 0.5f).From(Vector3.zero).SetEase(Ease.OutCubic);
    }

    private void OnDisable()
    {
        InGameManager.Instance.OnDifficultyChanged -= HandleDifficultyChange;

        transform.DOKill();
    }

    void Update()
    {
        Quaternion rotation = Quaternion.AngleAxis(m_RotationSpeed * Time.deltaTime, m_RotationAxis);
        transform.rotation *= rotation;

        transform.position += -Vector3.forward * m_Speed * Time.deltaTime;
    }
    #endregion
    
    #region Helper Methods
    private void HandleDifficultyChange(int newDifficulty)
    {
        switch (newDifficulty)
        {
            case 4:
                m_LocalDifficulty = 1.33f;
                break;
            case 8:
                m_LocalDifficulty = 1.66f;
                break;
            case 12:
                m_LocalDifficulty = 2f;
                break;
        }
    }

    private IEnumerator DeactivateObstacle()
    {
        yield return new WaitForSeconds(m_ObstacleData.LifeTime);
        ObstaclePoolManager.Instance.ReturnToPool(gameObject);
    }
    #endregion

    #region Collision Methods
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            HandlePlayerCollision(collision);
        }
        else if (collision.gameObject.CompareTag("Projectile"))
        {
            HandleProjectileCollision();
        }
        else if (collision.gameObject.CompareTag("Shield"))
        {
            HandleShieldCollision();
        }
    }
    #endregion

    #region Player Collision
    private void HandlePlayerCollision(Collision collision)
    {
        ReturnToPool();

        switch (m_ObstacleData.ObstacleType)
        {
            case ObstacleType.ASTEROID:
                HandlePlayerCollision(m_ObstacleData as AsteroidData);
                break;
            case ObstacleType.POWER_UP:
                PlayItemCollectedParticles(collision.transform.position); // TODO: Organize particle spawning
                HandlePlayerCollision(m_ObstacleData as PowerUpData);
                break;
            default:
                Debug.LogWarning("Unknown obstacle type on collision with player.");
                break;
        }
    }

    private void HandlePlayerCollision(AsteroidData asteroid)
    {
        PlayAsteroidParticles();

        OnAsteroidDestroyed?.Invoke(-asteroid.LostConfidenceOnCollision);
        OnAddScore?.Invoke(-asteroid.ScoreOnCollision);

        #if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
        #endif

        SoundManager.Instance.PlayPlayerHitSound();
        SoundManager.Instance.PlayAsteroidDestroySound();
    }

    private void HandlePlayerCollision(PowerUpData powerUp)
    {
        OnItemCollected?.Invoke(powerUp.PowerUpType);

        #if UNITY_ANDROID || UNITY_IOS
        HapticFeedback.MediumFeedback();
        #endif

        SoundManager.Instance.PlayPowerUpCollectedSound();
    }
    #endregion

    #region Projectile Collision
    private void HandleProjectileCollision()
    {
        ReturnToPool();

        switch (m_ObstacleData.ObstacleType)
        {
            case ObstacleType.ASTEROID:
                HandleProjectileCollision(m_ObstacleData as AsteroidData);
                break;
            case ObstacleType.POWER_UP:
                HandleProjectileCollision(m_ObstacleData as PowerUpData);
                break;
            default:
                Debug.LogWarning("Unknown obstacle type on projectile collision.");
                break;
        }
    }

    private void HandleProjectileCollision(AsteroidData asteroid)
    {
        PlayAsteroidParticles();
        OnAsteroidDestroyed?.Invoke(asteroid.GainedConfidenceOnDestroy);
        OnAddScore?.Invoke(asteroid.ScoreOnDestroy);

        SoundManager.Instance.PlayAsteroidDestroySound();
    }

    private void HandleProjectileCollision(PowerUpData powerUp)
    {
        PlayItemDestroyedParticles();

        SoundManager.Instance.PlayPowerUpDestroySound();
    }
    #endregion

    #region Shield Collision
    private void HandleShieldCollision()
    {
        if (m_ObstacleData.ObstacleType != ObstacleType.ASTEROID) return;

        var asteroid = m_ObstacleData as AsteroidData;

        ReturnToPool();
        PlayShieldParticles();

        OnAsteroidDestroyed?.Invoke(asteroid.GainedConfidenceOnDestroy);
        OnAddScore?.Invoke(asteroid.ScoreOnDestroy);

        SoundManager.Instance.PlayAsteroidDestroySound();

#if UNITY_ANDROID || UNITY_IOS
        HapticFeedback.LightFeedback();
#endif
    }

    private void ReturnToPool()
    {
        StopAllCoroutines();
        ObstaclePoolManager.Instance.ReturnToPool(gameObject);
    }
    #endregion

    #region Particle Methods
    private void PlayAsteroidParticles()
    {
        m_AsteroidParticles.transform.position = transform.position;
        m_AsteroidParticles.Play();
    }

    private void PlayItemCollectedParticles(Vector3 position)
    {
        m_ItemCollectedParticles.transform.position = position;
        var mainModule = m_ItemCollectedParticles.main;
        mainModule.startColor = m_MaterialColor;
        m_ItemCollectedParticles.Play();
    }

    private void PlayItemDestroyedParticles()
    {
        m_ItemDestroyedParticles.transform.position = transform.position;
        m_ItemDestroyedParticles.Play();
    }

    private void PlayShieldParticles()
    {
        m_ShieldParticles.transform.position = transform.position;
        m_ShieldParticles.Play();
    }
    #endregion
}