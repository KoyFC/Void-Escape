using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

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
    [SerializeField] private Image m_PanelImage;

    [Header("Fading Settings")]
    [SerializeField] private float m_PanelFadeTime = 1f;
    [Tooltip("Delay before the panel starts fading out after the scene is loaded.")]
    [SerializeField] private float m_PanelFadeDelay = 0f;
    [SerializeField] private float m_SceneLoadDelay = 0.5f;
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
        
        m_PanelImage.DOFade(0f, m_PanelFadeTime).From(1f).SetDelay(m_PanelFadeDelay).SetUpdate(true).OnComplete(() =>
        {
            m_PanelImage.gameObject.SetActive(false);
        });
    }
    #endregion

    #region Public Methods
    // This method is mostly called by buttons on the scene, but it is also used by the GameManager script to reload the Main Menu scene.
    public void FadeInAndLoadScene(string sceneName)
    {
        m_PanelImage.DOKill();
        m_PanelImage.gameObject.SetActive(true);

        Sequence sequence = DOTween.Sequence();
        sequence.SetUpdate(true);
        sequence.Append(m_PanelImage.DOFade(1f, m_PanelFadeTime));
        sequence.AppendInterval(m_SceneLoadDelay);
        sequence.AppendCallback(() => 
        {
            m_SceneManager.LoadScene(sceneName);
        });
    }
    #endregion
}
