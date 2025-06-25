using UnityEngine;

[CreateAssetMenu(fileName = "Color Data", menuName = "Scriptable Objects/Color Data", order = 1)]
public class ColorDataSO : ItemDataSO
{
    #region Variables
    [Header("Ship Color Data")]
    [SerializeField] private ShipColor m_ShipColor = ShipColor.NEUTRAL;
    [SerializeField] private Color m_Tint = Color.white;
    [SerializeField, Range(0, 1)] private float m_HueShift = 0;

    [Header("Roughness Color Data")]
    [SerializeField] private Color m_RoughnessColor = Color.white;

    [Header("Emission Color Data")]
    [ColorUsage(true, true)]
    [SerializeField] private Color m_EmissionColor = Color.white; // In order to 
    [SerializeField] private float m_EmissionIntensity = 4.5f;
    #endregion

    #region Properties
    public override int ID => (int)m_ShipColor;

    public override ItemType Type => ItemType.Color;
    public ShipColor ShipColor => m_ShipColor;

    public Color Tint => m_Tint;
    public float HueShift => m_HueShift;
    public Color GlassColor => m_RoughnessColor;
    public Color EmissionColor => m_EmissionColor;
    public float EmissionIntensity => m_EmissionIntensity;
    #endregion
}