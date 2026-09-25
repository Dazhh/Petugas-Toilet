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

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        parentCanvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Jika script dimatikan dari luar, hentikan proses drag
        if (!enabled) return;

        GetComponent<NPCMovement>().isBeingDragged = true;

        originalPosition = rectTransform.position;
        originalParent = transform.parent;

        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.7f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Ikuti pergerakan kursor/sentuhan layar
        rectTransform.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Kembalikan blok raycast dan transparansi
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1.0f;

        GetComponent<NPCMovement>().isBeingDragged = false;

        // Jika tidak di-drop di atas bilik toilet yang valid, kembalikan ke antrean
        if (transform.parent == originalParent)
        {
            rectTransform.position = originalPosition;
        }
    }
}