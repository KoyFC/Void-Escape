using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;

public class SpaceshipRegistry : SerializedMonoBehaviour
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
    [SerializeField] private Dictionary<ItemDataSO.ItemType, ItemSetSO> m_ItemRegistry = new();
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
    public ItemDataSO GetItemSO(string itemID, ItemDataSO.ItemType itemType)
    {
        if (m_ItemRegistry.TryGetValue(itemType, out ItemSetSO itemSet))
        {
            foreach (var item in itemSet.ItemList)
            {
                if (item.ID == itemID)
                {
                    return item;
                }
            }
        }
        return null;
    }
    #endregion
}