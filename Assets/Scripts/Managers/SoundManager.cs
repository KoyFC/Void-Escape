using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SoundManager : MonoBehaviour
{
    #region Structures
    [System.Serializable]
    private struct UISounds
    {
        public AudioClip ButtonClickSound;
        public AudioClip BuySound;
        public AudioClip ErrorSound;
        public AudioClip SelectShipSound;
        public AudioClip SelectColorSound;
    }

    [System.Serializable]
    private struct PlayerSounds
    {
        public AudioClip FireSound;
        public AudioClip PlayerHitSound; // Used for when an asteroid hits the player
        public AudioClip ShieldDestroySound;
    }

    [System.Serializable]
    private struct ObstacleSounds
    {
        public AudioClip PortalHitSound;
        public AudioClip AsteroidDestroySound; // This is used for when the asteroid is destroyed by a projectile
        public AudioClip PowerUpCollectedSound;
        public AudioClip PowerUpDestroySound;
    }

    private enum SoundType
    {
        UI,
        Player,
        Obstacle
    }
    #endregion

    #region Singleton
    private static SoundManager m_Instance = null;
    public static SoundManager Instance => m_Instance;
    #endregion

    #region Variables
    [Header("Sounds")]
    [SerializeField] private UISounds m_UISounds;
    [Space, SerializeField] private PlayerSounds m_PlayerSounds;
    [Space, SerializeField] private ObstacleSounds m_ObstacleSounds;

    private List<AudioSource> m_UIAudioSourcePool = new List<AudioSource>();
    private List<AudioSource> m_PlayerAudioSourcePool = new List<AudioSource>();
    private List<AudioSource> m_ObstacleAudioSourcePool = new List<AudioSource>(); // Also used for enemies

    // These variables are used to prevent sounds from overlapping.
    private bool m_PlayerFiring = false; 
    private bool m_PortalHit = false;
    private bool m_AsteroidDestroyed = false;
    #endregion

    #region Main Methods
    private void Awake()
    {
        if (m_Instance == null)
        {
            m_Instance = this;
        }
        else
        {
            Destroy(this);
        }

        InitializePools();
    }
    #endregion

    #region Pool Methods
    private void InitializePools()
    {
        // UI Pool
        for (int i = 0; i < 2; i++)
        {
            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            m_UIAudioSourcePool.Add(audioSource);
        }

        // Player Pool
        for (int i = 0; i < 4; i++)
        {
            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            m_PlayerAudioSourcePool.Add(audioSource);
        }

        // Obstacle Pool
        for (int i = 0; i < 4; i++)
        {
            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            m_ObstacleAudioSourcePool.Add(audioSource);
        }
    }

    private AudioSource GetUIAudioSource()
    {
        // We check if there's an available AudioSource in the pool
        foreach (AudioSource audioSource in m_UIAudioSourcePool)
        {
            if (!audioSource.isPlaying)
            {
                return audioSource;
            }
        }

        // If there isn't, we create a new one and add it to the pool
        AudioSource newAudioSource = gameObject.AddComponent<AudioSource>();
        newAudioSource.playOnAwake = false;
        m_UIAudioSourcePool.Add(newAudioSource);
        return newAudioSource;
    }

    private AudioSource GetPlayerAudioSource()
    {
        // We check if there's an available AudioSource in the pool.
        foreach (AudioSource audioSource in m_PlayerAudioSourcePool)
        {
            if (!audioSource.isPlaying)
            {
                return audioSource;
            }
        }

        // We don't want the player to create a new AudioSource since with infinite bullets this could cause a lot of AudioSources to be created
        return null;
    }

    private AudioSource GetObstacleAudioSource()
    {
        foreach (AudioSource audioSource in m_ObstacleAudioSourcePool)
        {
            if (!audioSource.isPlaying)
            {
                return audioSource;
            }
        }

        // If there isn't, we create a new one and add it to the pool
        AudioSource newAudioSource = gameObject.AddComponent<AudioSource>();
        newAudioSource.playOnAwake = false;
        m_ObstacleAudioSourcePool.Add(newAudioSource);
        return newAudioSource;
    }
    #endregion

    #region Playing Methods
    private void PlaySound(SoundType type, AudioClip clip)
    {
        if (clip == null) return;

        AudioSource audioSource;
        switch (type)
        {
            case SoundType.UI:
                audioSource = GetUIAudioSource();
                break;
            case SoundType.Player:
                audioSource = GetPlayerAudioSource();
                break;
            case SoundType.Obstacle:
                audioSource = GetObstacleAudioSource();
                break;
            default:
                return;
        }

        if (audioSource == null) return;

        audioSource.clip = clip;
        audioSource.Play();
    }
    #endregion

    #region UI Public Methods
    public void PlayButtonClickSound()
    {
        PlaySound(SoundType.UI, m_UISounds.ButtonClickSound);
    }

    public void PlayBuySound()
    {
        PlaySound(SoundType.UI, m_UISounds.BuySound);
    }

    public void PlayErrorSound()
    {
        PlaySound(SoundType.UI, m_UISounds.ErrorSound);
    }

    public void PlaySelectShipSound()
    {
        // We check if the sound is already playing to prevent it from overlapping
        foreach (AudioSource audioSource in m_UIAudioSourcePool)
        {
            if (audioSource.isPlaying && audioSource.clip == m_UISounds.SelectShipSound)
            {
                audioSource.Stop(); // Stop the sound if it's already playing
                break;
            }
        }

        PlaySound(SoundType.UI, m_UISounds.SelectShipSound);
    }

    public void PlaySelectColorSound()
    {
        foreach (AudioSource audioSource in m_UIAudioSourcePool)
        {
            if (audioSource.isPlaying && audioSource.clip == m_UISounds.SelectColorSound)
            {
                audioSource.Stop();
                break;
            }
        }

        PlaySound(SoundType.UI, m_UISounds.SelectColorSound);
    }
    #endregion

    #region Player Public Methods
    public void PlayFireSound()
    {
        if (m_PlayerFiring) return;
        PlaySound(SoundType.Player, m_PlayerSounds.FireSound);
        StartCoroutine(EnableFireSounds());
    }

    public void PlayPlayerHitSound()
    {
        PlaySound(SoundType.Player, m_PlayerSounds.PlayerHitSound);
    }

    public void PlayShieldDestroySound()
    {
        PlaySound(SoundType.Player, m_PlayerSounds.ShieldDestroySound);
    }
    #endregion

    #region Obstacle Public Methods
    public void PlayPortalHitSound()
    {
        if (m_PortalHit) return;
        PlaySound(SoundType.Obstacle, m_ObstacleSounds.PortalHitSound);
        StartCoroutine(EnablePortalHitSounds());
    }

    public void PlayAsteroidDestroySound()
    {
        if (m_AsteroidDestroyed) return;
        PlaySound(SoundType.Obstacle, m_ObstacleSounds.AsteroidDestroySound);
        StartCoroutine(EnableAsteroidDestroySounds());
    }

    public void PlayPowerUpDestroySound()
    {
        PlaySound(SoundType.Obstacle, m_ObstacleSounds.PowerUpDestroySound);
    }

    public void PlayPowerUpCollectedSound()
    {
        PlaySound(SoundType.Obstacle, m_ObstacleSounds.PowerUpCollectedSound);
    }
    #endregion

    #region Coroutines
    // The wait values have been set through testing
    private IEnumerator EnableFireSounds()
    {
        m_PlayerFiring = true;
        yield return new WaitForSecondsRealtime(0.125f);
        m_PlayerFiring = false;
    }

    private IEnumerator EnablePortalHitSounds()
    {
        m_PortalHit = true;
        yield return new WaitForSecondsRealtime(0.4f);
        m_PortalHit = false;
    }

    private IEnumerator EnableAsteroidDestroySounds()
    {
        m_AsteroidDestroyed = true;
        yield return new WaitForSecondsRealtime(0.1f);
        m_AsteroidDestroyed = false;
    }
    #endregion
}
