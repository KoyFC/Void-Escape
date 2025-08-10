using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using DG.Tweening;

public class MenuEventSystemHandler : MonoBehaviour
{
    #region Variables
    [Header("References")]
    [SerializeField] protected List<Selectable> m_Selectables = new();
    [SerializeField] protected Selectable m_FirstSelected = null;
    protected Selectable m_LastSelected = null;

    [Header("Controls")]
    [SerializeField] protected InputActionReference m_NavigationReference = null;

    [Header("Animations")]
    [SerializeField] protected float m_SelectedAnimationScale = 1.1f;
    [SerializeField] protected float m_ScaleDuration = 0.25f;

    protected Dictionary<Selectable, Vector3> m_Scales = new();

    [Header("Tweens")]
    protected Tween m_ScaleUpTween = null;
    protected Tween m_ScaleDownTween = null;
    #endregion

    #region Events
    public static event Action OnSelectEvent = null;
    public static event Action OnDeselectEvent = null;
    #endregion

    #region Unity Methods
    private void Awake()
    {
        // Initialize the scales dictionary with the original scales of the selectables
        foreach (Selectable selectable in m_Selectables)
        {
            AddSelectionListeners(selectable);
            m_Scales.Add(selectable, selectable.transform.localScale);
        }
    }

    private void OnEnable()
    {
        // if (ShopManager.Instance != null) ShopManager.Instance.SetEventSystemHandler(this);

        m_NavigationReference.action.performed += OnNavigate;

        // Ensure the selectables are enabled when the script is enabled
        for (int i = 0; i < m_Selectables.Count; i++)
        {
            m_Selectables[i].transform.localScale = m_Scales[m_Selectables[i]];
        }

        SelectDefaultGameObject();
    }

    private void OnDisable()
    {
        m_NavigationReference.action.performed -= OnNavigate;

        // Kill any active tweens to prevent them from interfering with the next selection
        m_ScaleUpTween?.Kill(true);
        m_ScaleDownTween?.Kill(true);
    }
    #endregion

    public void SelectDefaultGameObject()
    {
        StartCoroutine(SelectFirstAfterDelay());
    }

    private IEnumerator SelectFirstAfterDelay()
    {
        yield return new WaitForEndOfFrame(); // Wait for the end of the frame to ensure all UI elements are initialized
        if (m_FirstSelected == null)
        {
            Debug.LogWarning("First selected object is not set.", this);
            yield break;
        }
        EventSystem.current.SetSelectedGameObject(m_FirstSelected.gameObject);
    }

    #region Selection Listeners
    protected virtual void AddSelectionListeners(Selectable selectable)
    {
        // Get the event trigger component and add it if it doesn't exist
        EventTrigger trigger = selectable.GetComponent<EventTrigger>();
        if (trigger == null) trigger = selectable.gameObject.AddComponent<EventTrigger>();

        // Add the SELECT event
        EventTrigger.Entry SelectEntry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.Select
        };
        SelectEntry.callback.AddListener(OnSelect);
        trigger.triggers.Add(SelectEntry);

        // Add the DESELECT event
        EventTrigger.Entry DeselectEntry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.Deselect
        };
        DeselectEntry.callback.AddListener(OnDeselect);
        trigger.triggers.Add(DeselectEntry);

        // Add the ONPOINTER ENTER event
        EventTrigger.Entry PointerEnterEntry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerEnter
        };
        PointerEnterEntry.callback.AddListener(OnPointerEnter);
        trigger.triggers.Add(PointerEnterEntry);

        // Add the ONPOINTER EXIT event
        EventTrigger.Entry PointerExitEntry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerExit
        };
        PointerExitEntry.callback.AddListener(OnPointerExit);
        trigger.triggers.Add(PointerExitEntry);

        EventTrigger.Entry PointerClickEntry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerClick
        };
        PointerClickEntry.callback.AddListener(OnPointerClick);
        trigger.triggers.Add(PointerClickEntry);
    }
    #endregion

    #region On Selection Methods
    protected virtual void OnSelect(BaseEventData eventData)
    {
        m_LastSelected = eventData.selectedObject.GetComponent<Selectable>();
        ScaleUpTween(eventData);
    }

    protected virtual void OnDeselect(BaseEventData eventData)
    {
        ScaleDownTween(eventData);
    }

    protected void ScaleUpTween(BaseEventData eventData)
    {
        eventData.selectedObject.transform.localScale = m_Scales[m_LastSelected];

        Vector3 newScale = eventData.selectedObject.transform.localScale * m_SelectedAnimationScale;
        m_ScaleUpTween = eventData.selectedObject.transform.DOScale(newScale, m_ScaleDuration).SetUpdate(true);

        OnSelectEvent?.Invoke();
    }

    protected void ScaleDownTween(BaseEventData eventData)
    {
        eventData.selectedObject.transform.DOKill();
        Selectable selectable = eventData.selectedObject.GetComponent<Selectable>();
        m_ScaleDownTween = eventData.selectedObject.transform.DOScale(m_Scales[selectable], m_ScaleDuration).SetUpdate(true);

        OnDeselectEvent?.Invoke();
    }
    #endregion

    #region On Pointer Methods
    protected virtual void OnPointerEnter(BaseEventData eventData)
    {
        PointerEventData pointerData = eventData as PointerEventData;

        if (pointerData == null)
        {
            return;
        }

        // We do it this way to ensure we get ignore raycast targets like text
        Selectable selectable = pointerData.pointerEnter.GetComponentInParent<Selectable>();
        if (selectable == null)
        {
            selectable = pointerData.selectedObject.GetComponentInChildren<Selectable>();
        }

        pointerData.selectedObject = selectable.gameObject;
    }

    protected virtual void OnPointerExit(BaseEventData eventData)
    {
        PointerEventData pointerData = eventData as PointerEventData;

        if (pointerData == null) return;

        pointerData.selectedObject = null;
    }

    protected virtual void OnPointerClick(BaseEventData eventData)
    {
        PointerEventData pointerData = eventData as PointerEventData;

        if (pointerData == null) return;

        // Set the selected object to itself
        // This is done to ensure that the object stays selected if the pointer is still over it but the event system's current selected object changes
        pointerData.selectedObject = pointerData.pointerEnter;
    }
    #endregion

    #region On Navigation Methods
    protected virtual void OnNavigate(InputAction.CallbackContext context)
    {
        if (EventSystem.current.currentSelectedGameObject == null && m_LastSelected != null)
        {
            EventSystem.current.SetSelectedGameObject(m_LastSelected.gameObject);
        }
    }
    #endregion

    #region Public Methods
    public void SetFirstSelected(Selectable selectable)
    {
        m_FirstSelected = selectable;
    }
    #endregion
}
