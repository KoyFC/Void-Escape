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
    [SerializeField] protected int m_Price;
    #endregion

    #region Properties
    public abstract ItemType Type { get; }
    public abstract int ID { get; }
    public int Price => m_Price;
    #endregion
}
