using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class PlayerColorController : MonoBehaviour
{
    private enum MaterialType
    {
        Ship,
        Roughness,
        Emission
    }

    [Tooltip("Order of materials in the renderer. Add the values accordingly, ensuring the elements of this list are in the same order as in the player's material.")]
    [SerializeField]
    private List<MaterialType> m_MaterialOrder = new List<MaterialType> // This list is used to determine the order in which materials are inside the renderer, set through the inspector.
    {
        MaterialType.Ship
    };

    [SerializeField] private Renderer m_Renderer;
    private Material m_ShipMaterial;
    private Material m_RoughnessMaterial;
    private Material m_EmissionMaterial;

    private Material[] m_PlayerMaterials = null;

    private readonly float m_ColorBlendTime = 0.33f; // Time taken to blend between colors.
    private bool m_IsRainbowActive = false;

    private void Start()
    {
        if (m_Renderer == null) m_Renderer = GetComponent<Renderer>();

        m_PlayerMaterials = m_Renderer.materials;

        for (int i = 0; i < m_PlayerMaterials.Length; i++)
        {
            switch (m_MaterialOrder[i])
            {
                case MaterialType.Ship:
                    m_ShipMaterial = m_PlayerMaterials[i];
                    break;
                case MaterialType.Roughness:
                    m_RoughnessMaterial = m_PlayerMaterials[i];
                    break;
                case MaterialType.Emission:
                    m_EmissionMaterial = m_PlayerMaterials[i];
                    break;
            }
        }

        SetColors(CurrentSpaceship.ColorDataSO); // Call on start to ensure colors are set when the ship type is changed.
    }

    private void Update()
    {
        if (m_IsRainbowActive && m_ShipMaterial != null)
        {
            m_ShipMaterial.SetFloat("_HueShift", (Time.unscaledTime / 15f) % 1f);
        }
    }

    public void SetColors(ColorDataSO colorData)
    {
        m_IsRainbowActive = colorData != null && colorData.IsRainbow;

        if (m_ShipMaterial != null)
        {
            m_ShipMaterial.DOKill();
            m_ShipMaterial.SetColor("_ColorB", colorData.SecondaryTint);

            if (colorData.IsRainbow)
            {
                m_ShipMaterial.color = Color.red;
            }
            else
            {
                m_ShipMaterial.DOColor(colorData.Tint, m_ColorBlendTime * 0.5f)
                    .SetUpdate(true)
                    .SetEase(Ease.InOutSine);

                m_ShipMaterial.DOFloat(colorData.HueShift, "_HueShift", m_ColorBlendTime * 0.5f)
                    .SetUpdate(true)
                    .SetEase(Ease.InOutSine);
            }

        }

        if (m_RoughnessMaterial != null)
        {
            m_RoughnessMaterial.color = colorData.GlassColor;
        }

        if (m_EmissionMaterial != null)
        {
            m_EmissionMaterial.SetColor("_EmissionColor", colorData.EmissionColor * colorData.EmissionIntensity); // Multiplying increases the emission intensity.
        }
    }
}
