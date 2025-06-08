using UnityEngine;
using System.Collections;
using DG.Tweening;

public class PlayerMovementScript : MonoBehaviour
{
    #region Variables
    private PlayerHealthScript m_PlayerHealth = null;
    private Transform m_PlayerShakeObject = null;

    private Vector3 m_SpawnOffset = Vector3.zero;

    private bool m_IsAlive = true;
    private int m_CurrentIndex = 0;
    private int m_PreviousIndex = 0;
    private bool m_IsMoving = false;
    private bool m_CanMove = false;

    private Tween m_ShakeTween = null;
    private Tween m_MovementTween = null;
    private Tween m_RotationTween = null;
    #endregion

    #region Properties
    public bool CanMove => m_CanMove && !InGameManager.Instance.IsGamePaused();
    public bool SetCanMove(bool value) => m_CanMove = value;

    public Transform PlayerShakeObject => m_PlayerShakeObject;
    public Tween ShakeTween => m_ShakeTween;
    #endregion

    #region Initialization
    public void Initialize(PlayerController playerController)
    {
        m_PlayerHealth = playerController.PlayerHealth;

        m_CurrentIndex = 0;
        m_PreviousIndex = 0;
        m_CanMove = true;

        m_SpawnOffset = SpaceshipRegistry.Instance.GetSpawnOffset();
    }
    #endregion

    #region Main Methods
    // Depending on the platform, we want to subscribe to different events.
    // In the editor and other platforms, we want to use the normal input. On Android, we want to use the accelerometer or touchscreen / KBM / controller depending on the settings.
    private void OnEnable()
    {
#if UNITY_EDITOR
        PlayerInputScript.Instance.OnMovementPressed += HandleMovement;
#elif UNITY_ANDROID || UNITY_IOS
        if (GameManager.Instance.m_MotionControls)
        {
            PlayerInputScript.Instance.OnMovementPressed += HandleMovementAccelerometer;
        }
        else
        {
            PlayerInputScript.Instance.OnMovementPressed += HandleMovement;
        }
#else
        PlayerInputScript.Instance.OnMovementPressed += HandleMovement;
#endif

        InGameManager.Instance.OnPerspectiveChanged += ResetPosition;
        InGameUIManager.OnConfidenceDepleted += HandleGameOver;

        InGameManager.Instance.OnPause += HandlePause;
    }

    private void OnDisable()
    {
#if UNITY_EDITOR
        PlayerInputScript.Instance.OnMovementPressed -= HandleMovement;
#elif UNITY_ANDROID
        if (GameManager.Instance.m_MotionControls)
        {
            PlayerInputScript.Instance.OnMovementPressed -= HandleMovementAccelerometer;
        }
        else
        {
            PlayerInputScript.Instance.OnMovementPressed -= HandleMovement;
        }
#else
        PlayerInputScript.Instance.OnMovementPressed -= HandleMovement;
#endif

        InGameManager.Instance.OnPerspectiveChanged -= ResetPosition;
        InGameUIManager.OnConfidenceDepleted -= HandleGameOver;
    }
    #endregion

    private IEnumerator Start()
    {
        // Here we use a separate GameObject for shaking to avoid interfering with transform.position edits
        m_PlayerShakeObject = new GameObject("Player Shake Object").transform;
        m_PlayerShakeObject.SetParent(transform.parent);
        m_PlayerShakeObject.position = transform.position;
        transform.SetParent(m_PlayerShakeObject);

        // We don't use the DOTween loops feature because it apparently doesn't randomize the shake position correctly
        while (m_IsAlive)
        {
            m_ShakeTween = m_PlayerShakeObject.DOShakePosition(1f, new Vector3(0.25f, 0.25f, 0f), 1).SetUpdate(true).SetEase(Ease.InOutSine);
            yield return m_ShakeTween.WaitForCompletion(); // I love that DOTween can interact with coroutines like this
        }
    }

    #region Handling Methods
    private void HandleMovement()
    {
        // WE WOULD STILL NEED TO CHECK IF THE PLAYER IS "MOVING". WE USE THIS TO PREVENT MOVEMENT DURING CINEMATICS
        // if (m_IsMoving || InGameManager.Instance.IsGamePaused()) return;
        if (!CanMove) return;

        m_PreviousIndex = m_CurrentIndex;

        if (PlayerInputScript.Instance.NextPressed && m_CurrentIndex < 1)
        {
            m_CurrentIndex++;
        }
        if (PlayerInputScript.Instance.PreviousPressed && m_CurrentIndex > -1)
        {
            m_CurrentIndex--;
        }

        MovePlayer();
    }

    private void HandleMovementAccelerometer()
    {
        // if (m_IsMoving) return;
        if (!CanMove) return;

        m_PreviousIndex = m_CurrentIndex;

        Vector3 accelerometer = PlayerInputScript.Instance.AccelerometerInput;
        float upperSensitivity = 0.3f;
        float lowerSensitivity = 0.15f;

        // Determining the new index based on the accelerometer input
        if (accelerometer.x > upperSensitivity)
        {
            m_CurrentIndex = 1;
        }
        else if (accelerometer.x < -upperSensitivity)
        {
            m_CurrentIndex = -1;
        }
        else if (accelerometer.x < lowerSensitivity && accelerometer.x > -lowerSensitivity)
        {
            m_CurrentIndex = 0;
        }

        MovePlayer();
    }

    private void MovePlayer()
    {
        // If we try to move to the same position (if we're already at the extremes) we don't continue.
        // If we did continue, player movement would get disabled for the duration of the movement,
        // even if we didn't physically move. Anyway, just leave this line here.
        if (m_PreviousIndex == m_CurrentIndex) return;

        int indexDifference = m_PreviousIndex - m_CurrentIndex; // Determining the multiplier that we apply to the rotation

        Vector3 newPosition = GetPlayerPosition() + m_SpawnOffset;
        Quaternion newRotation = GetPlayerRotation(indexDifference);

        MovePlayerTo(newPosition, true);
        RotatePlayerTo(newRotation);
    }

    // This method is called through events when the player loses all confidence, resulting in falling to the black hole.
    private void HandleGameOver()
    {
        m_IsAlive = false;
        MovePlayerTo(PointManager.Instance.m_GameOverPoint.position, false, 3f);
        ScalePlayerTo(Vector3.zero);
    }

    private void HandlePause(bool isPaused)
    {
        // Pause the tweens if the game is paused.
        if (isPaused)
        {
            if (m_MovementTween != null && m_MovementTween.IsActive())
            {
                m_MovementTween.Pause();
            }
            if (m_RotationTween != null && m_RotationTween.IsActive())
            {
                m_RotationTween.Pause();
            }
        }
        else
        {
            if (m_MovementTween != null && m_MovementTween.IsActive())
            {
                m_MovementTween.Play();
            }
            if (m_RotationTween != null && m_RotationTween.IsActive())
            {
                m_RotationTween.Play();
            }
        }
    }
    #endregion

    #region Position Helper Methods
    // Whenever we change perspective, we want to reset the player position to the center point.
    private void ResetPosition()
    {
        m_CurrentIndex = 0;
        Vector3 centerPoint = PointManager.Instance.m_PlayerPoints.CenterPoint.position;
        MovePlayerTo(centerPoint, false);
    }

    private Vector3 GetPlayerPosition()
    {
        return InGameManager.Instance.IsHorizontal
            ? GetPlayerPositionHorizontal()
            : GetPlayerPositionVertical();
    }

    private Quaternion GetPlayerRotation(int indexDifference)
    {
        return InGameManager.Instance.IsHorizontal
            ? Quaternion.Euler(0, 0, indexDifference * 45)
            : Quaternion.Euler(-indexDifference * 30, 0, 0);
    }

    private Vector3 GetPlayerPositionHorizontal()
    {
        Vector3 newPosition = new Vector3(0, 0, 10);

        switch (m_CurrentIndex)
        {
            case -1:
                newPosition.x = PointManager.Instance.m_PlayerPoints.LeftPoint.position.x;
                break;
            case 0:
                newPosition.x = PointManager.Instance.m_PlayerPoints.CenterPoint.position.x;
                break;
            case 1:
                newPosition.x = PointManager.Instance.m_PlayerPoints.RightPoint.position.x;
                break;
        }

        return newPosition;
    }

    private Vector3 GetPlayerPositionVertical()
    {
        Vector3 newPosition = new Vector3(0, 0, 10);

        switch (m_CurrentIndex)
        {
            case 1:
                newPosition.y = PointManager.Instance.m_PlayerPoints.BottomPoint.position.y;
                break;
            case 0:
                newPosition.y = PointManager.Instance.m_PlayerPoints.CenterPoint.position.y;
                break;
            case -1:
                newPosition.y = PointManager.Instance.m_PlayerPoints.TopPoint.position.y;
                break;
        }

        return newPosition;
    }

    private void MovePlayerTo(Vector3 targetPosition, bool blockMovement, float duration = 0)
    {
        // if (blockMovement) m_IsMoving = true;

        duration = (duration == 0) ? InGameManager.Instance.m_MovementLerpDuration : duration;

        // Kill any previous movement tween
        if (m_MovementTween != null && m_MovementTween.IsActive())
        {
            m_MovementTween.Kill();
        }

        m_MovementTween = transform.DOMove(targetPosition, duration).SetEase(Ease.InOutQuad).SetUpdate(true).OnUpdate(() =>
        {
            if (m_PlayerHealth != null && m_PlayerHealth.Hit && m_IsAlive)
            {
                // The ship needs to go back to previous point if it's hit while moving
                Quaternion newRotation = GetPlayerRotation(m_PreviousIndex - m_CurrentIndex);

                m_CurrentIndex = m_PreviousIndex;
                Vector3 previousPosition = InGameManager.Instance.IsHorizontal
                    ? GetPlayerPositionHorizontal()
                    : GetPlayerPositionVertical();

                m_MovementTween.Kill();
                m_RotationTween.Kill();
                MovePlayerTo(previousPosition, true, duration * 0.5f);
                RotatePlayerTo(newRotation, 0.5f);
            }
        })
        .OnComplete(() =>
        {
            if (blockMovement && (m_MovementTween == null || !m_MovementTween.IsActive())) return;

            // if (blockMovement) m_IsMoving = false;
        });
    }
    #endregion

    #region Other Helper Methods
    private void RotatePlayerTo(Quaternion targetRotation, float durationMultiplier = 1f)
    {
        float duration = InGameManager.Instance.m_RotationLerpDuration * durationMultiplier;
        m_RotationTween = transform.DORotateQuaternion(targetRotation, duration).SetEase(Ease.InOutQuad).SetUpdate(true).OnComplete(() =>
        {
            m_RotationTween = transform.DORotateQuaternion(Quaternion.identity, duration).SetEase(Ease.InOutQuad).SetUpdate(true);
        });
    }

    private void ScalePlayerTo(Vector3 targetScale, float duration = 3f)
    {
        transform.DOScale(targetScale, duration).SetEase(Ease.InOutQuad).SetUpdate(true);
    }
    #endregion

    #region Tween Control Methods
    public void PauseAllTweens()
    {
        if (m_MovementTween != null && m_MovementTween.IsActive())
        {
            m_MovementTween.Pause();
        }
        if (m_RotationTween != null && m_RotationTween.IsActive())
        {
            m_RotationTween.Pause();
        }
        if (m_ShakeTween != null && m_ShakeTween.IsActive())
        {
            m_ShakeTween.Pause();
        }
    }
    public void ResumeAllTweens()
    {
        if (m_MovementTween != null && m_MovementTween.IsActive())
        {
            m_MovementTween.Play();
        }
        if (m_RotationTween != null && m_RotationTween.IsActive())
        {
            m_RotationTween.Play();
        }
        if (m_ShakeTween != null && m_ShakeTween.IsActive())
        {
            m_ShakeTween.Play();
        }
    }
    #endregion
}