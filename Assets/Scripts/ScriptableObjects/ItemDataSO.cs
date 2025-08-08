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
    // [SerializeField] protected int m_Price;
    #endregion

    #region Properties
    public abstract ItemType Type { get; }
    public string ID => m_UniqueID;
    // public int Price => m_Price;
    #endregion
    
    private void OnValidate()
{
    if (string.IsNullOrEmpty(m_UniqueID))
    {
        m_UniqueID = System.Guid.NewGuid().ToString();
    }
}
}
