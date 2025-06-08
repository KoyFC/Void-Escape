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
public struct SpaceshipAttributes
{
    public ShipDataSO shipDataSO;
    public ColorDataSO colorDataSO;

    // Used for saving and loading
    private ShipType m_ShipType;
    private ShipColor m_ShipColor;

    public ShipType shipType => m_ShipType;
    public ShipColor shipColor => m_ShipColor;

    public SpaceshipAttributes(ShipType type, ShipColor color)
    {
        m_ShipType = type;
        m_ShipColor = color;
        shipDataSO = SpaceshipRegistry.Instance.GetShipSO(type);
        colorDataSO = SpaceshipRegistry.Instance.GetColorSO(color);
    }

    public void SetShipType(ShipType newType)
    {
        shipDataSO = SpaceshipRegistry.Instance.GetShipSO(newType);
        m_ShipType = newType;
    }

    public void SetShipColor(ShipColor newColor)
    {
        colorDataSO = SpaceshipRegistry.Instance.GetColorSO(newColor);
        m_ShipColor = newColor;
    }
}