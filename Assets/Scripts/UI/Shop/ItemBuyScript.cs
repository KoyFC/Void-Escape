using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using TMPro;

public class ItemBuyScript : SerializedMonoBehaviour
{
    private enum ButtonState
    {
        NotBought,
        Bought, // Also means the item can be equipped
        Equipped,
        CannotAfford
    }

    #region Variables
    [SerializeField, Required, ChildGameObjectsOnly] private Button m_BuyButton;
    [SerializeField, Required] private TextMeshProUGUI m_BuyButtonText;
    private Image m_BuyButtonImage = null;

    [Header("Button State Colors")]
    [SerializeField] private Dictionary<ButtonState, Color> m_ButtonStateColors = new Dictionary<ButtonState, Color>
    {
        { ButtonState.NotBought, Color.yellow },
        { ButtonState.Bought, Color.green },
        { ButtonState.Equipped, Color.grey },
        { ButtonState.CannotAfford, Color.red }
    };

    private ShopItemSO m_CurrentItem = null, m_PreviousItem = null;
    private ButtonState m_CurrentButtonState;
    #endregion

    #region Events
    public static event Action<ShopItemSO> OnItemBought = null;
    public static event Action<ShopItemSO, ShopItemSO> OnItemEquipped = null;
    #endregion

    private void Awake()
    {
        m_BuyButtonImage = m_BuyButton.GetComponent<Image>();

        m_BuyButton.onClick.AddListener(OnButtonClicked);

        CheckAndUpdateButtonState(m_CurrentItem);
    }

    #region Event Handling
    private void OnEnable()
    {
        ItemButton.OnItemSelected += OnItemSelected;
        ItemButtonSpawner.OnEquippedItemActivated += (item) => m_CurrentItem = item;
    }

    private void OnDisable()
    {
        ItemButton.OnItemSelected -= OnItemSelected;
        ItemButtonSpawner.OnEquippedItemActivated -= (item) => m_CurrentItem = item;
    }

    private void OnItemSelected(ShopItemSO item)
    {
        // if (m_CurrentItem == item)
        // {
        //     Debug.Log("Selected the same item in ItemBuyScript.", this);
        //     return;
        // }

        m_PreviousItem = m_CurrentItem;
        m_CurrentItem = item;

        CheckAndUpdateButtonState(item);
    }
    #endregion

    #region Button Actions
    private void OnButtonClicked()
    {
        if (m_CurrentItem == null)
        {
            Debug.LogWarning("CurrentItem is not set in ItemBuyScript.", this);
            return;
        }

        switch (m_CurrentButtonState)
        {
            case ButtonState.NotBought:
                HandleBuy();
                break;

            case ButtonState.Bought:
                HandleEquip();
                break;

            case ButtonState.Equipped:
                HandleAlreadyEquipped();
                break;

            case ButtonState.CannotAfford:
                HandleCannotAfford();
                break;

            default:
                Debug.LogWarning("Unhandled button state: " + m_CurrentButtonState, this);
                break;
        }
    }

    private void HandleBuy()
    {
        Debug.Log("Buying item: " + m_CurrentItem.ItemName, this);

        CurrencyManager.Instance.RemoveCredits(m_CurrentItem.Price);
        GameManager.Instance.UnlockData(m_CurrentItem.Item);

        CheckAndUpdateButtonState(m_CurrentItem);

        // Update the current item button's icon
        OnItemBought?.Invoke(m_CurrentItem);
    }

    private void HandleEquip()
    {
        Debug.Log("Equipping item: " + m_CurrentItem.ItemName, this);

        ItemDataSO itemData = m_CurrentItem.Item;
        if (itemData.Type == ItemDataSO.ItemType.Ship)
        {
            CurrentSpaceship.SetShipType(itemData.ID);
        }
        else if (itemData.Type == ItemDataSO.ItemType.Color)
        {
            CurrentSpaceship.SetShipColor(itemData.ID);
        }
        else
        {
            Debug.LogWarning("Invalid item type for equipping: " + itemData.Type, this);
            return;
        }

        CheckAndUpdateButtonState(m_CurrentItem);

        // Update the previous and current item buttons' icons
        OnItemEquipped?.Invoke(m_CurrentItem, m_PreviousItem);
    }

    private void HandleAlreadyEquipped()
    {
        Debug.Log("Item is already equipped: " + m_CurrentItem.ItemName, this);
    }

    private void HandleCannotAfford()
    {
        Debug.LogWarning("Cannot afford item: " + m_CurrentItem.ItemName, this);
    }

    #endregion

    #region Button Update
    public void CheckAndUpdateButtonState(ShopItemSO item)
    {
        if (item == null)
        {
            m_BuyButton.gameObject.SetActive(false);
            return;
        }

        if (!m_BuyButton.gameObject.activeSelf) m_BuyButton.gameObject.SetActive(true);

        if (CurrentSpaceship.IsCurrentPart(item.Item))
        {
            UpdateButtonState(ButtonState.Equipped);
        }
        else if (GameManager.Instance.IsItemUnlocked(item.Item))
        {
            UpdateButtonState(ButtonState.Bought);
        }
        else if (item.CanAfford(CurrencyManager.Instance.Credits))
        {
            UpdateButtonState(ButtonState.NotBought);
        }
        else
        {
            UpdateButtonState(ButtonState.CannotAfford);
        }
    }

    private void UpdateButtonState(ButtonState state)
    {
        if (m_BuyButton == null) return;

        if (m_ButtonStateColors.TryGetValue(state, out Color buttonColor))
        {
            m_CurrentButtonState = state;
            m_BuyButtonImage.color = buttonColor;

            switch (state)
            {
                case ButtonState.NotBought:
                    m_BuyButtonText.text = "Buy";
                    break;
                case ButtonState.Bought:
                    m_BuyButtonText.text = "Equip";
                    break;
                case ButtonState.Equipped:
                    m_BuyButtonText.text = "Equipped";
                    break;
                case ButtonState.CannotAfford:
                    m_BuyButtonText.text = "Cannot Afford";
                    break;
            }
        }
        else
        {
            Debug.LogWarning("BuyState not found in dictionary: " + state, this);
        }
    }
    #endregion
}