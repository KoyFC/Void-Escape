using UnityEngine;
using UnityEngine.InputSystem;

public class DevCheatScript : MonoBehaviour
{
#if UNITY_EDITOR
    private PlayerItemController m_PlayerItemController;

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            ApplyCheat(PowerUpType.NO_FIRE_COOLDOWN);
        }
        else if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            ApplyCheat(PowerUpType.SHIELD);
        }
        else if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            ApplyCheat(PowerUpType.SLOW_MO);
        }
        else if (Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            ApplyCheat(PowerUpType.SCORE_MULTIPLIER);
        }
    }

    private void ApplyCheat(PowerUpType type)
    {
        if (m_PlayerItemController == null)
        {
            m_PlayerItemController = FindFirstObjectByType<PlayerItemController>();
        }

        if (m_PlayerItemController != null)
        {
            m_PlayerItemController.HandleItemCollected(type);
            Debug.Log($"[DevCheatScript] Applied cheat: {type}");
        }
        else
        {
            Debug.LogWarning("[DevCheatScript] PlayerItemController not found in the scene.");
        }
    }
#else
    private void Awake()
    {
        Destroy(gameObject);
    }
#endif
}
