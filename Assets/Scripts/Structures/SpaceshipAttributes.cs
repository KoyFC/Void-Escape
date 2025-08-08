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

    /*
    // We don't need a constructor since it is now a static class.
    public SpaceshipAttributes(ShipType type, ShipColor color)
    {
        m_ShipType = type;
        m_ShipColor = color;
        shipDataSO = SpaceshipRegistry.Instance.GetShipSO(type);
        colorDataSO = SpaceshipRegistry.Instance.GetColorSO(color);
    }
    */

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
}