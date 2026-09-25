using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class NPCMovement : MonoBehaviour
{
    private RectTransform rectTransform;
    public RectTransform targetSlot;
    public float moveSpeed = 1200f; // Kecepatan khusus UI Canvas

    [HideInInspector] public bool isBeingDragged = false;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        // NPC bergerak jika ada target slot dan tidak sedang di-drag
        if (targetSlot != null && !isBeingDragged)
        {
            // Bergerak dari posisi sekarang menuju target slot
            rectTransform.position = Vector3.MoveTowards(
                rectTransform.position,
                targetSlot.position,
                moveSpeed * Time.deltaTime
            );
        }
    }

    public void SetTarget(RectTransform slot)
    {
        targetSlot = slot;
        Debug.Log($"Target slot NPC diatur ke: {slot.name} di posisi {slot.position}");
    }
}