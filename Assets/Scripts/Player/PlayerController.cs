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
    private PlayerColorController m_PlayerColorController = null;

    public PlayerMovementScript PlayerMovement => m_PlayerMovement;
    public PlayerHealthScript PlayerHealth => m_PlayerHealth;
    public PlayerShootingScript PlayerShooting => m_PlayerShooting;

    void Awake()
    {
        GetAllComponents();
        InitializeComponents();
    }

    private void GetAllComponents()
    {
        m_PlayerMovement = GetComponent<PlayerMovementScript>();
        m_PlayerHealth = GetComponent<PlayerHealthScript>();
        m_PlayerShooting = GetComponent<PlayerShootingScript>();
        m_PlayerColorController = GetComponent<PlayerColorController>();
    }

    private void InitializeComponents()
    {
        m_PlayerMovement.Initialize(this);
        m_PlayerHealth.Initialize(this);
        m_PlayerShooting.Initialize();
    }
}