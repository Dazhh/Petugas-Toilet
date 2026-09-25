using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class NPCMovement : MonoBehaviour
{
    private RectTransform rectTransform;
    public RectTransform targetSlot;
    public float moveSpeed = 1200f; // Kecepatan khusus UI Canvas

    [HideInInspector] public bool isBeingDragged = false;
    
    // Status apakah NPC sedang marah dan pergi meninggalkan antrean
    private bool isLeaving = false; 

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        // 1. Jika NPC marah, dia akan berjalan lurus keluar layar
        if (isLeaving)
        {
            // DIUBAH DI SINI: Vector3.right agar lari ke kanan
            rectTransform.position += Vector3.right * moveSpeed * Time.deltaTime;
            return; // Hentikan eksekusi di bawahnya agar tidak bertabrakan dengan logika antrean
        }

        // 2. NPC bergerak jika ada target slot dan tidak sedang di-drag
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

    // Fungsi ini dipanggil dari NPCPatience.cs saat waktu tunggu habis
    public void Pergi()
    {
        isLeaving = true;
        targetSlot = null; // Lepaskan dari slot antrean saat ini

        // Hapus NPC dari data antrean agar NPC di belakangnya bisa maju
        if (QueueManager.Instance != null)
        {
            QueueManager.Instance.RemoveNPC(gameObject);
        }
    }
}