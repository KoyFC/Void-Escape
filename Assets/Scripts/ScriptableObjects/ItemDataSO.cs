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
    [SerializeField] protected int m_ID;
    [SerializeField] protected int m_Price;
    #endregion

    #region Properties
    public abstract ItemType Type { get; }
    public int ID => m_ID;
    public int Price => m_Price;
    #endregion
}
