using UnityEngine;
using System.Collections;
using System;
using DG.Tweening;

public class PlayerMovementScript : MonoBehaviour
{
    #region Variables
    private PlayerHealthScript m_PlayerHealth = null;

    private bool m_IsAlive = true;
    private int m_CurrentIndex = 0;
    private int m_PreviousIndex = 0;
    private bool m_IsMoving = false;

    private Coroutine m_MovementCoroutine = null;
    #endregion

    #region Properties
    public bool IsMoving => m_IsMoving;
    public bool SetMoving(bool value) => m_IsMoving = value;
    #endregion

    #region Initialization
    public void Initialize(PlayerController playerController)
    {
        m_PlayerHealth = playerController.PlayerHealth;

        m_CurrentIndex = 0;
        m_PreviousIndex = 0;
        m_IsMoving = false;
    }
    #endregion

    #region Main Methods
    // Depending on the platform, we want to subscribe to different events.
    // In the editor, we want to use the normal input. On Android, we want to use the accelerometer or touchscreen / KBM / controller depending on the settings.
    private void OnEnable()
    {
#if UNITY_EDITOR
        PlayerInputScript.Instance.OnMovementPressed += HandleMovement;
#elif UNITY_ANDROID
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
        // Use a separate GameObject for shaking to avoid interfering with transform.position edits
        GameObject shakeObject = new GameObject("ShakeObject");
        shakeObject.transform.SetParent(transform.parent);
        shakeObject.transform.position = transform.position;
        transform.SetParent(shakeObject.transform);

        // We don't use the DOTween loops feature because it apparently doesn't randomize the shake position correctly
        while (m_IsAlive)
        {
            shakeObject.transform.DOShakePosition(1f, new Vector3(0.25f, 0.25f, 0f), 1).SetUpdate(true).SetEase(Ease.InOutSine);
            yield return new WaitForSecondsRealtime(1f);
        }
    }

    #region Handling Methods
    private void HandleMovement()
    {
        if (m_IsMoving || InGameManager.Instance.IsGamePaused()) return;

        m_PreviousIndex = m_CurrentIndex;

        if (PlayerInputScript.Instance.NextPressed && m_CurrentIndex < 1)
        {
            m_CurrentIndex++;
        }
        if (PlayerInputScript.Instance.PreviousPressed && m_CurrentIndex > -1)
        {
            m_CurrentIndex--;
        }

        // If we try to move to the same position (if we're already at the extremes) we don't continue.
        // If we did continue, player movement would get disabled for the duration of the movement,
        // even if we didn't physically move. Anyway, just leave this line here.
        if (m_PreviousIndex == m_CurrentIndex) return;

        if (m_MovementCoroutine != null) StopCoroutine(m_MovementCoroutine); // We stop the previous movement coroutine

        Vector3 newPosition;
        Quaternion newRotation;
        int indexDifference = m_PreviousIndex - m_CurrentIndex; // Determining the multiplier that we apply to the rotation

        if (InGameManager.Instance.m_IsHorizontal)
        {
            newPosition = UpdatePlayerPositionHorizontal();
            newRotation = Quaternion.Euler(0, 0, indexDifference * 45);
        }
        else
        {
            newPosition = UpdatePlayerPositionVertical();
            newRotation = Quaternion.Euler(-indexDifference * 30, 0, 0);
        }

        StartCoroutine(LerpToPosition(newPosition, true));
        StartCoroutine(LerpRotation(newRotation));
    }

    private void HandleMovementAccelerometer()
    {
        if (m_IsMoving) return;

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

        // If we try to move to the same position (if we're already at the extremes) we don't continue.
        if (m_PreviousIndex == m_CurrentIndex) return;

        if (m_MovementCoroutine != null) StopCoroutine(m_MovementCoroutine); // We stop the previous movement coroutine

        Vector3 newPosition;
        Quaternion newRotation;
        int indexDifference = m_PreviousIndex - m_CurrentIndex;

        if (InGameManager.Instance.m_IsHorizontal)
        {
            newPosition = UpdatePlayerPositionHorizontal();
            newRotation = Quaternion.Euler(0, 0, indexDifference * 45);
        }
        else
        {
            newPosition = UpdatePlayerPositionVertical();
            newRotation = Quaternion.Euler(-indexDifference * 30, 0, 0);
        }

        m_MovementCoroutine = StartCoroutine(LerpToPosition(newPosition, true));
        StartCoroutine(LerpRotation(newRotation));
    }

    // This method is called through events when the player loses all confidence, resulting in falling to the black hole.
    private void HandleGameOver()
    {
        m_IsAlive = false;
        StartCoroutine(LerpToPosition(PointManager.Instance.m_GameOverPoint.position, false, 3f));
        StartCoroutine(LerpScale(Vector3.zero));
    }
    #endregion

    #region Position Helper Methods
    // Whenever we change perspective, we want to reset the player position to the center point.
    private void ResetPosition()
    {
        m_CurrentIndex = 0;
        Vector3 centerPoint = PointManager.Instance.m_PlayerPoints.CenterPoint.position;
        StartCoroutine(LerpToPosition(centerPoint, false));
    }

    private Vector3 UpdatePlayerPositionHorizontal()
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

    private Vector3 UpdatePlayerPositionVertical()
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

    private void MovePlayerToPosition(Vector3 targetPosition, bool blockMovement, float duration = 0)
    {
        if (blockMovement) m_IsMoving = true;

        duration = (duration == 0) ? InGameManager.Instance.m_MovementLerpDuration : duration;

        // With SetUpdate(true) we ignore time scale
        Tween myTween = transform.DOMove(targetPosition, duration).SetEase(Ease.InOutCubic).SetUpdate(true).OnComplete(() =>
            {
                if (blockMovement) m_IsMoving = false;
            });
    }

    private IEnumerator LerpToPosition(Vector3 targetPosition, bool blockMovement, float duration = 0)
    {
        if (blockMovement) m_IsMoving = true; // During the perspective change, we want to block the player movement.

        float elapsedTime = 0f;
        // If the duration is the default value, we use the lerp duration from the InGameManager.
        duration = (duration == 0) ? InGameManager.Instance.m_MovementLerpDuration : duration;
        Vector3 startPosition = transform.position;

        while (elapsedTime < duration)
        {
            // If the player gets hit while moving, we stop the movement and return to the previous position when done
            if (m_PlayerHealth.Hit && m_IsAlive)
            {
                while (m_PlayerHealth.Hit) yield return null;

                m_CurrentIndex = m_PreviousIndex;
                targetPosition = startPosition;
                startPosition = transform.position;

                elapsedTime = 0f;
                duration /= 3f;
            }

            while (InGameManager.Instance.IsGamePaused()) yield return null; // Wait until the game is unpaused to continue moving

            transform.position = Vector3.Lerp(startPosition, targetPosition, elapsedTime / duration);
            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }

        transform.position = targetPosition;

        if (blockMovement) m_IsMoving = false;
    }
    #endregion

    #region Other Helper Methods
    private IEnumerator LerpRotation(Quaternion targetRotation)
    {
        float elapsedTime = 0;
        float duration = InGameManager.Instance.m_RotationLerpDuration;
        Quaternion originalRotation = transform.rotation;

        while (elapsedTime < duration)
        {
            while (InGameManager.Instance.IsGamePaused()) yield return null; // Wait until the game is unpaused to continue rotating

            transform.rotation = Quaternion.Lerp(originalRotation, targetRotation, elapsedTime / duration);
            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }
        transform.rotation = targetRotation;

        elapsedTime = 0;
        while (elapsedTime < duration)
        {
            while (InGameManager.Instance.IsGamePaused()) yield return null; // Same as before

            transform.rotation = Quaternion.Lerp(targetRotation, Quaternion.identity, elapsedTime / duration);
            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }
        transform.rotation = Quaternion.identity;
    }

    private IEnumerator LerpScale(Vector3 targetScale, float duration = 3f)
    {
        float elapsedTime = 0;
        Vector3 originalScale = transform.localScale;
        while (elapsedTime < duration)
        {
            transform.localScale = Vector3.Lerp(originalScale, targetScale, elapsedTime / duration);
            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }
    }
    #endregion
}