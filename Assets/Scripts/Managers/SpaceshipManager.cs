using UnityEngine;
using System;
using System.Collections.Generic;

public class SpaceshipManager : MonoBehaviour
{
    #region Structures
    [Serializable]
    public struct SpaceshipVariant
    {
        public ShipType type;
        public Vector3 spawnOffset;
        public List<GameObject> colorVariants; // Now unused. Remove.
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
    public event Action OnShipTypeChanged = null;
    public event Action OnShipColorChanged = null;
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
    public PlayerColorController InstantiateCurrentSpaceship(Vector3 position, Quaternion rotation)
    {
        var currentSpaceShip = GameManager.Instance.CurrentSpaceShip.shipDataSO;

        GameObject spaceshipPrefab = currentSpaceShip.Prefab;
        Vector3 spawnOffset = currentSpaceShip.SpawnOffset;

        var colorController = Instantiate(spaceshipPrefab, position + spawnOffset, rotation).GetComponent<PlayerColorController>();

        return colorController;
    }
    #endregion

    public void ChangeSpaceshipPart(ItemDataSO itemData)
    {
        if (itemData == null) return;

        switch (itemData.Type)
        {
            case ItemDataSO.ItemType.Ship:
                ChangeCurrentSpaceshipType(itemData.ID);
                break;
            case ItemDataSO.ItemType.Color:
                ChangeCurrentSpaceshipColor(itemData.ID);
                break;
            default:
                Debug.LogWarning("Invalid item type for spaceship part change.");
                break;
        }
    }

    private void ChangeCurrentSpaceshipType(int newShipType)
    {
        ShipType newShip = (ShipType)newShipType;
        if (newShip == GameManager.Instance.CurrentSpaceShip.shipType) return;

        GameManager.Instance.CurrentSpaceShip.SetShipType(newShip);
        SoundManager.Instance.PlaySelectShipSound();
        OnShipTypeChanged?.Invoke();

        SaveSystem.Save();
    }

    private void ChangeCurrentSpaceshipColor(int newShipColor)
    {
        ShipColor newColor = (ShipColor)newShipColor;
        if (newColor == GameManager.Instance.CurrentSpaceShip.shipColor) return;

        GameManager.Instance.CurrentSpaceShip.SetShipColor(newColor);
        SoundManager.Instance.PlaySelectColorSound();
        OnShipColorChanged?.Invoke();

        SaveSystem.Save();
    }
}