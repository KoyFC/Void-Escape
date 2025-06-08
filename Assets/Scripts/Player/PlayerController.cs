using UnityEngine;

[RequireComponent(typeof(PlayerMovementScript))]
[RequireComponent(typeof(PlayerHealthScript))]
[RequireComponent(typeof(PlayerShootingScript))]
[RequireComponent(typeof(PlayerItemController))]
public class PlayerController : MonoBehaviour
{
    private PlayerMovementScript m_PlayerMovement = null;
    private PlayerHealthScript m_PlayerHealth = null;
    private PlayerShootingScript m_PlayerShooting = null;
    private Material m_PlayerMaterial = null;

    public PlayerMovementScript PlayerMovement => m_PlayerMovement;
    public PlayerHealthScript PlayerHealth => m_PlayerHealth;
    public PlayerShootingScript PlayerShooting => m_PlayerShooting;

    void Awake()
    {
        GetAllComponents();
        InitializeComponents();
    }

    // void Update()
    // {
    //     float hue = Mathf.Repeat(Time.time * 0.2f, 1f); // cambia entre 0 y 1
    //     m_PlayerMaterial.SetFloat("_HueShift", hue);
    // }

    private void GetAllComponents()
    {
        m_PlayerMovement = GetComponent<PlayerMovementScript>();
        m_PlayerHealth = GetComponent<PlayerHealthScript>();
        m_PlayerShooting = GetComponent<PlayerShootingScript>();
        m_PlayerMaterial = GetComponent<Renderer>().material;
    }

    private void InitializeComponents()
    {
        m_PlayerMovement.Initialize(this);
        m_PlayerHealth.Initialize(this);
        m_PlayerShooting.Initialize();
    }
}