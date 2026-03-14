using UnityEngine;
using Sirenix.OdinInspector;
using TMPro;

public class ShopController : MonoBehaviour
{
    [Header("Shop UI Elements")]
    [SerializeField, Required] private ItemButtonSpawner m_ItemButtonSpawner;
    [SerializeField, Required] private ItemDescriptionPanel m_ItemDescriptionPanel;
    [SerializeField, Required] private ItemBuyScript m_ItemBuyScript;
    [SerializeField, Required] private TextMeshProUGUI m_CurrencyText;

    [Header("Default Item Set")]
    [SerializeField, Required] private ItemSetSO m_DefaultItemSet;

    private ItemSetSO m_CurrentItemSet = null;
    private ItemDataSO m_CurrentItem = null; // This is used to determine which item is going to be bought.

    public ItemDataSO CurrentItem => m_CurrentItem;

    private void Awake()
    {
        m_CurrentItemSet = m_DefaultItemSet;
        m_ItemButtonSpawner.SetItemList(m_CurrentItemSet);
    }

    private void OnEnable()
    {
        ItemButton.OnItemSelected += OnItemSelected;
        GameData.Credits.OnCreditsChanged += UpdateCurrencyText;

        UpdateCurrencyText(GameData.Credits);
    }

    private void OnDisable()
    {
        ItemButton.OnItemSelected -= OnItemSelected;
        GameData.Credits.OnCreditsChanged -= UpdateCurrencyText;
    }

    private void OnItemSelected(ItemDataSO item)
    {
        if (m_CurrentItem == item)
        {
            Debug.Log("Selected the same item in ShopController.", this);
            return;
        }

        m_CurrentItem = item;
        m_ItemDescriptionPanel.UpdateDescriptionUI(item);
    }

    public void ChangeItemSet(ItemSetSO itemSet) // Called from buttons in the UI to change the item set displayed in the shop.
    {
        if (itemSet == null)
        {
            Debug.LogWarning("Attempted to set a null item set in ShopController.", this);
            return;
        }

        if (m_CurrentItemSet == itemSet)
        {
            Debug.Log("Attempted to set the same item set in ShopController.", this);
            return;
        }

        m_CurrentItemSet = itemSet;
        m_ItemButtonSpawner.SetItemList(itemSet);

        m_CurrentItem = itemSet.DefaultItem;
        m_ItemDescriptionPanel.UpdateDescriptionUI(itemSet.DefaultItem);

        m_ItemBuyScript.CheckAndUpdateButtonState(itemSet.DefaultItem);

        ResetShip();
    }

    public void ResetShip()
    {
        SpaceshipManager.Instance.ResetSpaceship();
    }

    private void UpdateCurrencyText(int currentCredits)
    {
        m_CurrencyText.text = $"{currentCredits} {LanguageManager.GetLocalizedText("SHOPTEXT_N_CREDITS")}";
    }
}
