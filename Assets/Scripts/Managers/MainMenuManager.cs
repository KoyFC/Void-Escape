using UnityEngine;
using UnityEngine.UI;
using System;
using System.Text;
using System.Linq;
using System.Collections;
using TMPro;
using DG.Tweening;

public class MainMenuManager : MonoBehaviour
{
    #region Singleton
    private static MainMenuManager m_Instance = null;
    public static MainMenuManager Instance => m_Instance;
    #endregion

    #region Variables
    [Header("Spaceship Model Settings")]
    [SerializeField] private Transform m_Spawnpoint = null;
    [SerializeField] private float m_RotationSpeed = 20f;
    private PlayerColorController m_Spaceship = null;
    private Quaternion m_SpawnRotation = Quaternion.identity;

    [Header("Fading")]
    [SerializeField] private float m_UIFadeTime = 1f;

    [Header("UI Elements")]
    [SerializeField] private CanvasGroup m_MainMenuCanvas = null;

    [Space]
    [SerializeField] private TextMeshProUGUI m_CreditText = null;
    [SerializeField] private TextMeshProUGUI m_LeaderboardText = null;
    [SerializeField] private TMP_InputField m_InputField = null;

    [Space]
    [SerializeField] private TMP_Dropdown m_TargetFramerateDropdown = null;
    [SerializeField] private TMP_Dropdown m_MotionControlsDropdown = null;
    [SerializeField] private TMP_Dropdown m_DynamicResolutionDropdown = null;

    [Space]
    [SerializeField] private ShipTypeButton[] m_ShipTypeSettingsButtons = null;
    [SerializeField] private ShipColorButton[] m_ShipColorSettingsButtons = null;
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
            Destroy(gameObject);
        }

        m_SpawnRotation = m_Spawnpoint.rotation;
    }

    private void Start()
    {
        UpdateLeaderboard(SaveSystem.m_SaveData.leaderboardData);

        InstantiateSpaceship();
        UpdateAllUIElements();
    }

    private void Update()
    {
        // Rotate spaceship around the global Y axis
        m_Spaceship.transform.Rotate(Vector3.up, m_RotationSpeed * Time.deltaTime);
    }

    private void OnEnable()
    {
        CurrencyManager.Instance.OnCreditsChanged += UpdateCreditText;
        UpdateCreditText(CurrencyManager.Instance.Credits);

        ShopManager.Instance.OnDataUnlocked += UpdateShipTypeLocks;
        ShopManager.Instance.OnDataUnlocked += UpdateShipColorLocks;

        SpaceshipManager.Instance.OnShipTypeChanged += InstantiateSpaceship;
        SpaceshipManager.Instance.OnShipColorChanged += () => m_Spaceship.SetColor(GameManager.Instance.m_CurrentSpaceShip.colorDataSO);
    }

    private void OnDisable()
    {
        CurrencyManager.Instance.OnCreditsChanged -= UpdateCreditText;

        ShopManager.Instance.OnDataUnlocked -= UpdateShipTypeLocks;
        ShopManager.Instance.OnDataUnlocked -= UpdateShipColorLocks;

        SpaceshipManager.Instance.OnShipTypeChanged -= InstantiateSpaceship;
        SpaceshipManager.Instance.OnShipColorChanged -= () => m_Spaceship.SetColor(GameManager.Instance.m_CurrentSpaceShip.colorDataSO);
    }
    #endregion

    #region Helper Methods
    private void InstantiateSpaceship()
    {
        SpaceshipAttributes currentSpaceShip = GameManager.Instance.m_CurrentSpaceShip;

        if (m_Spaceship != null)
        {
            m_SpawnRotation = m_Spaceship.transform.rotation;
            Destroy(m_Spaceship.gameObject);
        }

        Vector3 spawnPosition = m_Spawnpoint.position + SpaceshipManager.Instance.GetSpawnOffset(currentSpaceShip.shipType);

        m_Spaceship = SpaceshipManager.Instance.InstantiateCurrentSpaceship(spawnPosition, m_SpawnRotation);
    }
    #endregion

    #region UI Methods
    private void UpdateAllUIElements()
    {
        m_InputField.text = GameManager.Instance.m_CurrentName;

        UpdateTargetFramerateDropdown();
        UpdateMotionControlsDropdown();
        UpdateDynamicResolutionDropdown();

        UpdateShipTypeLocks();
        UpdateShipColorLocks();
        ShopManager.Instance.UpdateShipTypeShop();
        ShopManager.Instance.UpdateShipColorShop();
    }

    // Locks for the select screen, not the shop
    private void UpdateShipTypeLocks()
    {
        for (int i = 0; i < m_ShipTypeSettingsButtons.Length; i++)
        {
            ShipTypeButton button = m_ShipTypeSettingsButtons[i];

            if (i < GameManager.Instance.m_UnlockedShips.Count && GameManager.Instance.m_UnlockedShips[button.shipType])
            { // Can interact with the button
                button.iconImage.enabled = false;
                button.iconImage.raycastTarget = false;
                button.button.interactable = true;

                foreach (Transform child in button.iconObject.transform)
                {
                    child.gameObject.SetActive(false);
                }
            }
            else
            { // Cannot interact with the button
                button.iconImage.enabled = true;
                button.iconImage.raycastTarget = true;
                button.button.interactable = false;

                foreach (Transform child in button.iconObject.transform)
                {
                    child.gameObject.SetActive(true);
                }
            }
            m_ShipTypeSettingsButtons[i] = button;
        }
    }

    private void UpdateShipColorLocks()
    {
        for (int i = 0; i < m_ShipColorSettingsButtons.Length; i++)
        {
            ShipColorButton button = m_ShipColorSettingsButtons[i];

            if (i < GameManager.Instance.m_UnlockedColors.Count && GameManager.Instance.m_UnlockedColors[button.shipColor])
            { // Can interact
                button.iconImage.enabled = false;
                button.iconImage.raycastTarget = false;
                button.button.interactable = true;
            }
            else
            { // Cannot interact
                button.iconImage.enabled = true;
                button.iconImage.raycastTarget = true;
                button.button.interactable = false;
            }
            m_ShipColorSettingsButtons[i] = button;
        }
    }
    #endregion

    #region Settings UI Updates
    private void UpdateTargetFramerateDropdown()
    {
        switch (Application.targetFrameRate)
        {
            case -1:
                m_TargetFramerateDropdown.value = 0;
                break;
            case 60:
                m_TargetFramerateDropdown.value = 1;
                break;
            case 120:
                m_TargetFramerateDropdown.value = 2;
                break;
            case 144:
                m_TargetFramerateDropdown.value = 3;
                break;
            case 200:
                m_TargetFramerateDropdown.value = 4;
                break;
            default:
                m_TargetFramerateDropdown.value = 1;
                break;
        }
    }

    private void UpdateMotionControlsDropdown()
    {
        if (GameManager.Instance.m_MotionControls && !GameManager.Instance.m_TouchControls) // Gyro
        {
            m_MotionControlsDropdown.value = 0;
        }
        else if (!GameManager.Instance.m_MotionControls && GameManager.Instance.m_TouchControls) // Touch
        {
            m_MotionControlsDropdown.value = 1;
        }
        else
        {
            m_MotionControlsDropdown.value = 2;
        }
    }

    private void UpdateDynamicResolutionDropdown()
    {
        m_DynamicResolutionDropdown.value = GameManager.Instance.m_DynamicResolutionActive ? 1 : 0;
    }
    #endregion

    #region Other UI Updates
    private void UpdateCreditText(int newCredits)
    {
        m_CreditText.text = newCredits.ToString() + (newCredits == 1 ? " credit" : " credits");
    }

    private void UpdateLeaderboard(LeaderboardSaveData data)
    {
        // Sorting
        data.leaderboard = data.leaderboard.OrderByDescending(score => score.score).ToList();

        StringBuilder sb = new();

        for (int i = 0; i < data.leaderboard.Count; i++)
        {
            if (i >= 10) break;

            sb.Append((i + 1).ToString())
              .Append(". ")
              .Append(data.leaderboard[i].playerName)
              .Append(" - ")
              .Append(data.leaderboard[i].score.ToString())
              .Append(" points\n");
        }

        for (int i = data.leaderboard.Count; i < 10; i++)
        {
            sb.Append((i + 1).ToString())
              .Append(". \n");
        }

        // Finally, set the text of the leaderboard UI text
        m_LeaderboardText.text = sb.ToString();
    }
    #endregion

    #region Public Methods
    public void SetCurrentName(string name)
    {
        if (name == "")
        {
            m_InputField.text = GameManager.Instance.m_CurrentName;
            return;
        }

        GameManager.Instance.m_CurrentName = name;

        SaveSystem.Save();
    }

    // Toggles the spaceship model visibility in the main menu. Called by some buttons
    public void SetShipModelActive(bool active)
    {
        m_Spaceship.gameObject.SetActive(active);
    }

    public void SetTargetFramerate(int fps)
    {
        switch (fps)
        {
            case 0:
                fps = -1;
                break;
            case 1:
                fps = 60;
                break;
            case 2:
                fps = 120;
                break;
            case 3:
                fps = 144;
                break;
            default:
                fps = 200;
                break;
        }

        Application.targetFrameRate = fps;

        SaveSystem.Save();
    }

    public void SetMotionControls(int motionControls)
    {
        switch (motionControls)
        {
            case 0: // Gyro
                GameManager.Instance.m_MotionControls = true;
                GameManager.Instance.m_TouchControls = false;
                break;
            case 1: // Touch
                GameManager.Instance.m_MotionControls = false;
                GameManager.Instance.m_TouchControls = true;
                break;
            case 2: // No gyro, no touch buttons (controller or keyboard)
                GameManager.Instance.m_MotionControls = false;
                GameManager.Instance.m_TouchControls = false;
                break;
        }

        SaveSystem.Save();
    }

    public void SetGraphicsMode(int graphicsMode)
    {
        switch (graphicsMode)
        {
            case 0:
                GameManager.Instance.m_DynamicResolutionActive = false;
                break;
            case 1:
                GameManager.Instance.m_DynamicResolutionActive = true;
                break;
        }

        SaveSystem.Save();
    }

    public void ResetData(int dataToReset)
    {
        GameManager.Instance.ResetData(dataToReset);

        FadeManager.Instance.FadeInAndLoadScene("MainMenuScene");
    }

    public void SceneTransitionForUI(string sceneName)
    {
        StartCoroutine(SceneTransitionCoroutine(sceneName));
    }

    private IEnumerator SceneTransitionCoroutine(string sceneName)
    {
        yield return m_MainMenuCanvas.DOFade(0f, m_UIFadeTime).WaitForCompletion();

        // Fade in the black panel and load the new scene
        FadeManager.Instance.FadeInAndLoadScene(sceneName);
    }
    #endregion
}

#region Structures
[Serializable]
public struct ShipTypeButton
{
    public ShipType shipType;
    public Button button;
    public GameObject iconObject;
    public Image iconImage;
}

[Serializable]
public struct ShipColorButton
{
    public ShipColor shipColor;
    public Button button;
    public GameObject iconObject;
    public Image iconImage;
}
#endregion