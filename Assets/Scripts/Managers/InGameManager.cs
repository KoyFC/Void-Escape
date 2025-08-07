using System;
using System.Collections;
using UnityEngine;

public class InGameManager : MonoBehaviour, IWaitable
{
    #region Singleton
    private static InGameManager m_Instance = null;
    public static InGameManager Instance => m_Instance;
    #endregion

    #region Variables
    [Header("Particles")]
    [SerializeField] private ParticleSystem m_CameraPos1Particles = null;
    [SerializeField] private ParticleSystem m_CameraPos2Particles = null;
    private float m_MaxParticleRate1 = 0f;
    private float m_MaxParticleRate2 = 0f;

    [Header("References")]
    private GameObject m_Player = null;
    private PlayerMovementScript m_PlayerMovement = null;
    private PlayerShootingScript m_PlayerShooting = null;
    private Animator m_CameraStateAnimator = null;

    [Header("Game Stats")]
    [SerializeField] private int m_Score = 0;
    private int m_ScoreMultiplier = 1;
    private int m_Difficulty = 1;
    [SerializeField] private int m_MaxConfidence = 100;

    [Header("Game Settings")]
    [SerializeField] private float m_CinematicStateDuration = 2.5f;
    [Min(8)][SerializeField] private float m_GameStateDuration = 10f;
    private bool m_GameStarted = false;
    private bool m_ChangingPerspective = false;
    [SerializeField] private float m_ObstacleSpawnRate = 1.5f;

    private bool m_GamePaused = false; // The variable needs to be referenced by player scripts
    private float m_TimeScaleBeforePause = 1f;

    private bool m_IsHorizontal = true;
    public bool m_InvertedControls = false;

    [Header("Player Settings")]
    public GameObject m_ShieldPrefab = null;
    public float m_MovementLerpDuration = 0.1f;
    public float m_RotationLerpDuration = 0.1f;
    #endregion

    #region Properties
    public int ScoreMultiplier => m_ScoreMultiplier;
    public void MultiplyScoreMultiplier(float multiplier) => m_ScoreMultiplier = (int)(m_ScoreMultiplier * multiplier);

    public float MaxConfidence => m_MaxConfidence;
    public bool ChangingPerspective => m_ChangingPerspective;
    public void SetChangingPerspective(bool changing) => m_ChangingPerspective = changing;

    public bool IsHorizontal => m_IsHorizontal;

    public bool WaitableValue => m_PlayerMovement != null && m_PlayerMovement.CanMove;
    #endregion

    #region Events
    // Game stats
    public event Action<int> OnScoreChanged;
    public event Action<int> OnDifficultyChanged;

    // Game state
    public event Action OnAlmostPerspectiveChanged;
    public event Action OnPerspectiveChanged; // Event that allows the player to know when to reset its position

    public event Action<bool> OnPause; // Event that allows the player to know when the game is paused or unpaused so their movement can stop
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

        m_CameraStateAnimator = GetComponent<Animator>(); // We want to get the animator component from the Cinemachine camera to handle the initial cinematic.

        SpawnSpaceship();

        // We disable the particles at the start of the game and set the max particle rate to their current rate
        m_CameraPos1Particles.gameObject.SetActive(false);
        m_CameraPos2Particles.gameObject.SetActive(false);

        m_MaxParticleRate1 = m_CameraPos1Particles.emission.rateOverTime.constant;
        m_MaxParticleRate2 = m_CameraPos2Particles.emission.rateOverTime.constant;

        m_GameStarted = false; // We set this to false since we don't want the player to be able to pause the game before it starts
    }

    // On start, there's a slight delay before the game starts for a cinematic where the player can't move. This is handled in a Sequence Controller.
    private void Start()
    {
        ApplyPlayerComponents(); // For some reason this line can't be inside Awake
    }

    private void OnEnable()
    {
        ObstacleController.OnAddScore += AddScore;
        InGameUIManager.OnConfidenceDepleted += EndGame;
    }

    private void OnDisable()
    {
        ObstacleController.OnAddScore -= AddScore;
        InGameUIManager.OnConfidenceDepleted -= EndGame;
    }
    #endregion

    #region Obstacle Methods
    private IEnumerator SpawnObstacles()
    {
        WaitForSecondsRealtime wait = new WaitForSecondsRealtime(m_ObstacleSpawnRate);

        // We don't want to spawn obstacles while the game is paused or while the player is changing perspective. 
        // Not checking for the game pause results in a specially funny situation since we use unscaled time (realtime).
        while (true)
        {
            yield return wait;
            yield return new WaitUntil(() => !m_ChangingPerspective);
            yield return new WaitUntil(() => !IsGamePaused());
            SpawnRandomPortal();
        }
    }

    private void SpawnRandomPortal()
    {
        if (m_ChangingPerspective) return;

        Transform spawnPoint;
        if (m_IsHorizontal)
        {
            spawnPoint = PointManager.Instance.GetRandomHorizontalPoint();
        }
        else
        {
            spawnPoint = PointManager.Instance.GetRandomVerticalPoint();
        }

        GameObject portal = ObstaclePoolManager.Instance.GetPortal();
        portal.transform.position = spawnPoint.position;
    }

    private IEnumerator AddScoreRepeatedly()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(0.25f);

            yield return new WaitUntil(() => !IsGamePaused()); // We wait until the game is unpaused to add score
            yield return new WaitUntil(() => !m_ChangingPerspective); // We also wait until the perspective shift ends

            AddScore(1);
        }
    }

    private void AddScore(int score)
    {
        m_Score += score * m_ScoreMultiplier;
        OnScoreChanged?.Invoke(m_Score); // We need to notify the UI to update the score, although admitedly I could just have used a public method but whatever
    }
    #endregion

    #region Helper Methods
    private void SpawnSpaceship()
    {
        Transform spawnPoint = PointManager.Instance.m_PlayerPoints.CenterPoint;

        m_Player = SpaceshipManager.Instance.InstantiateCurrentSpaceship(spawnPoint.position, spawnPoint.rotation).gameObject;
    }

    private void ApplyPlayerComponents()
    {
        PlayerController playerController = m_Player.AddComponent<PlayerController>();
        m_PlayerMovement = playerController.PlayerMovement;
        m_PlayerShooting = playerController.PlayerShooting;
    }

    // This method is called in the starting sequence. If false, disables the player movement and shooting, otherwise it enables them and calls relevant methods.
    public void SetStartParameters(bool enableGameStart)
    {
        if (enableGameStart)
        {
            OnDifficultyChanged?.Invoke(m_Difficulty);
            m_Score = 0;
            m_CameraStateAnimator.SetTrigger("StartGame");

            // StartCoroutine(ChangePerspectiveCoroutine());
            m_PlayerShooting.m_CanFire = true;
        }
        else
        {
            InGameUIManager.Instance.DisableUIElements();
            m_PlayerMovement.SetCanMove(false);
        }
    }

    public void StartGame()
    {
        InGameUIManager.Instance.EnableUIElements();
        SetPlayerCanMove(true);
        m_GameStarted = true;

        StartCoroutine(SpawnObstacles());
        StartCoroutine(AddScoreRepeatedly());
        StartCoroutine(HandleParticleSpawn());

        // We start the speed particles at the beginning of the game
        m_CameraPos1Particles.gameObject.SetActive(true);
    }

    // This method is called when the player changes perspective. It is used to toggle the particles on and off based on the current perspective.
    private void ToggleParticles()
    {
        if (m_CameraPos1Particles.gameObject.activeSelf)
        {
            m_CameraPos1Particles.gameObject.SetActive(false);
            m_CameraPos2Particles.gameObject.SetActive(true);
        }
        else
        {
            m_CameraPos1Particles.gameObject.SetActive(true);
            m_CameraPos2Particles.gameObject.SetActive(false);
        }
    }
    #endregion

    #region Public Methods
    public void SetPlayerCanMove(bool canMove)
    {
        if (m_PlayerMovement != null)
        {
            m_PlayerMovement.SetCanMove(canMove);
        }
        else
        {
            Debug.LogWarning("PlayerMovement is null, cannot set canMove.");
        }
    }

    // This method is called when the player dies or when the game ends. It stops all coroutines and disables the player input.
    // It also adds the score to the leaderboard and adds credits to the player based on the score.
    public void EndGame()
    {
        StopAllCoroutines();

        m_CameraStateAnimator.SetTrigger("GameOver");

        m_Player.GetComponent<BoxCollider>().enabled = false;
        PlayerInputScript.Instance.DisableInput();
        m_CameraPos1Particles.Stop();
        m_CameraPos2Particles.Stop();

        GameManager.Instance.AddToLeaderboard(m_Score);

        int creditsToAdd = m_Score / 10; // 10% of the score is added to the credits
        if (creditsToAdd < 0) creditsToAdd = 0;
        CurrencyManager.Instance.AddCredits(creditsToAdd);

        SaveSystem.Save();
    }

    public void PauseGame(bool pause)
    {
        if (pause) // Activate pause
        {
            m_TimeScaleBeforePause = Time.timeScale;
            Time.timeScale = 0f;
            m_GamePaused = true;

            InGameUIManager.Instance.UpdateQuitScoreText();
        }
        else // Deactivate pause
        {
            Time.timeScale = m_TimeScaleBeforePause;
            m_GamePaused = false;
        }

        OnPause?.Invoke(pause);
    }

    public int GetScore()
    {
        return m_Score;
    }

    public bool IsGamePaused()
    {
        return m_GamePaused;
    }

    public bool HasGameStarted()
    {
        return m_GameStarted;
    }
    #endregion

    #region Perspective Change
    // We get to the good part :)
    // This method is called when the player changes perspective. It is used to change the perspective of the camera and the player.
    // It also moves the obstacles out of the way and makes the player unable to shoot or move.
    // private IEnumerator ChangePerspectiveCoroutine()
    // {
    //     yield return new WaitForSeconds(1);

    //     while (true)
    //     {
    //         yield return new WaitForSeconds(m_GameStateDuration - 4f); // We subtract 4 seconds for the rest of the coroutine to run in that time

    //         // Wait for a bit to allow the player to get ready for the perspective change
    //         OnAlmostPerspectiveChanged?.Invoke();
    //         yield return new WaitForSeconds(3f);

    //         yield return new WaitUntil(() => m_PlayerMovement.CanMove);
    //         m_PlayerShooting.StopAllCoroutines(); // To prevent the player from shooting while changing perspective

    //         // Change perspective, moving obstacles out of the way and making the player unable to shoot or move
    //         m_CameraStateAnimator.SetTrigger("ChangePerspective");
    //         m_IsHorizontal = !m_IsHorizontal;
    //         m_ChangingPerspective = true;

    //         m_PlayerShooting.m_CanFire = true;
    //         m_PlayerMovement.SetCanMove(false);

    //         ObstaclePoolManager.Instance.MoveOutOfTheWay(m_IsHorizontal); // Move the obstacles out of the way, although sometimes they get stuck in the middle of the screen.

    //         // Rotating the UI arrows
    //         InGameUIManager.Instance.RotateArrows(m_IsHorizontal);

    //         yield return new WaitForSeconds(0.75f);

    //         OnPerspectiveChanged?.Invoke();
    //         ToggleParticles();

    //         yield return new WaitForSeconds(0.25f);

    //         m_ChangingPerspective = false;
    //         m_PlayerMovement.SetCanMove(true);

    //         // Increasing difficulty every other perspective change, up until round 15. It doesn't increase past that point.
    //         if (m_IsHorizontal && m_Difficulty < 15)
    //         {
    //             m_MaxConfidence = (int) (m_MaxConfidence * 1.05f);
    //             InGameUIManager.Instance.m_ConfidenceDepletionRate *= 1.025f;
    //             m_ObstacleSpawnRate *= 0.95f;
    //             m_Difficulty++;
    //             OnDifficultyChanged?.Invoke(m_Difficulty);
    //             Debug.Log("Increased difficulty");

    //             if (m_Difficulty == 15) // On round 15, we want to give the player the chance to escape
    //             {
    //                 PauseGame(true);
    //                 InGameUIManager.Instance.EnableEscapeCanvas();
    //             }
    //         }
    //     }
    // }

    public void InvokeOnAlmostPerspectiveChanged()
    {
        OnAlmostPerspectiveChanged?.Invoke();
    }

    public void ChangePerspective(bool doIt)
    {
        if (doIt)
        {
            m_PlayerShooting.StopAllCoroutines(); // To prevent the player from shooting while changing perspective
            
            m_IsHorizontal = !m_IsHorizontal;
            m_ChangingPerspective = true;

            m_PlayerShooting.m_CanFire = true;
            m_PlayerMovement.SetCanMove(false);

            ObstaclePoolManager.Instance.MoveOutOfTheWay(m_IsHorizontal); // Move the obstacles out of the way, although sometimes they get stuck in the middle of the screen.
            
            InGameUIManager.Instance.RotateArrows(m_IsHorizontal); // Rotating the UI arrows

            OnPerspectiveChanged?.Invoke();
            ToggleParticles();
        }
        else
        {
            m_ChangingPerspective = false;
            m_PlayerMovement.SetCanMove(true);
        }
    }

    public void TryIncreaseDifficulty()
    {
        // Increasing difficulty every other perspective change, up until round 15. It doesn't increase past that point.
        if (m_IsHorizontal && m_Difficulty < 15)
        {
            m_MaxConfidence = (int) (m_MaxConfidence * 1.05f);
            InGameUIManager.Instance.m_ConfidenceDepletionRate *= 1.025f;
            m_ObstacleSpawnRate *= 0.95f;
            m_Difficulty++;
            OnDifficultyChanged?.Invoke(m_Difficulty);
            Debug.Log("Increased difficulty");

            if (m_Difficulty == 15) // On round 15, we want to give the player the chance to escape
            {
                PauseGame(true);
                InGameUIManager.Instance.EnableEscapeCanvas();
            }
        }
    }

    // Make the particle spawn rate increase based on the current confidence, checking each 0.25 seconds
    private IEnumerator HandleParticleSpawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.25f);
            float normalizedConfidence = InGameUIManager.Instance.GetNormalizedConfidence();

            if (m_CameraPos1Particles.gameObject.activeSelf)
            {
                ParticleSystem.EmissionModule emission = m_CameraPos1Particles.emission;
                emission.rateOverTime = m_MaxParticleRate1 * normalizedConfidence;
            }
            else if (m_CameraPos2Particles.gameObject.activeSelf)
            {
                ParticleSystem.EmissionModule emission = m_CameraPos2Particles.emission;
                emission.rateOverTime = m_MaxParticleRate2 * normalizedConfidence;
            }
        }
    }
    #endregion
}
