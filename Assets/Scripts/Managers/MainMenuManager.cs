using UnityEngine;
using UnityEngine.UI;
using System;
using System.Text;
using System.Linq;
using System.Collections;
using TMPro;
using DG.Tweening;
using System.Collections.Generic;

public class MainMenuManager : MonoBehaviour
{
    #region Singleton
    private static MainMenuManager m_Instance = null;
    public static MainMenuManager Instance => m_Instance;
    #endregion

    #region Variables
    [Header("Spaceship Model Settings")]
    [SerializeField] private Transform m_Spawnpoint = null;
    [SerializeField] private Transform m_SpaceshipParent = null;
    [SerializeField] private float m_RotationSpeed = 20f;
    private Transform m_Spaceship = null;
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
        // UpdateLeaderboard(SaveSystem.m_SaveData.leaderboardData);
        UpdateLeaderboard();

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
        // CurrencyManager.Instance.OnCreditsChanged += UpdateCreditText;
        // UpdateCreditText(CurrencyManager.Instance.Credits);

        // ShopManager.Instance.OnDataUnlocked += UpdateShipTypeLocks;
        // ShopManager.Instance.OnDataUnlocked += UpdateShipColorLocks;

        SpaceshipManager.OnSpaceshipInstantiated += (spaceship) => m_Spaceship = spaceship;
    }

    private void OnDisable()
    {
        // CurrencyManager.Instance.OnCreditsChanged -= UpdateCreditText;

        // ShopManager.Instance.OnDataUnlocked -= UpdateShipTypeLocks;
        // ShopManager.Instance.OnDataUnlocked -= UpdateShipColorLocks;

        SpaceshipManager.OnSpaceshipInstantiated -= (spaceship) => m_Spaceship = spaceship;
    }
    #endregion

    #region Helper Methods
    private void InstantiateSpaceship()
    {
        if (m_Spaceship != null)
        {
            m_SpawnRotation = m_Spaceship.rotation;
        }

        Vector3 spawnPosition = m_Spawnpoint.position;

        // Assigning the returned value to the variable is NOT needed, but it helps with clarity
        m_Spaceship = SpaceshipManager.Instance.InstantiateCurrentSpaceship(spawnPosition, m_SpawnRotation, m_SpaceshipParent);
    }
    #endregion

    #region UI Methods
    private void UpdateAllUIElements()
    {
        m_InputField.text = GameData.CurrentName;

        UpdateTargetFramerateDropdown();
        UpdateMotionControlsDropdown();
        UpdateDynamicResolutionDropdown();

        // UpdateShipTypeLocks();
        // UpdateShipColorLocks();
    }

    // Locks for the select screen, not the shop
    // private void UpdateShipTypeLocks()
    // {
    //     for (int i = 0; i < m_ShipTypeSettingsButtons.Length; i++)
    //     {
    //         ShipTypeButton button = m_ShipTypeSettingsButtons[i];

    //         if (GameData.UnlockedShips.Contains(button.shipType))
    //         { // Can interact with the button
    //             button.iconImage.enabled = false;
    //             button.iconImage.raycastTarget = false;
    //             button.button.interactable = true;

    //             foreach (Transform child in button.iconObject.transform)
    //             {
    //                 child.gameObject.SetActive(false);
    //             }
    //         }
    //         else
    //         { // Cannot interact with the button
    //             button.iconImage.enabled = true;
    //             button.iconImage.raycastTarget = true;
    //             button.button.interactable = false;

    //             foreach (Transform child in button.iconObject.transform)
    //             {
    //                 child.gameObject.SetActive(true);
    //             }
    //         }
    //         m_ShipTypeSettingsButtons[i] = button;
    //     }
    // }

    // private void UpdateShipColorLocks()
    // {
    //     for (int i = 0; i < m_ShipColorSettingsButtons.Length; i++)
    //     {
    //         ShipColorButton button = m_ShipColorSettingsButtons[i];

    //         if (i < GameData.UnlockedColors.Count && GameData.UnlockedColors.Contains(button.shipColor))
    //         { // Can interact
    //             button.iconImage.enabled = false;
    //             button.iconImage.raycastTarget = false;
    //             button.button.interactable = true;
    //         }
    //         else
    //         { // Cannot interact
    //             button.iconImage.enabled = true;
    //             button.iconImage.raycastTarget = true;
    //             button.button.interactable = false;
    //         }
    //         m_ShipColorSettingsButtons[i] = button;
    //     }
    // }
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
        if (GameData.Settings.MotionControls && !GameData.Settings.TouchControls) // Gyro
        {
            m_MotionControlsDropdown.value = 0;
        }
        else if (!GameData.Settings.MotionControls && GameData.Settings.TouchControls) // Touch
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
        m_DynamicResolutionDropdown.value = GameData.Settings.DynamicResolution ? 1 : 0;
    }
    #endregion

    #region Other UI Updates
    private void UpdateCreditText(int newCredits)
    {
        m_CreditText.text = newCredits.ToString() + (newCredits == 1 ? " credit" : " credits");
    }

    private void UpdateLeaderboard()
    {
        // Sorting
        // data.leaderboard = data.leaderboard.OrderByDescending(score => score.score).ToList();

        StringBuilder sb = new();
        List<PlayerScore> leaderboard = GameData.Leaderboard;

        for (int i = 0; i < leaderboard.Count; i++)
        {
            if (i >= 10) break;

            sb.Append((i + 1).ToString())
              .Append(". ")
              .Append(leaderboard[i].playerName)
              .Append(" - ")
              .Append(leaderboard[i].score.ToString())
              .Append(" points\n");
        }

        for (int i = leaderboard.Count; i < 10; i++)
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
            m_InputField.text = GameData.CurrentName;
            return;
        }

        GameData.CurrentName = name;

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
                GameData.Settings.MotionControls = true;
                GameData.Settings.TouchControls = false;
                break;
            case 1: // Touch
                GameData.Settings.MotionControls = false;
                GameData.Settings.TouchControls = true;
                break;
            case 2: // No gyro, no touch buttons (controller or keyboard)
                GameData.Settings.MotionControls = false;
                GameData.Settings.TouchControls = false;
                break;
        }

        SaveSystem.Save();
    }

    public void SetGraphicsMode(int graphicsMode)
    {
        bool active = graphicsMode == 1 ? true : false;
        GameData.Settings.DynamicResolution = active;

        SaveSystem.Save();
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

    #region Resetting
    public void ResetData(int dataToReset)
    {
        SaveSystem.DeleteFile(dataToReset);
        switch (dataToReset)
        {
            case 0:
                ResetPlayerData();
                break;
            case 1:
                ResetLeaderboardData();
                break;
            case 2:
                ResetSettingsData();
                break;
            case 3:
                ResetPlayerData();
                ResetLeaderboardData();
                ResetSettingsData();
                break;
        }
        SaveSystem.Save();

        FadeManager.Instance.FadeInAndLoadScene("MainMenuScene");
    }

    private void ResetPlayerData()
    {
        GameData.ResetPlayerData();

        CurrentSpaceship.Initialize(GameData.DefaultShipID, GameData.DefaultColorID);

        Destroy(gameObject); // This is so that the GameManager will re-initialize properly. It otherwise causes NullReferenceExceptions when trying to access from MainMenuManager and ShopManager.
    }

    private void ResetLeaderboardData()
    {
        GameData.Leaderboard.Reset();
    }

    private void ResetSettingsData()
    {
        GameData.Settings.Reset();
    }
    #endregion
}

#region Structures
[Serializable]
public struct ShipTypeButton
{
    public string shipType;
    public Button button;
    public GameObject iconObject;
    public Image iconImage;
}

[Serializable]
public struct ShipColorButton
{
    public string shipColor;
    public Button button;
    public GameObject iconObject;
    public Image iconImage;
}
#endregion