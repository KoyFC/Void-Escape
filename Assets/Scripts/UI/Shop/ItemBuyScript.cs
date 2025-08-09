using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using TMPro;

public class ItemBuyScript : SerializedMonoBehaviour
{
    private enum BuyState
    {
        NotBought,
        Bought, // Also means the item can be equipped
        Equipped,
        CannotAfford
    }

    #region Variables
    [SerializeField, Required, ChildGameObjectsOnly] private Button m_BuyButton;
    [SerializeField, Required] private TextMeshProUGUI m_BuyButtonText;
    private Image m_BuyButtonImage;

    [SerializeField]
    private Dictionary<BuyState, Color> m_BuyStateColors = new Dictionary<BuyState, Color>
    {
        { BuyState.NotBought, Color.yellow },
        { BuyState.Bought, Color.green },
        { BuyState.Equipped, Color.grey },
        { BuyState.CannotAfford, Color.red }
    };

    private ShopItemSO m_CurrentItem = null;
    #endregion

    private void Awake()
    {
        m_BuyButtonImage = m_BuyButton.GetComponent<Image>();

        m_BuyButton.onClick.AddListener(OnBuyButtonClicked);

        CheckAndUpdateButtonState(m_CurrentItem);
    }

    private void OnEnable()
    {
        ItemButton.OnItemSelected += OnItemSelected;
    }

    private void OnDisable()
    {
        ItemButton.OnItemSelected -= OnItemSelected;
    }

    private void OnItemSelected(ShopItemSO item)
    {
        if (m_CurrentItem == item)
        {
            Debug.Log("Selected the same item in ItemBuyScript.", this);
            return;
        }

        m_CurrentItem = item;
        CheckAndUpdateButtonState(item);
    }

    private void OnBuyButtonClicked()
    {
        if (m_CurrentItem == null)
        {
            Debug.LogWarning("CurrentItem is not set in ItemBuyScript.", this);
            return;
        }

        ShopItemSO currentItem = m_CurrentItem;

        int availableCredits = CurrencyManager.Instance.Credits;
        if (currentItem.CanAfford(availableCredits))
        {
            UpdateButtonState(BuyState.Bought);
            Debug.Log("Item bought: " + currentItem.ItemName, this);
        }
        else
        {
            UpdateButtonState(BuyState.CannotAfford);
            Debug.LogWarning("Not enough credits to buy item: " + currentItem.ItemName, this);
        }

        // if (currentItem.IsBought)
        // {
        //     UpdateButtonState(BuyState.Bought);
        //     Debug.Log("Item already bought: " + currentItem.ItemName, this);
        //     return;
        // }

        // if (CanAfford(currentItem))
        // {
        //     currentItem.Buy();
        //     UpdateButtonState(BuyState.Bought);
        //     Debug.Log("Bought item: " + currentItem.ItemName, this);
        // }
        // else
        // {
        //     UpdateButtonState(BuyState.CannotAfford);
        //     Debug.LogWarning("Cannot afford item: " + currentItem.ItemName, this);
        // }
    }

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
            UpdateButtonState(BuyState.Equipped);
        }
        else if (GameManager.Instance.IsItemUnlocked(item.Item))
        {
            UpdateButtonState(BuyState.Bought);
        }
        else if (item.CanAfford(CurrencyManager.Instance.Credits))
        {
            UpdateButtonState(BuyState.NotBought);
        }
        else
        {
            UpdateButtonState(BuyState.CannotAfford);
        }
    }

    private void UpdateButtonState(BuyState state)
    {
        if (m_BuyButton == null) return;

        if (m_BuyStateColors.TryGetValue(state, out Color buttonColor))
        {
            m_BuyButtonImage.color = buttonColor;

            switch (state)
            {
                case BuyState.NotBought:
                    m_BuyButtonText.text = "Buy";
                    break;
                case BuyState.Bought:
                    m_BuyButtonText.text = "Equip";
                    break;
                case BuyState.Equipped:
                    m_BuyButtonText.text = "Equipped";
                    break;
                case BuyState.CannotAfford:
                    m_BuyButtonText.text = "Cannot Afford";
                    break;
            }
        }
        else
        {
            Debug.LogWarning("BuyState not found in dictionary: " + state, this);
        }
    }
}
