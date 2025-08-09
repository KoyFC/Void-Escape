using UnityEngine;
using System.Collections.Generic;
using System;

public class PlayerColorController : MonoBehaviour
{

    private enum MaterialType
    {
        Ship,
        Roughness,
        Emission
    }

    [Tooltip("Order of materials in the renderer. Add the values accordingly, ensuring the elements of this list are in the same order as in the player's material.")]
    [SerializeField] private List<MaterialType> m_MaterialOrder = new List<MaterialType> // This list is used to determine the order in which materials are inside the renderer, set through the inspector.
    {
        MaterialType.Ship
    };

    [SerializeField] private Renderer m_Renderer;
    private Material m_ShipMaterial;
    private Material m_RoughnessMaterial;
    private Material m_EmissionMaterial;

    private Material[] m_PlayerMaterials = null;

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

    // private void OnEnable()
    // {
    //     SpaceshipManager.Instance.OnShipColorChanged += SetColors; // Call on color changed for obvious reasons.
    // }

    // private void OnDisable()
    // {
    //     SpaceshipManager.Instance.OnShipColorChanged -= SetColors;
    // }

    public void SetColors(ColorDataSO colorData)
    {
        if (m_ShipMaterial != null)
        {
            m_ShipMaterial.color = colorData.Tint;
            m_ShipMaterial.SetFloat("_HueShift", colorData.HueShift);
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
