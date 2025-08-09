using UnityEngine;
using System;
using System.Collections.Generic;

public class SpaceshipManager : MonoBehaviour
{
    #region Singleton
    private static SpaceshipManager m_Instance = null;
    public static SpaceshipManager Instance => m_Instance;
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
    public PlayerColorController InstantiateCurrentSpaceship(Vector3 position, Quaternion rotation, Transform parent = null)
    {
        var currentSpaceShip = CurrentSpaceship.ShipDataSO;

        GameObject spaceshipPrefab = currentSpaceShip.Prefab;
        Vector3 spawnOffset = currentSpaceShip.SpawnOffset;

        GameObject spaceship = Instantiate(spaceshipPrefab, position + spawnOffset, rotation);

        if (parent != null)
        {
            parent.position = position + spawnOffset;
            spaceship.transform.SetParent(parent);
        }
        
        var colorController = spaceship.GetComponent<PlayerColorController>();
        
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

    private void ChangeCurrentSpaceshipType(string newType)
    {
        if (newType == CurrentSpaceship.ShipType) return;

        CurrentSpaceship.SetShipType(newType);
        SoundManager.Instance.PlaySelectShipSound();
        OnShipTypeChanged?.Invoke();

        SaveSystem.Save();
    }

    private void ChangeCurrentSpaceshipColor(string newColor)
    {
        if (newColor == CurrentSpaceship.ShipColor) return;

        CurrentSpaceship.SetShipColor(newColor);
        SoundManager.Instance.PlaySelectColorSound();
        OnShipColorChanged?.Invoke();

        SaveSystem.Save();
    }
}