using UnityEngine;
using System;
using System.Collections.Generic;

public class SpaceshipManager : MonoBehaviour
{
    #region Structures
    [System.Serializable]
    public struct SpaceshipVariant
    {
        public ShipType type;
        public Vector3 spawnOffset;
        public List<GameObject> colorVariants;
    }
    #endregion

    #region Singleton
    private static SpaceshipManager m_Instance = null;
    public static SpaceshipManager Instance => m_Instance;
    #endregion

    #region Variables
    [Header("Spaceship Prefabs")]
    [SerializeField] private List<SpaceshipVariant> spaceshipPrefabs;
    #endregion

    #region Events
    public event Action OnShipChanged = null;
    #endregion

    #region Main Methods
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
    }
    #endregion

    #region Helper Methods
    public GameObject InstantiateCurrentSpaceship(Vector3 position, Quaternion rotation)
    {
        SpaceshipAttributes currentSpaceShip = GameManager.Instance.m_CurrentSpaceShip;

        GameObject spaceshipPrefab = GetSpaceshipPrefab(currentSpaceShip.shipType, currentSpaceShip.shipColor);

        return Instantiate(spaceshipPrefab, position, rotation);
    }
    #endregion

    #region Getters
    public GameObject GetSpaceshipPrefab(ShipType type, ShipColor color)
    {
        foreach (SpaceshipVariant ship in spaceshipPrefabs)
        {
            if (ship.type == type)
            {
                return ship.colorVariants[(int)color];
            }
        }
        return null;
    }

    public Vector3 GetSpawnOffset(ShipType type)
    {
        foreach (SpaceshipVariant ship in spaceshipPrefabs)
        {
            if (ship.type == type)
            {
                return ship.spawnOffset;
            }
        }
        return Vector3.zero;
    }
    #endregion

    public void ChangeSpaceshipPart(ItemData itemData)
    {
        if (itemData == null) return;

        switch (itemData.m_ItemType)
        {
            case ItemData.ItemType.Ship:
                ChangeCurrentSpaceshipType(itemData.m_ID);
                break;
            case ItemData.ItemType.Color:
                ChangeCurrentSpaceshipColor(itemData.m_ID);
                break;
            default:
                Debug.LogWarning("Invalid item type for spaceship part change.");
                break;
        }
    }

    private void ChangeCurrentSpaceshipType(int newShipType)
    {
        ShipType newShip = (ShipType)newShipType;
        if (newShip == GameManager.Instance.m_CurrentSpaceShip.shipType) return;

        GameManager.Instance.m_CurrentSpaceShip.shipType = newShip;
        SoundManager.Instance.PlaySelectShipSound();
        OnShipChanged?.Invoke();

        SaveSystem.Save();
    }

    private void ChangeCurrentSpaceshipColor(int newShipColor)
    {
        ShipColor newColor = (ShipColor)newShipColor;
        if (newColor == GameManager.Instance.m_CurrentSpaceShip.shipColor) return;

        GameManager.Instance.m_CurrentSpaceShip.shipColor = (ShipColor)newShipColor;
        SoundManager.Instance.PlaySelectColorSound();
        OnShipChanged?.Invoke();

        SaveSystem.Save();
    }
}

#region Public Structures
[Serializable]
public struct SpaceshipAttributes
{
    public ShipType shipType;
    public ShipColor shipColor;
}

[Serializable]
public enum ShipType
{
    BIRD,
    FLAT,
    STINGER,
    DOUBLE_CANNON
}

[Serializable]
public enum ShipColor
{
    NEUTRAL,
    RED,
    BLUE,
    YELLOW
}
#endregion