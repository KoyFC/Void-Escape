using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerInputScript : MonoBehaviour
{
    #region Singleton
    private static PlayerInputScript m_Instance = null;
    public static PlayerInputScript Instance => m_Instance;
    #endregion

    #region Variables
    [Header("Pause Menu")]
    [Space, SerializeField] private GameObject m_PauseCanvas = null;
    [SerializeField] private GameObject m_PauseMenuPanel = null;
    [SerializeField] private GameObject m_ReturnToMainMenuPanel = null;
    [SerializeField] private GameObject m_PauseButton = null;
    [Space, SerializeField] private GameObject m_ObjectToSelect = null;

    private PlayerInput m_PlayerInput = null;

    private bool m_PreviousPressed = false;
    private bool m_NextPressed = false;
    private bool m_FireHeld = false;
    private bool m_Fire2Held = false;
    private bool m_PausePressed = false;
    private Vector3 m_Accelerometer = Vector3.zero;
    #endregion

    #region Properties
    public bool PreviousPressed => m_PreviousPressed;
    public bool NextPressed => m_NextPressed;
    public bool FireHeld => m_FireHeld;
    public bool Fire2Held => m_Fire2Held;
    public bool PausePressed => m_PausePressed;
    public Vector3 AccelerometerInput => m_Accelerometer;
    #endregion

    #region Events
    public event Action OnMovementPressed;
    #endregion

    void Awake()
    {
        if (m_Instance == null)
        {
            m_Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        if (Accelerometer.current != null)
        {
            InputSystem.EnableDevice(Accelerometer.current);
        }
    }

    void Start()
    {
        m_PlayerInput = GetComponent<PlayerInput>();
    }

    void Update()
    {
        HandleInput();
        HandleEvents();
        CheckForPause();
    }

    void OnDisable()
    {
        m_FireHeld = false;
    }

    private void HandleInput()
    {
        m_PreviousPressed = m_PlayerInput.actions["Previous"].WasPressedThisFrame();

        m_NextPressed = m_PlayerInput.actions["Next"].WasPressedThisFrame();

        if (InGameManager.Instance != null && InGameManager.Instance.m_InvertedControls)
        {
            bool aux = m_PreviousPressed;
            m_PreviousPressed = m_NextPressed;
            m_NextPressed = aux;
        }

        m_Fire2Held = m_PlayerInput.actions["Fire2"].IsPressed();
        m_FireHeld = m_PlayerInput.actions["Fire"].IsPressed() && !m_Fire2Held;

        m_PausePressed = m_PlayerInput.actions["Pause"].WasPressedThisFrame();

        if (Accelerometer.current != null)
        {
            m_Accelerometer = Accelerometer.current.acceleration.ReadValue();
        }
    }

    private void HandleEvents()
    {
        if (m_PreviousPressed || m_NextPressed || Mathf.Abs(m_Accelerometer.x) > 0.05f || Mathf.Abs(m_Accelerometer.y) > 0.05f)
        {
            OnMovementPressed?.Invoke();
        }
    }

    private void CheckForPause()
    {
        // We don't want to pause the gameif the game has not started yet or if the escape menu is active
        if (!m_PausePressed || !InGameManager.Instance.HasGameStarted() || InGameUIManager.Instance.IsEscapeCanvasActive()) return;
        
        if (InGameManager.Instance.IsGamePaused()) // Unpause
        {
            InGameManager.Instance.PauseGame(false);

            m_PauseCanvas.SetActive(false); // Since the manus are children of the canvas, we don't need to disable them individually
            m_PauseButton.SetActive(true);
        }
        else // Pause
        {
            InGameManager.Instance.PauseGame(true);

            m_PauseCanvas.SetActive(true);
            m_PauseMenuPanel.SetActive(true);
            m_ReturnToMainMenuPanel.SetActive(false); // We need to ensure that the return panel is disabled and the pause panel is enabled
            m_PauseButton.SetActive(false);
            EventSystem.current.SetSelectedGameObject(m_ObjectToSelect);
        }

        SoundManager.Instance.PlayButtonClickSound();
    }

    public void DisableInput()
    {
        this.enabled = false;
    }
}
