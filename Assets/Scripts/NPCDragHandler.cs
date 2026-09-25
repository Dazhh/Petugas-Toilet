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

    // Referensi komponen tambahan
    private NPCPatience patienceScript;
    private NPCMovement movementScript;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        parentCanvas = GetComponentInParent<Canvas>();
        
        // Mengambil komponen saat inisialisasi
        patienceScript = GetComponent<NPCPatience>();
        movementScript = GetComponent<NPCMovement>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Jika script dimatikan dari luar, hentikan proses drag
        if (!enabled) return;

        if (movementScript != null) movementScript.isBeingDragged = true;
        
        // Hentikan timer kesabaran saat mulai ditarik
        if (patienceScript != null) patienceScript.SetStatusDrag(true);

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

        if (movementScript != null) movementScript.isBeingDragged = false;
        
        // Lanjutkan timer kesabaran setelah dilepas
        if (patienceScript != null) patienceScript.SetStatusDrag(false);

        // Jika tidak di-drop di atas bilik toilet yang valid, kembalikan ke antrean
        if (transform.parent == originalParent)
        {
            rectTransform.position = originalPosition;
        }
    }
}