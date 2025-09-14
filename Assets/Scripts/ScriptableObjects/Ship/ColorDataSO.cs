using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "Color Data", menuName = "Scriptable Objects/Color Data", order = 1)]
public class ColorDataSO : ItemDataSO
{
    #region Variables
    [Header("Ship Color Data")]
    [BoxGroup("Color Data"), SerializeField] private bool m_Rainbow = false;
    [BoxGroup("Color Data", order: 0), SerializeField, HideIf("m_Rainbow")] private Color m_Tint = Color.white;
    [BoxGroup("Color Data"), SerializeField] private Color m_SecondaryTint = Color.white;
    [BoxGroup("Color Data"), SerializeField, HideIf("m_Rainbow"), Range(0, 1)] private float m_HueShift = 0;

    [Header("Roughness Color Data")]
    [BoxGroup("Color Data"), SerializeField] private Color m_RoughnessColor = Color.white;

    [Header("Emission Color Data")]
    [ColorUsage(true, true)]
    [BoxGroup("Color Data"), SerializeField] private Color m_EmissionColor = Color.white; // In order to 
    [BoxGroup("Color Data"), SerializeField] private float m_EmissionIntensity = 4.5f;
    #endregion

    #region Properties
    public override ItemType Type => ItemType.Color;

    public bool IsRainbow => m_Rainbow;
    public Color Tint => m_Tint;
    public Color SecondaryTint => m_SecondaryTint;
    public float HueShift => m_HueShift;
    public Color GlassColor => m_RoughnessColor;
    public Color EmissionColor => m_EmissionColor;
    public float EmissionIntensity => m_EmissionIntensity;
    #endregion
}