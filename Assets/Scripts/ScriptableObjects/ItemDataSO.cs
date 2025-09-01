using Sirenix.OdinInspector;
using UnityEngine;

public abstract class ItemDataSO : ScriptableObject
{
    [System.Serializable]
    public enum ItemType
    {
        Ship,
        Color
    }
    #region  Variables
    [Header("Item Data")]
    [SerializeField, ReadOnly] private string m_UniqueID = string.Empty;

    [Header("Item Details")]
    [BoxGroup("Shop Info"), SerializeField] private Sprite m_ItemIcon;
    [BoxGroup("Shop Info", order: 1), SerializeField] private string m_ItemName = string.Empty;
    [BoxGroup("Shop Info"), SerializeField, TextArea(10, 30)] private string m_ItemDescription = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.";
    [BoxGroup("Shop Info"), SerializeField, Min(0)] private int m_ItemPrice = 0;
    #endregion

    #region Properties
    public abstract ItemType Type { get; }
    public string ID => m_UniqueID;

    public string ItemName => m_ItemName;
    public Sprite Icon => m_ItemIcon;
    public string ItemDescription => m_ItemDescription;

    public int Price => m_ItemPrice;
    #endregion

    private void OnValidate()
    {
        if (string.IsNullOrEmpty(m_UniqueID))
        {
            m_UniqueID = System.Guid.NewGuid().ToString();
        }

        if (string.IsNullOrEmpty(m_ItemName))
        {
            m_ItemName = name;
        }
    }

    #region Methods
    public bool CanAfford(int availableCredits)
    {
        return availableCredits >= m_ItemPrice;
    }
    #endregion

    private class ItemLanguageData
    {
        public string Name;
        public string Description;
    }
}
