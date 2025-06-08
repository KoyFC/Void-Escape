using UnityEngine;

public class PlayerColorController : MonoBehaviour
{
    private Material m_PlayerMaterial = null;

    public void Awake()
    {
        m_PlayerMaterial = GetComponent<Renderer>().material;

        SetColor(GameManager.Instance.m_CurrentSpaceShip.colorDataSO);
    }

    public void SetColor(ColorDataSO colorData)
    {
        m_PlayerMaterial.color = colorData.Tint;
        m_PlayerMaterial.SetFloat("_HueShift", colorData.HueShift);
    }
    
    // void Update()
    // {
    //     float hue = Mathf.Repeat(Time.time * 0.2f, 1f); // cambia entre 0 y 1
    //     m_PlayerMaterial.SetFloat("_HueShift", hue);
    // }
}
