using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

// This script is responsible for managing the fade in and fade out effects of the UI panel when loading new scenes.
public class FadeManager : MonoBehaviour
{
    #region Singleton
    private static FadeManager m_Instance = null;
    public static FadeManager Instance => m_Instance;
    #endregion

    #region Variables
    [Header("Object References")]
    [SerializeField] private SceneManagerScript m_SceneManager = null;

    [Header("UI Elements")]
    [SerializeField] private GameObject m_BlackPanel = null;
    private Image m_PanelImage;

    [Header("Fading Settings")]
    public float m_PanelFadeTime = 1f;
    public float m_SceneLoadDelay = 0.5f;
    #endregion

    #region Main Methods
    private void Awake()
    {
        if (m_Instance == null)
        {
            m_Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        m_PanelImage = m_BlackPanel.GetComponent<Image>();
    }
    #endregion

    #region Events
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded; // We want to call the OnSceneLoaded method when a new scene is loaded.
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;
        StartCoroutine(FadeInPanel());
    }
    #endregion

    #region Public Methods
    // This method is mostly called by buttons on the scene, but it is also used by the GameManager script to reload the Main Menu scene.
    public void FadeOutAndLoadScene(string sceneName)
    {
        StartCoroutine(FadeOutAndLoad(sceneName));
    }
    #endregion

    #region Coroutines
    // "Fade In / Out" refers to the "scene" fading in or out, not the panel. I admit this is kinda confusing.
    private IEnumerator FadeInPanel()
    {
        m_PanelImage.color = new Color(0f, 0f, 0f, 1f);

        float elapsedTime = 0f;
        while (elapsedTime < m_PanelFadeTime)
        {
            elapsedTime += Time.deltaTime;
            m_PanelImage.color = new Color(0f, 0f, 0f, Mathf.Lerp(1f, 0f, elapsedTime / m_PanelFadeTime));
            yield return null;
        }
    }

    private IEnumerator FadeOutPanel()
    {
        m_PanelImage.color = new Color(0f, 0f, 0f, 0f);

        float elapsedTime = 0f;
        while (elapsedTime < m_PanelFadeTime)
        {
            elapsedTime += Time.unscaledDeltaTime;
            m_PanelImage.color = new Color(0f, 0f, 0f, Mathf.Lerp(0f, 1f, elapsedTime / m_PanelFadeTime));
            yield return null;
        }
    }

    private IEnumerator FadeOutAndLoad(string sceneName)
    {
        StartCoroutine(FadeOutPanel());
        yield return new WaitForSecondsRealtime(m_PanelFadeTime + m_SceneLoadDelay);

        m_SceneManager.LoadScene(sceneName);
    }
    #endregion
}
