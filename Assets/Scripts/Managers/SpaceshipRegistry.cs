using UnityEngine;

public class SpaceshipRegistry : MonoBehaviour
{
    #region Singleton
    private static SpaceshipRegistry m_Instance = null;
    public static SpaceshipRegistry Instance
    {
        get
        {
            if (m_Instance == null)
            {
                m_Instance = FindFirstObjectByType<SpaceshipRegistry>();
                if (m_Instance == null)
                {
                    // Try to load from Resources if not found in scene
                    GameObject prefab = Resources.Load<GameObject>("Spaceship Registry");
                    if (prefab != null)
                    {
                        GameObject obj = Instantiate(prefab);
                        m_Instance = obj.GetComponent<SpaceshipRegistry>();
                        if (m_Instance == null)
                        {
                            m_Instance = obj.AddComponent<SpaceshipRegistry>();
                        }
                    }
                    else
                    {
                        Debug.LogError("SpaceshipRegistry prefab not found in Resources.");
                        return null;
                    }
                }
            }
            return m_Instance;
        }
    }
    #endregion

    #region Variables
    [Header("Spaceship Registry")]
    [SerializeField] private ShipDataSO[] m_ShipTypes = null;
    [SerializeField] private ColorDataSO[] m_ShipColors = null;
    #endregion

    #region Unity Methods
    private void Awake()
    {
        if (m_Instance == null)
        {
            m_Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    #region Getters
    public ShipDataSO GetShipSO()
    {
        return GameManager.Instance.m_CurrentSpaceShip.shipDataSO;
    }

    public ShipDataSO GetShipSO(ShipType shipType)
    {
        foreach (ShipDataSO ship in m_ShipTypes)
        {
            if (ship.ShipType == shipType)
            {
                return ship;
            }
        }
        return null;
    }

    public ColorDataSO GetColorSO()
    {
        return GameManager.Instance.m_CurrentSpaceShip.colorDataSO;
    }

    public ColorDataSO GetColorSO(ShipColor shipColor)
    {
        foreach (ColorDataSO color in m_ShipColors)
        {
            if (color.ShipColor == shipColor)
            {
                return color;
            }
        }
        return null;
    }

    public Vector3 GetSpawnOffset()
    {
        return GameManager.Instance.m_CurrentSpaceShip.shipDataSO.SpawnOffset;
    }

    public Vector3 GetSpawnOffset(ShipType shipType)
    {
        foreach (ShipDataSO ship in m_ShipTypes)
        {
            if (ship.ShipType == shipType)
            {
                return ship.SpawnOffset;
            }
        }
        return Vector3.zero; // Default offset if not found
    }
    #endregion
}