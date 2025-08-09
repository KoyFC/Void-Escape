using UnityEngine;
using System;

[Serializable]
public static class CurrentSpaceship
{
    #region Variables
    public static ShipDataSO shipDataSO;
    public static ColorDataSO colorDataSO;

    // Used for saving and loading
    private static string m_ShipType;
    private static string m_ShipColor;
    #endregion

    #region Properties
    public static string ShipType => m_ShipType;
    public static string ShipColor => m_ShipColor;

    public static Vector3 SpawnOffset => shipDataSO.SpawnOffset;
    public static Vector3 ShieldOffset => shipDataSO.ShieldOffset;
    public static Vector3 ShieldScale => shipDataSO.ShieldScale;
    #endregion

    public static void Initialize(string type, string color)
    {
        SetShipType(type);
        SetShipColor(color);
    }

    public static void SetShipType(string newType)
    {
        shipDataSO = SpaceshipRegistry.Instance.GetShipSO(newType);
        m_ShipType = newType;
    }

    public static void SetShipColor(string newColor)
    {
        colorDataSO = SpaceshipRegistry.Instance.GetColorSO(newColor);
        m_ShipColor = newColor;
    }
    
    public static bool IsCurrentPart(ItemDataSO item)
    {
        if (item == null) return false;

        if (item.Type == ItemDataSO.ItemType.Ship && shipDataSO != null)
        {
            return shipDataSO == item;
        }
        else if (item.Type == ItemDataSO.ItemType.Color && colorDataSO != null)
        {
            return colorDataSO == item;
        }

        return false;
    }
}