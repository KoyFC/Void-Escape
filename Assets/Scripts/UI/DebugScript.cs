using UnityEngine;
using UnityEngine.InputSystem;

public class DebugScript : MonoBehaviour
{
    [SerializeField] TMPro.TextMeshProUGUI m_Text;

    private void Update()
    {
        m_Text.text = "FPS: " + (int)(1.0f / Time.unscaledDeltaTime)
            + "\nAccelerometer: " + Accelerometer.current + " / " + Accelerometer.current?.enabled
            + " / " + PlayerInputScript.Instance.AccelerometerInput;
    }
}
