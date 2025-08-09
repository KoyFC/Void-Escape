using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Script that handles the player data during the execution. Also saves and loads the data automatically.
public class GameManager : MonoBehaviour
{
    #region Structures
    [System.Serializable]
    public struct DefaultShipData
    {
        public ShipDataSO ShipDataSO;
        public ColorDataSO ColorDataSO;
    }
    #endregion

    #region Singleton
    private static GameManager m_Instance = null;
    public static GameManager Instance => m_Instance;
    #endregion

    #region Variables
    // Even if these variables are SerializeField, they are not meant to be modified in the inspector. They are here to be saved and loaded and check the values on the inspector.
    [SerializeField] private string m_CurrentName = "CoolShip";
    [SerializeField] private DefaultShipData m_DefaultShip = new();

    private List<PlayerScore> m_Leaderboard = new();
    private HashSet<string> m_UnlockedShips = new();
    private HashSet<string> m_UnlockedColors = new();

    private bool m_MotionControls = true; 
    private bool m_TouchControls = false;
    private bool m_DynamicResolutionActive = false;
    #endregion

    #region Properties
    public string CurrentName => m_CurrentName;
    public void SetCurrentName(string newName) => m_CurrentName = newName;
    public IReadOnlyCollection<string> UnlockedShips => m_UnlockedShips;
    public IReadOnlyCollection<string> UnlockedColors => m_UnlockedColors;
    public DefaultShipData DefaultShip => m_DefaultShip;

    public bool MotionControls => m_MotionControls;
    public bool TouchControls => m_TouchControls;
    public void SetControls(bool motionControls, bool touchControls)
    {
        m_MotionControls = motionControls;
        m_TouchControls = touchControls;
    }
    public bool DynamicResolutionActive => m_DynamicResolutionActive;
    public void SetDynamicResolution(bool active) => m_DynamicResolutionActive = active;
    #endregion

    #region Main Methods
    private void Awake()
    {
        // If we are on android, we want to set the screen orientation to landscape mode, but the user can choose if they want it left or right.
#if UNITY_ANDROID
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.orientation = ScreenOrientation.AutoRotation;
#endif

        if (m_Instance == null)
        {
            m_Instance = this;
            DontDestroyOnLoad(gameObject);

            // Load the game data from the save files. If the files don't exist, the values will be the default ones initialized inside the SaveSystem.
            SaveSystem.Load();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnApplicationQuit()
    {
        SaveSystem.Save();
    }
    #endregion

    #region Save and Load
    // This method is called by the SaveSystem script to save the data to the corresponding structs.
    public void Save(ref PlayerSaveData playerData, ref LeaderboardSaveData leaderboardData, ref SettingsSaveData settingsData)
    {
        playerData.currentName = m_CurrentName;
        playerData.credits = CurrencyManager.Instance.Credits;
        playerData.unlockedShipTypes = m_UnlockedShips.ToArray();
        playerData.unlockedShipColors = m_UnlockedColors.ToArray();

        leaderboardData.leaderboard = m_Leaderboard;

        settingsData.targetFPS = Application.targetFrameRate;
        settingsData.motionControls = m_MotionControls;
        settingsData.touchControls = m_TouchControls;
        settingsData.dynamicResolution = m_DynamicResolutionActive;
    }

    // Method overloading WAHOO! These methods are called by the SaveSystem script.
    public void Load(PlayerSaveData playerData)
    {
        m_CurrentName = playerData.currentName;
        CurrencyManager.Instance.SetCredits(playerData.credits);
        m_UnlockedShips = new HashSet<string>(playerData.unlockedShipTypes);
        m_UnlockedColors = new HashSet<string>(playerData.unlockedShipColors);

        // Ensure that the default ship and color are always unlocked in case the user tampers with save data.
        if (!m_UnlockedShips.Contains(m_DefaultShip.ShipDataSO.ID))
        {
            m_UnlockedShips.Add(m_DefaultShip.ShipDataSO.ID);
        }
        if (!m_UnlockedColors.Contains(m_DefaultShip.ColorDataSO.ID))
        {
            m_UnlockedColors.Add(m_DefaultShip.ColorDataSO.ID);
        }
    }

    public void Load(LeaderboardSaveData leaderboardData)
    {
        m_Leaderboard = leaderboardData.leaderboard;
    }

    public void Load(SettingsSaveData settingsData)
    {
        Application.targetFrameRate = settingsData.targetFPS;
        m_MotionControls = settingsData.motionControls;
        m_TouchControls = settingsData.touchControls;
        m_DynamicResolutionActive = settingsData.dynamicResolution;
    }
    #endregion

    #region Public Methods
    public bool IsItemUnlocked(ItemDataSO item)
    {
        if (item == null) return false;

        switch (item.Type)
        {
            case ItemDataSO.ItemType.Ship:
                return m_UnlockedShips.Contains(item.ID);
            case ItemDataSO.ItemType.Color:
                return m_UnlockedColors.Contains(item.ID);
            default:
                Debug.LogWarning("Invalid item type.");
                return false;
        }
    }

    // This method is called to add a new player to the leaderboard when a game ends.
    public void AddToLeaderboard(int score)
    {
        PlayerScore newPlayer;
        newPlayer.playerName = m_CurrentName;
        newPlayer.score = score;

        m_Leaderboard.Add(newPlayer);
    }

    // These methods are called by the ShopManager, which are in turn called by buttons to unlock ships and colors.
    public void UnlockData(ItemDataSO item)
    {
        if (item == null)
        {
            Debug.LogWarning("Attempted to unlock a null item.", this);
            return;
        }

        if (string.IsNullOrEmpty(item.ID)) return;

        if (item.Type == ItemDataSO.ItemType.Ship)
        {
            m_UnlockedShips.Add(item.ID);
        }
        else if (item.Type == ItemDataSO.ItemType.Color)
        {
            m_UnlockedColors.Add(item.ID);
        }
        else
        {
            Debug.LogWarning("Invalid item type for unlocking: " + item.Type, this);
            return;
        }

        SaveSystem.Save();
    }

    // This method is called by the MainMenuManager to reset the data.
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
    }
    #endregion

    #region Resetting
    private void ResetPlayerData()
    {
        m_CurrentName = "CoolShip";
        CurrencyManager.Instance.ResetCredits();

        m_UnlockedShips = null;
        m_UnlockedColors = null;

        CurrentSpaceship.Initialize(m_DefaultShip.ShipDataSO.ID, m_DefaultShip.ColorDataSO.ID);

        Destroy(gameObject); // This is so that the GameManager will re-initialize properly. It otherwise causes NullReferenceExceptions when trying to access from MainMenuManager and ShopManager.
    }

    private void ResetLeaderboardData()
    {
        m_Leaderboard.Clear();
    }

    private void ResetSettingsData()
    {
        Application.targetFrameRate = 60;
        m_MotionControls = true;
        m_TouchControls = false;
        m_DynamicResolutionActive = false;
    }
    #endregion
}