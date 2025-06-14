using UnityEngine;
using System;

// Behold: The backbone of the whole code.
[Serializable]
public enum ShipType
{
    BIRD,
    FLAT,
    STINGER,
    DOUBLE_CANNON
}

[Serializable]
public enum ShipColor
{
    NEUTRAL,
    RED,
    BLUE,
    YELLOW
}

[Serializable]
public static class CurrentSpaceship
{
    #region Variables
    public static ShipDataSO shipDataSO;
    public static ColorDataSO colorDataSO;

    // Used for saving and loading
    private static ShipType m_ShipType;
    private static ShipColor m_ShipColor;
    #endregion

    #region Properties
    public static ShipType ShipType => m_ShipType;
    public static ShipColor ShipColor => m_ShipColor;
    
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

    public static void Initialize(ShipType type, ShipColor color)
    {
        SetShipType(type);
        SetShipColor(color);
    }

    public static void SetShipType(ShipType newType)
    {
        shipDataSO = SpaceshipRegistry.Instance.GetShipSO(newType);
        m_ShipType = newType;
    }

    public static void SetShipColor(ShipColor newColor)
    {
        colorDataSO = SpaceshipRegistry.Instance.GetColorSO(newColor);
        m_ShipColor = newColor;
    }
}