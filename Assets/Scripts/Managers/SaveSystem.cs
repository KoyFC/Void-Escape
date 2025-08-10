using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;

// Script that handles the saving and loading of the game data.
public class SaveSystem
{
    #region Save Data
    public static SaveData m_SaveData = new();
    
    [Serializable]
    public struct SaveData
    {
        public PlayerSaveData playerData;
        public LeaderboardSaveData leaderboardData;
        public SettingsSaveData settingsData;
    }
    #endregion

    #region File Paths
    private static string SaveDataFileName()
    {
        string saveFile = Application.persistentDataPath + "/saveData.kfc";
        return saveFile;
    }

    private static string LeaderboardFileName()
    {
        string leaderboardFile = Application.persistentDataPath + "/leaderboardData.kfc";
        return leaderboardFile;
    }

    private static string SettingsFileName()
    {
        string settingsFile = Application.persistentDataPath + "/playerSettings.kfc";
        return settingsFile;
    }
    #endregion

    #region Save
    public static void Save()
    {
        HandleSaveData();
        SavePlayerData();
        SaveLeaderboardData();
        SaveSettingsData();

        ES3.CreateBackup(SaveDataFileName());
        ES3.CreateBackup(LeaderboardFileName());
        ES3.CreateBackup(SettingsFileName());
    }

    public static void SavePlayerData()
    {
        SaveDataToFile("currentName", m_SaveData.playerData.currentName, SaveDataFileName());
        SaveDataToFile("credits", m_SaveData.playerData.credits, SaveDataFileName());
        SaveDataToFile("unlockedShipTypes", m_SaveData.playerData.unlockedShipTypes, SaveDataFileName());
        SaveDataToFile("unlockedShipColors", m_SaveData.playerData.unlockedShipColors, SaveDataFileName());
        SaveDataToFile("currentShipType", CurrentSpaceship.ShipType, SaveDataFileName());
        SaveDataToFile("currentShipColor", CurrentSpaceship.ShipColor, SaveDataFileName());
    }

    public static void SaveLeaderboardData()
    {
        SaveDataToFile("leaderboard", m_SaveData.leaderboardData.leaderboard, LeaderboardFileName());
    }

    public static void SaveSettingsData()
    {
        SaveDataToFile("targetFPS", m_SaveData.settingsData.targetFPS, SettingsFileName());
        SaveDataToFile("motionControls", m_SaveData.settingsData.motionControls, SettingsFileName());
        SaveDataToFile("touchControls", m_SaveData.settingsData.touchControls, SettingsFileName());
        SaveDataToFile("dynamicResolution", m_SaveData.settingsData.dynamicResolution, SettingsFileName());
    }

    public static void HandleSaveData()
    {
        GameData.Save(ref m_SaveData.playerData, ref m_SaveData.leaderboardData, ref m_SaveData.settingsData);
    }
    #endregion

    #region Load
    public static void Load()
    {
        LoadSaveData();
        LoadLeaderboardData();
        LoadSettingsData();
    }

    private static void SaveDataToFile<T>(string key, T data, string fileName)
    {
        ES3.Save(key, data, fileName);
    }

    // POO Classes coming in clutch
    private static T CheckAndLoad<T>(string key, string fileName, T defaultValue)
    {
        try
        {
            if (ES3.KeyExists(key, fileName))
            {
                T value = ES3.Load(key, fileName, defaultValue);
                if (value == null) value = defaultValue; // Ensure we return a valid default if the loaded value is null.
                return value;
            }
        }
        catch (Exception e)
        {
#if UNITY_EDITOR
            Debug.LogWarning($"Failed to load key '{key}' from '{fileName}': {e.Message}. Trying to load backup.");
#endif

            if (ES3.RestoreBackup(fileName))
            {
                // If the backup was restored successfully, try loading again.
                return CheckAndLoad(key, fileName, defaultValue);
            }

#if UNITY_EDITOR
            Debug.LogWarning($"Failed to load backup of key '{key}' from '{fileName}': {e.Message}. Resetting to default.");
#endif

            // If the save is corrupt, we delete the file and re-save the default value.
            if (File.Exists(fileName)) File.Delete(fileName);
            ES3.Save(key, defaultValue, fileName);
        }

        return defaultValue;
    }

    private static void LoadSaveData()
    {
        m_SaveData.playerData.currentName = CheckAndLoad("currentName", SaveDataFileName(), "CoolShip");
        m_SaveData.playerData.credits = CheckAndLoad("credits", SaveDataFileName(), 0);

        string defaultShipID = GameManager.Instance.DefaultShip.ShipDataSO.ID;
        string defaultColorID = GameManager.Instance.DefaultShip.ColorDataSO.ID;

        HashSet<string> defaultShipTypeSet = new HashSet<string>
        {
            defaultShipID // Default ship is unlocked
        };
        m_SaveData.playerData.unlockedShipTypes = CheckAndLoad("unlockedShipTypes", SaveDataFileName(), defaultShipTypeSet);

        HashSet<string> defaultShipColorSet = new HashSet<string>
        {
            defaultColorID // Default color is unlocked
        };
        m_SaveData.playerData.unlockedShipColors = CheckAndLoad("unlockedShipColors", SaveDataFileName(), defaultShipColorSet);

        string currentShipType = CheckAndLoad("currentShipType", SaveDataFileName(), GameManager.Instance.DefaultShip.ShipDataSO.ID);
        string currentShipColor = CheckAndLoad("currentShipColor", SaveDataFileName(), GameManager.Instance.DefaultShip.ColorDataSO.ID);
        CurrentSpaceship.Initialize(currentShipType, currentShipColor);

        // Ensure that the default AND current ship and color are always unlocked in case the user tampers with save data.
        if (!m_SaveData.playerData.unlockedShipTypes.Contains(defaultShipID))
        {
            m_SaveData.playerData.unlockedShipTypes.Add(defaultShipID);
        }
        if (!m_SaveData.playerData.unlockedShipColors.Contains(defaultColorID))
        {
            m_SaveData.playerData.unlockedShipColors.Add(defaultColorID);
        }
        if (!m_SaveData.playerData.unlockedShipTypes.Contains(currentShipType))
        {
            m_SaveData.playerData.unlockedShipTypes.Add(currentShipType);
        }
        if (!m_SaveData.playerData.unlockedShipColors.Contains(currentShipColor))
        {
            m_SaveData.playerData.unlockedShipColors.Add(currentShipColor);
        }

        GameData.Load(m_SaveData.playerData);
    }

    private static void LoadLeaderboardData()
    {
        m_SaveData.leaderboardData.leaderboard = CheckAndLoad("leaderboard", LeaderboardFileName(), new List<PlayerScore>());

        // We don't really need to sort the leaderboard data before loading it, since it is handled in the MainMenuManager before displaying it.
        // However, I'll leave this commented out in case we want to sort it here in the future.
        // m_SaveData.leaderboardData.leaderboard = m_SaveData.leaderboardData.leaderboard.OrderByDescending(score => score.score).ToList();

        GameData.Load(m_SaveData.leaderboardData);
    }

    private static void LoadSettingsData()
    {
#if UNITY_ANDROID
        m_SaveData.settingsData.targetFPS = CheckAndLoad("targetFPS", SettingsFileName(), 60);
        m_SaveData.settingsData.motionControls = CheckAndLoad("motionControls", SettingsFileName(), true);
#else
        m_SaveData.settingsData.targetFPS = CheckAndLoad("targetFPS", SettingsFileName(), -1);
        m_SaveData.settingsData.motionControls = CheckAndLoad("motionControls", SettingsFileName(), false);
#endif
        m_SaveData.settingsData.touchControls = CheckAndLoad("touchControls", SettingsFileName(), false);
        m_SaveData.settingsData.dynamicResolution = CheckAndLoad("dynamicResolution", SettingsFileName(), false);

        // Apply settings
        GameData.Load(m_SaveData.settingsData);
    }

    public static void DeleteFile(int dataToDelete)
    {
        switch (dataToDelete)
        {
            case 0:
                File.Delete(SaveDataFileName());
                break;
            case 1:
                File.Delete(LeaderboardFileName());
                break;
            case 2:
                File.Delete(SettingsFileName());
                break;
            case 3:
                File.Delete(SaveDataFileName());
                File.Delete(LeaderboardFileName());
                File.Delete(SettingsFileName());
                break;
        }
    }
    #endregion
}

#region Save Data Structs
[Serializable]
public struct PlayerSaveData
{
    public string currentName;
    public int credits;
    public HashSet<string> unlockedShipTypes;
    public HashSet<string> unlockedShipColors;
}

[Serializable]
public struct LeaderboardSaveData
{
    public List<PlayerScore> leaderboard;
}

[Serializable]
public struct SettingsSaveData
{
    public int targetFPS;
    public bool motionControls;
    public bool touchControls;
    public bool dynamicResolution;
}
#endregion