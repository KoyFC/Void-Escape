using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using System;
using DG.Tweening;

public class InGameUIManager : MonoBehaviour
{
    #region Singleton
    private static InGameUIManager m_Instance = null;
    public static InGameUIManager Instance => m_Instance;
    #endregion

    #region Variables
    [Header("UI Elements")]
    [SerializeField] private GameObject m_BaseCanvas = null;
    [SerializeField] private GameObject m_MotionCanvas = null;
    [SerializeField] private GameObject m_NoMotionCanvas = null;
    [SerializeField] private GameObject m_EscapeCanvas = null;
    [SerializeField] private GameObject m_GameOverScreen = null;

    [Header("Game Stats")]
    [SerializeField] private TextMeshProUGUI m_ScoreText = null;
    [SerializeField] private TextMeshProUGUI m_RoundText = null;
    [SerializeField] private TextMeshProUGUI m_QuitScoreText = null;
    [SerializeField] private TextMeshProUGUI m_GameOverScoreText = null;
 
    [Header("Arrows")]
    private Image m_LeftArrow = null;
    private Image m_RightArrow = null;
    [SerializeField] private Image m_MotionLeftArrowImage = null;
    [SerializeField] private Image m_MotionRightArrowImage = null;
    [Space]
    [SerializeField] private Image m_NoMotionLeftArrowImage = null;
    [SerializeField] private Image m_NoMotionRightArrowImage = null;

    [Header("Confidence Slider")]
    public float m_ConfidenceDepletionRate = 5f;
    [SerializeField] private Slider m_ConfidenceSlider = null;

    public static event Action OnConfidenceDepleted;

    [Header("Power-Up Elements")]
    [SerializeField] private Slider m_NoCooldownSlider = null;
    [SerializeField] private Slider m_ShieldSlider = null;
    [SerializeField] private Slider m_SlowMoSlider = null;
    [SerializeField] private TextMeshProUGUI m_ScoreMultiplierText = null;
    [SerializeField] private Slider m_ScoreMultiplierSlider = null;

    [Header("Perspective Change Indicator")]
    [SerializeField] private GameObject m_PerspectiveChangeIndicator = null;
    #endregion

    #region Main Methods
    void Awake()
    {
        if (m_Instance == null)
        {
            m_Instance = this;
        }
        else
        {
            Destroy(this);
        }

#if UNITY_EDITOR
        m_LeftArrow = m_MotionLeftArrowImage;
        m_RightArrow = m_MotionRightArrowImage;
#elif UNITY_ANDROID

        if (GameData.Settings.TouchControls)
        {
            m_LeftArrow = m_NoMotionLeftArrowImage;
            m_RightArrow = m_NoMotionRightArrowImage;
        }
        else
        {
            m_LeftArrow = m_MotionLeftArrowImage;
            m_RightArrow = m_MotionRightArrowImage;
        }
#else 
        m_LeftArrow = m_MotionLeftArrowImage;
        m_RightArrow = m_MotionRightArrowImage;
#endif
    }

    private void OnEnable()
    {
        ObstacleController.OnAsteroidDestroyed += UpdateConfidenceSlider;

        InGameManager.Instance.OnAlmostPerspectiveChanged += FlashPerspectiveChangeIndicator;
        InGameManager.Instance.OnScoreChanged += UpdateScoreText;
        InGameManager.Instance.OnDifficultyChanged += UpdateRoundText;

        PlayerItemController.OnNoCooldwnTimeChanged += UpdateNoCooldownSlider;
        PlayerItemController.OnShieldTimeChanged += UpdateShieldSlider;
        PlayerItemController.OnSlowMoTimeChanged += UpdateSlowMoSlider;
        PlayerItemController.OnScoreMultiplierChanged += UpdateScoreMultiplierText;
        PlayerItemController.OnScoreMultiplierTimeChanged += UpdateScoreMultiplierSlider;
    }

    private void OnDisable()
    {
        ObstacleController.OnAsteroidDestroyed -= UpdateConfidenceSlider;

        InGameManager.Instance.OnAlmostPerspectiveChanged -= FlashPerspectiveChangeIndicator;
        InGameManager.Instance.OnScoreChanged -= UpdateScoreText;
        InGameManager.Instance.OnDifficultyChanged -= UpdateRoundText;

        PlayerItemController.OnNoCooldwnTimeChanged -= UpdateNoCooldownSlider;
        PlayerItemController.OnShieldTimeChanged -= UpdateShieldSlider;
        PlayerItemController.OnSlowMoTimeChanged -= UpdateSlowMoSlider;
        PlayerItemController.OnScoreMultiplierChanged -= UpdateScoreMultiplierText;
        PlayerItemController.OnScoreMultiplierTimeChanged -= UpdateScoreMultiplierSlider;
    }

    void Start()
    {
        UpdateScoreText(0);
        
        float maxConfidence = InGameManager.Instance.MaxConfidence;

        m_ConfidenceSlider.maxValue = maxConfidence;
        m_ConfidenceSlider.value = maxConfidence;

        m_NoCooldownSlider.maxValue = 7.5f;
        m_NoCooldownSlider.value = 0f;
        m_NoCooldownSlider.gameObject.SetActive(false);

        m_ShieldSlider.maxValue = 10f;
        m_ShieldSlider.value = 0f;
        m_ShieldSlider.gameObject.SetActive(false);

        m_SlowMoSlider.maxValue = 10f;
        m_SlowMoSlider.value = 0f;
        m_SlowMoSlider.gameObject.SetActive(false);

        m_ScoreMultiplierSlider.maxValue = 10f;
        m_ScoreMultiplierSlider.value = 0f;
        m_ScoreMultiplierText.gameObject.SetActive(false);
    }
    
    // I generally don't like the Update method but it is what it is
    private void Update()
    {
        if (m_ConfidenceSlider.gameObject.activeInHierarchy && !InGameManager.Instance.ChangingPerspective)
        {
            // We deplete the confidence slider over time using the depletion rate as a percentage.
            m_ConfidenceSlider.value -= (m_ConfidenceDepletionRate / 100f) * InGameManager.Instance.MaxConfidence * Time.deltaTime; 
        }

        // Cheking if the game is over.
        if (m_ConfidenceSlider.gameObject.activeInHierarchy && m_ConfidenceSlider.value <= 0)
        {
            StartCoroutine(EnableGameOverScreen());
            OnConfidenceDepleted?.Invoke();
            Time.timeScale = 1f;
        }
    }
    #endregion

    #region UI Updates
    private void FlashPerspectiveChangeIndicator()
    {
        StartCoroutine(FlashIndicator());
    }

    private void UpdateScoreText(int newScore)
    {
        m_ScoreText.text = $"{LanguageManager.GetLocalizedText("UI_SCORE")}: {newScore}";
        // m_ScoreText.transform.DOPunchScale(Vector3.one * 0.05f, 0.1f).SetEase(Ease.OutBack);
    }

    // Method called when pausing the game.
    public void UpdateQuitScoreText()
    {
        int credits = InGameManager.Instance.GetScore() / 10;

        if (credits < 0) credits = 0;

        switch (credits)
        {
            case 1:
                m_QuitScoreText.text = $"{LanguageManager.GetLocalizedText("PAUSE_CREDIT_COUNT")} {LanguageManager.GetLocalizedText("SHOPTEXT_1_CREDIT")}.";
                break;
            default:
                m_QuitScoreText.text = $"{LanguageManager.GetLocalizedText("PAUSE_CREDIT_COUNT")} {credits} {LanguageManager.GetLocalizedText("SHOPTEXT_N_CREDITS")}.";
                break;
        }
    }

    // Method called when the game over screen is enabled.
    private void UpdateGameOverScoreText()
    {
        int credits = InGameManager.Instance.GetScore() / 10;

        if (credits < 0) credits = 0;

        switch (credits)
        {
            case 0:
                m_GameOverScoreText.text = LanguageManager.GetLocalizedText("GAMEOVER_NO_CREDITS");
                break;
            case 1:
                m_GameOverScoreText.text = LanguageManager.GetLocalizedText("GAMEOVER_1_CREDIT");
                break;
            default:
                m_GameOverScoreText.text = $"{LanguageManager.GetLocalizedText("GAMEOVER_N_CREDITS")} {credits} {LanguageManager.GetLocalizedText("SHOPTEXT_N_CREDITS")}";
                break;
        }
    }

    private void UpdateRoundText(int round)
    {
        m_RoundText.text = $"{LanguageManager.GetLocalizedText("UI_ROUND")} {round}";
    }

    private void UpdateConfidenceSlider(float newValue)
    {
        m_ConfidenceSlider.value += newValue;
    }

    private void UpdateNoCooldownSlider(float newValue)
    {
        m_NoCooldownSlider.value = newValue;
        SetSliderActive(m_NoCooldownSlider);
    }

    private void UpdateShieldSlider(float newValue)
    {
        m_ShieldSlider.value = newValue;
        SetSliderActive(m_ShieldSlider);
    }

    private void UpdateSlowMoSlider(float newValue)
    {
        m_SlowMoSlider.value = newValue;
        SetSliderActive(m_SlowMoSlider);
    }

    private void UpdateScoreMultiplierText(int multiplier)
    {
        m_ScoreMultiplierText.text = "x" + multiplier;

        if (multiplier <= 1)
        {
            m_ScoreMultiplierText.gameObject.SetActive(false);
        }
        else
        {
            m_ScoreMultiplierText.gameObject.SetActive(true);
        }
    }

    private void UpdateScoreMultiplierSlider(float newValue)
    {
        m_ScoreMultiplierSlider.value = newValue;
        SetSliderActive(m_ScoreMultiplierSlider);
    }

    private void SetSliderActive(Slider slider)
    {
        if (slider.value <= 0)
        {
            slider.gameObject.SetActive(false);
        }
        else
        {
            slider.gameObject.SetActive(true);
        }
    }
    #endregion

    #region UI Elements
    // This method enables the relevant UI elements for the current platform and controls selected.
    public void EnableUIElements()
    {
        m_BaseCanvas.SetActive(true);

#if UNITY_EDITOR
        m_MotionCanvas.SetActive(true);
        m_NoMotionCanvas.SetActive(false);
#elif UNITY_ANDROID
        if (GameData.Settings.TouchControls)
        {
            m_MotionCanvas.SetActive(false);
            m_NoMotionCanvas.SetActive(true);
        }
        else
        {
            m_MotionCanvas.SetActive(true);
            m_NoMotionCanvas.SetActive(false);
        }
#else
        m_MotionCanvas.SetActive(true);
        m_NoMotionCanvas.SetActive(false);
#endif
    }

    // This just sets all UI canvases to inactive, except the pause menu, game over, etc...
    public void DisableUIElements()
    {
        m_BaseCanvas.SetActive(false);
        m_MotionCanvas.SetActive(false);
        m_NoMotionCanvas.SetActive(false);
    }

    // This method is called on round 15 to give the player an option to quit the game.
    public void EnableEscapeCanvas()
    {
        DisableUIElements();

        m_EscapeCanvas.SetActive(true);
    }
    
    public IEnumerator EnableGameOverScreen()
    {
        DisableUIElements();
        m_BaseCanvas.SetActive(false);

        yield return new WaitForSeconds(2f);

        m_GameOverScreen.SetActive(true);
        UpdateGameOverScoreText();
    }
    #endregion

    #region Perspective Change Indicator
    private IEnumerator FlashIndicator()
    {
        Vector3 originalScale = m_PerspectiveChangeIndicator.transform.localScale;
        m_PerspectiveChangeIndicator.SetActive(true);
        m_PerspectiveChangeIndicator.transform.DOScale(originalScale, 0.2f).From(Vector3.zero).SetEase(Ease.OutBack).OnComplete(() =>
        {
            m_PerspectiveChangeIndicator.transform.localScale = originalScale;
        });

        yield return new WaitForSeconds(0.2f);

        for (int i = 0; i < 4; i++)
        {
            m_PerspectiveChangeIndicator.transform.DOPunchScale(Vector3.one * 0.33f, 0.25f).SetEase(Ease.OutBack);
            yield return new WaitForSeconds(0.75f);
        }

        m_PerspectiveChangeIndicator.transform.DOScale(Vector3.zero, 0.15f).SetEase(Ease.OutBack).OnComplete(() =>
        {
            m_PerspectiveChangeIndicator.transform.localScale = originalScale;
            m_PerspectiveChangeIndicator.SetActive(false);
        });
    }
    #endregion

    #region Arrow Rotation
    public void RotateArrows(bool returnToOriginal)
    {
        RotateSprite(m_LeftArrow, -90f, returnToOriginal);
        RotateSprite(m_RightArrow, -90f, returnToOriginal);
    }

    private void RotateSprite(Image image, float newZRotation, bool returnToOriginal)
    {
        float duration = 0.5f;
        float targetZ = returnToOriginal ? 0f : newZRotation;
        image.transform.DORotate(new Vector3(0, 0, targetZ), duration).SetEase(Ease.OutSine);
    }
    #endregion

    #region Getters
    public float GetNormalizedConfidence()
    {
        return m_ConfidenceSlider.value / m_ConfidenceSlider.maxValue;
    }

    public bool IsEscapeCanvasActive()
    {
        return m_EscapeCanvas.activeInHierarchy;
    }
    #endregion
}
