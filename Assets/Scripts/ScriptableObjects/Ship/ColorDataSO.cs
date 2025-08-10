using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "Color Data", menuName = "Scriptable Objects/Color Data", order = 1)]
public class ColorDataSO : ItemDataSO
{
    #region Variables
    [Header("Ship Color Data")]
    [BoxGroup("Color Data", order: 0), SerializeField] private Color m_Tint = Color.white;
    [BoxGroup("Color Data"), SerializeField, Range(0, 1)] private float m_HueShift = 0;

    [Header("Roughness Color Data")]
    [BoxGroup("Color Data"), SerializeField] private Color m_RoughnessColor = Color.white;

    [Header("Emission Color Data")]
    [ColorUsage(true, true)]
    [BoxGroup("Color Data"), SerializeField] private Color m_EmissionColor = Color.white; // In order to 
    [BoxGroup("Color Data"), SerializeField] private float m_EmissionIntensity = 4.5f;
    #endregion

    #region Properties
    public override ItemType Type => ItemType.Color;

    public Color Tint => m_Tint;
    public float HueShift => m_HueShift;
    public Color GlassColor => m_RoughnessColor;
    public Color EmissionColor => m_EmissionColor;
    public float EmissionIntensity => m_EmissionIntensity;
    #endregion
}