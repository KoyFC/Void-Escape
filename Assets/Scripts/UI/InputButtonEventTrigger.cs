using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InputButtonEventTrigger : MonoBehaviour
{
    private Button m_Button;
    [SerializeField] private InputActionReference m_InputActionReference;

    private void Awake()
    {
        m_Button = GetComponent<Button>();
        if (m_Button == null)
        {
            Debug.LogWarning("Button component not found on this GameObject.", gameObject);
            return;
        }
    }

    private void OnEnable()
    {
        if (m_InputActionReference != null) m_InputActionReference.action.performed += OnInputActionPerformed;
    }

    private void OnDisable()
    {
        if (m_InputActionReference != null) m_InputActionReference.action.performed -= OnInputActionPerformed;
    }

    private void OnInputActionPerformed(InputAction.CallbackContext context)
    {
        if (context.performed && m_Button != null && m_Button.interactable)
        {
            m_Button.onClick.Invoke();
        }
    }
}