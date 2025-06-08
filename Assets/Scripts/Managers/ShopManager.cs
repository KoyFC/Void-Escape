using System;
using UnityEngine;
using UnityEngine.Events;

public class ShopManager : MonoBehaviour
{
    #region Singleton
    private static ShopManager m_Instance = null;
    public static ShopManager Instance => m_Instance;
    #endregion

    #region Variables
    [SerializeField] private ShipTypeButton[] m_ShipTypeShopButtons = null;
    [SerializeField] private ShipColorButton[] m_ShipColorShopButtons = null;
    [SerializeField] private Sprite m_CartImage = null, m_SoldImage = null;
    
    private MenuEventSystemHandler m_CurrentEventSystemHandler = null;
    #endregion

    #region Events
    public event Action OnDataUnlocked = null;
    #endregion

    #region Unity Methods
    private void Awake()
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

    private void Start()
    {
        UpdateShipTypeShop();
        UpdateShipColorShop();
    }
    #endregion

    #region Public Methods
    public void UnlockData(ItemData data)
    {
        if (CurrencyManager.Instance.Credits < data.m_Price)
        {
            Debug.LogWarning("Not enough credits to unlock this item.");
            SoundManager.Instance.PlayErrorSound();
            return;
        }

        switch (data.m_ItemType)
        {
            case ItemData.ItemType.Ship:
                UnlockShip(data);
                break;
            case ItemData.ItemType.Color:
                UnlockColor(data);
                break;
            default:
                Debug.LogWarning("Invalid item type.");
                break;
        }
        OnDataUnlocked?.Invoke();

        CurrencyManager.Instance.RemoveCredits(data.m_Price);
        SoundManager.Instance.PlayBuySound();

        m_CurrentEventSystemHandler.SelectDefaultGameObject();

        SaveSystem.Save();
    }

    private void UnlockShip(ItemData data)
    {
        GameManager.Instance.UnlockShipType(data.m_ID);
        UpdateShipTypeShop();
    }

    private void UnlockColor(ItemData data)
    {
        GameManager.Instance.UnlockShipColor(data.m_ID);
        UpdateShipColorShop();
    }

    public void UpdateShipTypeShop()
    {
        for (int i = 0; i < m_ShipTypeShopButtons.Length; i++)
        {
            ShipTypeButton button = m_ShipTypeShopButtons[i];
            if (i < GameManager.Instance.m_UnlockedShips.Count && GameManager.Instance.m_UnlockedShips[button.shipType])
            { // Cannot interact with the button (ship unlocked)
                button.iconImage.sprite = m_SoldImage;
                button.iconImage.raycastTarget = true;
                button.button.interactable = false;
            }
            else
            { // Can interact with the button (ship locked)
                button.iconImage.sprite = m_CartImage;
                button.iconImage.raycastTarget = false;
                button.button.interactable = true;
            }
            m_ShipTypeShopButtons[i] = button;
        }
    }

    public void UpdateShipColorShop()
    {
        for (int i = 0; i < m_ShipColorShopButtons.Length; i++)
        {
            ShipColorButton button = m_ShipColorShopButtons[i];
            if (i < GameManager.Instance.m_UnlockedColors.Count && GameManager.Instance.m_UnlockedColors[button.shipColor])
            { // Cannot interact with the button (color unlocked)
                button.iconImage.sprite = m_SoldImage;
                button.iconImage.raycastTarget = true;
                button.button.interactable = false;
            }
            else
            { // Can interact with the button (color locked)
                button.iconImage.sprite = m_CartImage;
                button.iconImage.raycastTarget = false;
                button.button.interactable = true;
            }
            m_ShipColorShopButtons[i] = button;
        }
    }
    #endregion

    public void SetEventSystemHandler(MenuEventSystemHandler handler)
    {
        if (handler == null)
        {
            Debug.LogError("MenuEventSystemHandler is null.");
            return;
        }

        m_CurrentEventSystemHandler = handler;
    }
}
