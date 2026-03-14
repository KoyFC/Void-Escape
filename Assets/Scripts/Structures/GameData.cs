using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;

public static class GameData
{
    #region Variables
    public static bool GameInitialized { get; private set; } = false;
    public static string DefaultName { get; private set; }
    public static int StartingCredits { get; private set; }
    public static string DefaultShipID { get; private set; }
    public static string DefaultColorID { get; private set; }

    public static string CurrentName { get; set; } = "Coolship";
    public static HashSet<string> UnlockedShips { get; private set; } = new();
    public static HashSet<string> UnlockedColors { get; private set; } = new();

    public static CreditsData Credits { get; private set; } = new();
    public static LeaderboardData Leaderboard { get; private set; } = new();
    public static SettingsData Settings { get; private set; } = new();
    #endregion

    #region Methods
    public static void Initialize(DefaultGameData defaultData)
    {
        // Assign the default IDs so they can be accessed from anywhere. If loading any of them fails, these will be used.
        DefaultName = defaultData.DefaultName;
        StartingCredits = defaultData.StartingCredits;
        DefaultShipID = defaultData.ShipDataSO?.ID;
        DefaultColorID = defaultData.ColorDataSO?.ID;

        // Load the game data from the save files. If the files don't exist, the values will be the default ones initialized inside the SaveSystem.
        SaveSystem.Load();

        GameInitialized = true;
    }

    public static void UnlockData(ItemDataSO item)
    {
        if (item == null)
        {
            Debug.LogWarning("Attempted to unlock a null item.");
            return;
        }

        if (string.IsNullOrEmpty(item.ID)) return;

        if (item.Type == ItemDataSO.ItemType.Ship)
        {
            UnlockedShips.Add(item.ID);
        }
        else if (item.Type == ItemDataSO.ItemType.Color)
        {
            UnlockedColors.Add(item.ID);
        }
        else
        {
            Debug.LogWarning("Invalid item type for unlocking: " + item.Type);
            return;
        }

        SaveSystem.Save();
    }

    public static bool IsItemUnlocked(ItemDataSO item)
    {
        if (item == null) return false;

        switch (item.Type)
        {
            case ItemDataSO.ItemType.Ship:
                return UnlockedShips.Contains(item.ID);
            case ItemDataSO.ItemType.Color:
                return UnlockedColors.Contains(item.ID);
            default:
                Debug.LogWarning("Invalid item type.");
                return false;
        }
    }

    public static void ResetAll()
    {
        ResetPlayerData();

        Leaderboard.Reset();
    }

    public static void ResetPlayerData()
    {
        CurrentName = "CoolShip";
        UnlockedShips.Clear();
        UnlockedColors.Clear();

        Credits.Reset();
    }
    #endregion

    #region Saving and Loading
    // This method is called by the SaveSystem script to save the data to the corresponding structs.
    public static void Save(ref PlayerSaveData playerData, ref LeaderboardSaveData leaderboardData, ref SettingsSaveData settingsData)
    {
        playerData.currentName = CurrentName;
        playerData.credits = Credits;
        playerData.unlockedShipTypes = UnlockedShips;
        playerData.unlockedShipColors = UnlockedColors;

        leaderboardData.leaderboard = Leaderboard;

        settingsData.targetFPS = Application.targetFrameRate;
        settingsData.motionControls = Settings.MotionControls;
        settingsData.touchControls = Settings.TouchControls;
        settingsData.dynamicResolution = Settings.DynamicResolution;
    }

    // Method overloading WAHOO! These methods are called by the SaveSystem script.
    public static void Load(PlayerSaveData playerData)
    {
        CurrentName = playerData.currentName;
        Credits.Set(playerData.credits);
        UnlockedShips = playerData.unlockedShipTypes;
        UnlockedColors = new HashSet<string>(playerData.unlockedShipColors);
    }

    public static void Load(LeaderboardSaveData leaderboardData)
    {
        Leaderboard = new(leaderboardData.leaderboard);
    }

    public static void Load(SettingsSaveData settingsData)
    {
        Application.targetFrameRate = settingsData.targetFPS;
        Settings.MotionControls = settingsData.motionControls;
        Settings.TouchControls = settingsData.touchControls;
        Settings.DynamicResolution = settingsData.dynamicResolution;
    }
    #endregion
}

#region Structures
public class CreditsData
{
    private int m_Credits = 0;

    public event Action<int> OnCreditsChanged;

    public static implicit operator int(CreditsData credits)
    {
        return credits.m_Credits;
    }

    public void Add(int amount)
    {
        m_Credits += amount;
        OnCreditsChanged?.Invoke(m_Credits);
    }

    public void Remove(int amount)
    {
        m_Credits -= amount;
        OnCreditsChanged?.Invoke(m_Credits);
    }

    public void Set(int amount)
    {
        m_Credits = amount;
        OnCreditsChanged?.Invoke(m_Credits);
    }

    public void Reset()
    {
        this.Set(0);
    }
}

public class LeaderboardData
{
    private List<PlayerScore> m_Leaderboard = new();

    public LeaderboardData()
    {
        m_Leaderboard = new List<PlayerScore>();
    }

    public LeaderboardData(IEnumerable<PlayerScore> scores)
    {
        m_Leaderboard = scores.OrderByDescending(s => s.score).ToList();
    }

    public static implicit operator List<PlayerScore>(LeaderboardData leaderboard)
    {
        return leaderboard.m_Leaderboard;
    }

    public void AddScore(int score)
    {
        PlayerScore newPlayer = new PlayerScore(GameData.CurrentName, score);

        m_Leaderboard.Add(newPlayer);
        m_Leaderboard = m_Leaderboard.OrderByDescending(s => s.score).ToList();
    }

    public void AddScore(int score, string playerName)
    {
        PlayerScore newScore = new PlayerScore(playerName, score);
        AddScore(newScore);
    }

    public void AddScore(PlayerScore score)
    {
        m_Leaderboard.Add(score);
        m_Leaderboard = m_Leaderboard.OrderByDescending(s => s.score).ToList();
    }

    public void Reset()
    {
        m_Leaderboard.Clear();
    }
}

public struct PlayerScore
{
    public string playerName;
    public int score;

    public PlayerScore(string name, int score)
    {
        playerName = name;
        this.score = score;
    }
}

public class SettingsData
{
    public int TargetFPS { get; set; }
    public bool MotionControls { get; set; }
    public bool TouchControls { get; set; }
    public bool DynamicResolution { get; set; }

    public void Reset()
    {
        TargetFPS = 60; // Default FPS
        MotionControls = true; // Default motion controls
        TouchControls = false; // Default touch controls
        DynamicResolution = false; // Default dynamic resolution
    }
}
#endregion