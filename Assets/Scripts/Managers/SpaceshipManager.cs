using UnityEngine;
using System;

public class SpaceshipManager : MonoBehaviour
{
    #region Singleton
    private static SpaceshipManager m_Instance = null;
    public static SpaceshipManager Instance => m_Instance;
    #endregion

    #region Variables
    [Header("Current Spaceship")]
    private Transform m_CurrentSpaceship = null;
    #endregion

    #region Events
    public static event Action<Transform> OnSpaceshipInstantiated = null;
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

    private void OnEnable()
    {
        ItemButton.OnItemSelected += OnShopItemSelected;
    }

    private void OnDisable()
    {
        ItemButton.OnItemSelected -= OnShopItemSelected;
    }

    #region Shop Item Management
    private void OnShopItemSelected(ItemDataSO item)
    {
        if (item == null) return;

        if (item.Type == ItemDataSO.ItemType.Ship)
        {
            InstantiateSpaceshipByShip(item as ShipDataSO, m_CurrentSpaceship.position, m_CurrentSpaceship.rotation, m_CurrentSpaceship.parent, false);
        }
        else if (item.Type == ItemDataSO.ItemType.Color)
        {
            m_CurrentSpaceship.GetComponent<PlayerColorController>()?.SetColors(item as ColorDataSO);
        }
    }
    #endregion

    #region Helper Methods
    public Transform InstantiateCurrentSpaceship(Vector3 position, Quaternion rotation, Transform parent = null, bool accountOffset = true)
    {
        if (m_CurrentSpaceship != null) Destroy(m_CurrentSpaceship.gameObject);

        var currentSpaceShip = CurrentSpaceship.ShipDataSO;
        GameObject spaceshipPrefab = currentSpaceShip.Prefab;
        Vector3 spawnOffset = accountOffset ? currentSpaceShip.SpawnOffset : Vector3.zero;

        m_CurrentSpaceship = Instantiate(spaceshipPrefab, position + spawnOffset, rotation).transform;

        if (parent != null)
        {
            parent.position = position + spawnOffset;
            m_CurrentSpaceship.SetParent(parent);
        }

        OnSpaceshipInstantiated?.Invoke(m_CurrentSpaceship);

        return m_CurrentSpaceship;
    }

    private void InstantiateSpaceshipByShip(ShipDataSO ship, Vector3 position, Quaternion rotation, Transform parent = null, bool accountOffset = true)
    {
        if (ship == null)
        {
            Debug.LogWarning("Attempted to instantiate a null spaceship.", this);
            return;
        }

        if (m_CurrentSpaceship != null) Destroy(m_CurrentSpaceship.gameObject);

        GameObject spaceshipPrefab = ship.Prefab;
        Vector3 spawnOffset = accountOffset ? ship.SpawnOffset : Vector3.zero;

        m_CurrentSpaceship = Instantiate(spaceshipPrefab, position + spawnOffset, rotation).transform;

        if (parent != null)
        {
            parent.position = position + spawnOffset;
            m_CurrentSpaceship.SetParent(parent);
        }

        OnSpaceshipInstantiated?.Invoke(m_CurrentSpaceship);
    }

    public void ResetSpaceship()
    {
        Vector3 prevPosition = Vector3.zero;
        Quaternion prevRotation = Quaternion.identity;
        Transform prevParent = null;

        if (m_CurrentSpaceship != null)
        {
            prevPosition = m_CurrentSpaceship.position;
            prevRotation = m_CurrentSpaceship.rotation;
            prevParent = m_CurrentSpaceship.parent;

            Destroy(m_CurrentSpaceship.gameObject);
            m_CurrentSpaceship = null;
        }

        InstantiateCurrentSpaceship(prevPosition, prevRotation, prevParent, false);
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
        // if (newType == CurrentSpaceship.ShipType) return;

        CurrentSpaceship.SetPart(newType, ItemDataSO.ItemType.Ship);
        SoundManager.Instance.PlaySelectShipSound();

        SaveSystem.Save();
    }

    private void ChangeCurrentSpaceshipColor(string newColor)
    {
        // if (newColor == CurrentSpaceship.ShipColor) return;

        CurrentSpaceship.SetPart(newColor, ItemDataSO.ItemType.Color);
        SoundManager.Instance.PlaySelectColorSound();

        SaveSystem.Save();
    }
}