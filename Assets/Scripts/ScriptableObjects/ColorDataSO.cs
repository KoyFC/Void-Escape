using UnityEngine;

[CreateAssetMenu(fileName = "Color Data", menuName = "Scriptable Objects/Color Data", order = 1)]
public class ColorDataSO : ItemDataSO
{
    [Header("Color Data")]
    [SerializeField] private ShipColor m_ShipColor = ShipColor.NEUTRAL;
    [SerializeField] private Color m_Tint = Color.white;
    [SerializeField, Range(0, 1)] private float m_HueShift = 0;

    public override int ID => (int)m_ShipColor;

    public override ItemType Type => ItemType.Color;
    public ShipColor ShipColor => m_ShipColor;

    public Color Tint => m_Tint;
    public float HueShift => m_HueShift;
}