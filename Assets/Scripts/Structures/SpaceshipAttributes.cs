using UnityEngine;
using System;

[Serializable]
public static class CurrentSpaceship
{
    #region Variables
    public static ShipDataSO ShipDataSO { get; private set; }
    public static ColorDataSO ColorDataSO { get; private set; }
    #endregion

    #region Properties
    public static string ShipType => ShipDataSO.ID;
    public static string ShipColor => ColorDataSO.ID;

    public static Vector3 SpawnOffset => ShipDataSO.SpawnOffset;
    public static Vector3 ShieldOffset => ShipDataSO.ShieldOffset;
    public static Vector3 ShieldScale => ShipDataSO.ShieldScale;
    #endregion

    public static void Initialize(string ship, string color)
    {
        SetPart(ship, ItemDataSO.ItemType.Ship);
        SetPart(color, ItemDataSO.ItemType.Color);
    }

    public static void SetPart(string partID, ItemDataSO.ItemType partType)
    {
        ItemDataSO part = SpaceshipRegistry.Instance.GetItemSO(partID, partType);
        if (part == null) return;

        if (partType == ItemDataSO.ItemType.Ship)
        {
            if (ShipDataSO != null && ShipDataSO.ID == partID) return;
            ShipDataSO = part as ShipDataSO;
        }
        else if (partType == ItemDataSO.ItemType.Color)
        {
            if (ColorDataSO != null && ColorDataSO.ID == partID) return;
            ColorDataSO = part as ColorDataSO;
        }
        else
        {
            Debug.LogWarning("Invalid part type for spaceship.");
        }
    }

    // public static void SetShipType(string newType)
    // {
    //     ShipDataSO = SpaceshipRegistry.Instance.GetShipSO(newType);
    // }

    // public static void SetShipColor(string newColor)
    // {
    //     ColorDataSO = SpaceshipRegistry.Instance.GetColorSO(newColor);
    // }

    public static bool IsCurrentPart(ItemDataSO item)
    {
        if (item == null) return false;

        if (item.Type == ItemDataSO.ItemType.Ship && ShipDataSO != null)
        {
            return ShipDataSO == item;
        }
        else if (item.Type == ItemDataSO.ItemType.Color && ColorDataSO != null)
        {
            return ColorDataSO == item;
        }

        return false;
    }
}