using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class NPCDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector3 originalPosition;
    private Transform originalParent;
    private Canvas parentCanvas;

    private NPCPatience patienceScript;
    private NPCMovement movementScript;

    private bool IsDayCompleted => Day1CompletedLayer.Instance != null && Day1CompletedLayer.Instance.SudahSelesai;

    private bool CanDragByTutorial()
    {
        if (Day2IntroController.Instance != null && Day2IntroController.Instance.IsTutorialActive)
        {
            return Day2IntroController.Instance.CanDragNPC;
        }

        if (Day1IntroController.Instance != null)
        {
            return Day1IntroController.Instance.CanDragNPC;
        }

        return true;
    }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        parentCanvas = GetComponentInParent<Canvas>();

        patienceScript = GetComponent<NPCPatience>();
        movementScript = GetComponent<NPCMovement>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!enabled) return;
        if (IsDayCompleted) return;
        if (!CanDragByTutorial()) return;

        if (movementScript != null) movementScript.isBeingDragged = true;
        if (patienceScript != null) patienceScript.SetStatusDrag(true);

        originalPosition = rectTransform.position;
        originalParent = transform.parent;

        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.7f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!enabled) return;
        if (IsDayCompleted) return;
        if (!CanDragByTutorial()) return;

        if (parentCanvas != null)
        {
            rectTransform.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;
        }
        else
        {
            rectTransform.anchoredPosition += eventData.delta;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!enabled) return;
        if (IsDayCompleted) return;

        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1.0f;

        if (movementScript != null) movementScript.isBeingDragged = false;
        if (patienceScript != null) patienceScript.SetStatusDrag(false);

        if (transform.parent == originalParent)
        {
            rectTransform.position = originalPosition;
        }
    }
}