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
    [ES3NonSerializable]
    public ShipDataSO shipDataSO;
    [ES3NonSerializable]
    public ColorDataSO colorDataSO;

    // Used for saving and loading
    [ES3Serializable]
    private ShipType _shipType;
    [ES3Serializable]
    private ShipColor _shipColor;

    public ShipType shipType => _shipType;
    public ShipColor shipColor => _shipColor;

    public SpaceshipAttributes(ShipType type, ShipColor color)
    {
        shipDataSO = SpaceshipRegistry.Instance.GetShipSO(type);
        colorDataSO = SpaceshipRegistry.Instance.GetColorSO(color);
        _shipType = type;
        _shipColor = color;
    }

    public void SetShipType(ShipType newType)
    {
        shipDataSO = SpaceshipRegistry.Instance.GetShipSO(newType);
        _shipType = newType;
    }

    public void SetShipColor(ShipColor newColor)
    {
        colorDataSO = SpaceshipRegistry.Instance.GetColorSO(newColor);
        _shipColor = newColor;
    }
}