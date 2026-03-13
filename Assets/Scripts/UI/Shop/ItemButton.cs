using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour
{
    #region Variables
    [Header("References")]
    private ItemDataSO m_CurrentItem = null;

    [Header("UI Elements")]
    [SerializeField, ChildGameObjectsOnly] private TextMeshProUGUI m_ItemNameText;
    [SerializeField, ChildGameObjectsOnly] private Image m_ItemIcon;

    [Header("Bought Indicator")]
    [SerializeField, ChildGameObjectsOnly] private GameObject m_ItemLockedIndicator;
    private bool m_ItemBought = false;
    private Tween m_RainbowTween = null;

    [Header("Equipped Indicator")]
    [SerializeField, ChildGameObjectsOnly] private GameObject m_ItemEquippedIndicator;
    #endregion

    #region Properties
    public ItemDataSO CurrentItem
    {
        get => m_CurrentItem;
        set
        {
            m_CurrentItem = value;
            UpdateButtonUI();
        }
    }
    #endregion

    #region Events
    public static event Action<ItemDataSO> OnItemSelected = null;
    #endregion

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(OnButtonClicked);

        LanguageManager.OnLanguageChanged += UpdateButtonUI;
    }

    private void OnEnable()
    {
        ItemBuyScript.OnItemBought += OnItemBought;
        ItemBuyScript.OnItemEquipped += OnItemEquipped;
    }

    private void OnDisable()
    {
        ItemBuyScript.OnItemBought -= OnItemBought;
        ItemBuyScript.OnItemEquipped -= OnItemEquipped;
    }

    private void OnDestroy()
    {
        GetComponent<Button>().onClick.RemoveListener(OnButtonClicked);

        LanguageManager.OnLanguageChanged -= UpdateButtonUI;
    }

    private void OnButtonClicked()
    {
        OnItemSelected?.Invoke(m_CurrentItem);
    }

    private void UpdateButtonUI()
    {
        if (m_CurrentItem == null)
        {
            Debug.LogWarning("CurrentItem is null in ItemButton.", this);
            return;
        }

        if (m_ItemNameText != null) m_ItemNameText.text = LanguageManager.GetLocalizedItemName(m_CurrentItem.ID);
        if (m_ItemIcon != null)
        {
            UpdateItemIcon();
        }

        m_ItemBought = GameData.IsItemUnlocked(m_CurrentItem);
        // Debug.Log($"Item bought status for {m_CurrentItem.ItemName}: {m_ItemBought}", this);

        if (m_ItemLockedIndicator != null) m_ItemLockedIndicator.SetActive(!m_ItemBought);

        if (m_ItemEquippedIndicator != null)
        {
            bool isEquipped = CurrentSpaceship.IsCurrentPart(m_CurrentItem);
            m_ItemEquippedIndicator.SetActive(isEquipped);
        }
    }

    private void OnItemBought(ItemDataSO item)
    {
        if (item == null || m_CurrentItem == null || item != m_CurrentItem) return;

        UpdateButtonUI();
    }

    private void OnItemEquipped(ItemDataSO newItem, ItemDataSO previousItem)
    {
        if (m_CurrentItem == null) return;

        // // We only want to update the button if the new item or previous item matches the current item.
        // bool shouldUpdate = false;

        // if (newItem != null && newItem.Item == m_CurrentItem.Item)
        // {
        //     shouldUpdate = true;
        // }

        // if (previousItem != null && previousItem.Item == m_CurrentItem.Item)
        // {
        //     shouldUpdate = true;
        // }

        // if (shouldUpdate)
        // {
        //     UpdateButtonUI();
        // }

        UpdateButtonUI(); // Always update the button UI to reflect the current state.
    }

    private void UpdateItemIcon()
    {
        m_ItemIcon.sprite = m_CurrentItem.Icon;

        m_RainbowTween?.Kill();
        m_RainbowTween = null;

        if (m_CurrentItem is ColorDataSO colorData)
        {
            if (colorData.IsRainbow)
            {
                m_ItemIcon.color = Color.red;
                m_RainbowTween = m_ItemIcon.DOColor(Color.red, 0f) // Reset to start
                    .OnComplete(() =>
                    {
                        m_RainbowTween = DOTween.To(
                            () => 0f,
                            hue => m_ItemIcon.color = Color.HSVToRGB(hue, 1f, 1f),
                            1f,
                            5f
                        )
                        .SetLoops(-1, LoopType.Restart)
                        .SetEase(Ease.Linear)
                        .SetUpdate(true);
                    });
            }
            else
            {
                m_ItemIcon.color = colorData.Tint;
            }
        }
        else
        {
            m_ItemIcon.color = Color.white;
        }
    }
}
