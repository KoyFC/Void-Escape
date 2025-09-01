using UnityEngine;

// Script that handles the player data during the execution. Also saves and loads the data automatically.
public class Bootstrapper : MonoBehaviour
{
    #region Variables
    private static Bootstrapper m_Instance = null;
    public static Bootstrapper Instance => m_Instance;

    [SerializeField] private DefaultGameData m_DefaultData = new();
    [SerializeField] private LanguageDatabaseSO m_LanguageDatabase = null;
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

            GameData.Initialize(m_DefaultData);
            DialogueManager.Initialize(m_LanguageDatabase, m_DefaultData.DefaultLanguage);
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
}

#region Structures
[System.Serializable]
public class DefaultGameData
{
    public string DefaultName;
    public int StartingCredits;
    public ShipDataSO ShipDataSO;
    public ColorDataSO ColorDataSO;
    public LanguageDataSO DefaultLanguage;

    public DefaultGameData()
    {
        DefaultName = "CoolShip";
        StartingCredits = 0;
        ShipDataSO = null;
        ColorDataSO = null;
        DefaultLanguage = null;
    }
}
#endregion