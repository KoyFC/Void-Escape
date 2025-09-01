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

    private ItemDataSO m_CurrentItem = null, m_PreviousItem = null;
    private ButtonState m_CurrentButtonState;
    #endregion

    #region Events
    public static event Action<ItemDataSO> OnItemBought = null;
    public static event Action<ItemDataSO, ItemDataSO> OnItemEquipped = null;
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

    private void OnItemSelected(ItemDataSO item)
    {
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

        GameData.Credits.Remove(m_CurrentItem.Price);
        GameData.UnlockData(m_CurrentItem);

        CheckAndUpdateButtonState(m_CurrentItem);

        // Update the current item button's icon
        OnItemBought?.Invoke(m_CurrentItem);
    }

    private void HandleEquip()
    {
        Debug.Log("Equipping item: " + m_CurrentItem.ItemName, this);

        CurrentSpaceship.SetPart(m_CurrentItem.ID, m_CurrentItem.Type);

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
    public void CheckAndUpdateButtonState(ItemDataSO item)
    {
        if (item == null)
        {
            m_BuyButton.gameObject.SetActive(false);
            return;
        }

        if (!m_BuyButton.gameObject.activeSelf) m_BuyButton.gameObject.SetActive(true);

        if (CurrentSpaceship.IsCurrentPart(item))
        {
            UpdateButtonState(ButtonState.Equipped);
        }
        else if (GameData.IsItemUnlocked(item))
        {
            UpdateButtonState(ButtonState.Bought);
        }
        else if (item.CanAfford(GameData.Credits))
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
                    m_BuyButtonText.text = LanguageManager.GetLocalizedText("SHOPSTATE_BUY");
                    break;
                case ButtonState.Bought:
                    m_BuyButtonText.text = LanguageManager.GetLocalizedText("SHOPSTATE_EQUIP");
                    break;
                case ButtonState.Equipped:
                    m_BuyButtonText.text = LanguageManager.GetLocalizedText("SHOPSTATE_EQUIPPED");
                    break;
                case ButtonState.CannotAfford:
                    m_BuyButtonText.text = LanguageManager.GetLocalizedText("SHOPSTATE_CANNOT_AFFOR");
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