using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ToiletDropTarget : MonoBehaviour, IDropHandler
{
    [Header("UI & Visual Settings")]
    [SerializeField] private Image stallImage;
    [SerializeField] private Sprite openDoorSprite;
    [SerializeField] private Sprite closedDoorSprite;
    [SerializeField] private Slider timerSlider;

    [Header("State Status")]
    [SerializeField] private bool isOccupied = false;
    [SerializeField] private bool isDirty = false;

    private void Awake()
    {
        if (stallImage == null) stallImage = GetComponent<Image>();
        if (timerSlider != null) timerSlider.gameObject.SetActive(false);
    }

    private void Start()
    {
        if (stallImage != null && openDoorSprite != null)
        {
            stallImage.sprite = openDoorSprite;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            // Cek alasan kenapa tidak bisa masuk untuk debugging di Console
            if (isOccupied)
            {
                Debug.LogWarning($"Bilik {gameObject.name} gagal dipakai: Masih Terisi (Occupied)!");
                return;
                GameObject npc = eventData.pointerDrag;

                // 1. Pindahkan parent ke bilik ini
                npc.transform.SetParent(transform);
                npc.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

                // 2. Tandai bilik terisi
                isOccupied = true;

                // Hapus NPC dari data antrean QueueManager & pemicu pergeseran antrean
                if (QueueManager.Instance != null)
                {
                    QueueManager.Instance.RemoveNPC(npc);
                }

                // 3. Ganti visual bilik ke Pintu Tertutup
                if (stallImage != null && closedDoorSprite != null)
                {
                    stallImage.sprite = closedDoorSprite;
                }

                // 4. Kunci drag handler NPC
                NPCDragHandler dragHandler = npc.GetComponent<NPCDragHandler>();
                if (dragHandler != null)
                {
                    dragHandler.enabled = false;
                }

                // --- INTEGRASI NPCPatience ---
                // Matikan timer kesabaran karena NPC sudah berhasil dilayani
                NPCPatience kesabaran = npc.GetComponent<NPCPatience>();
                if (kesabaran != null)
                {
                    kesabaran.SuksesMasukToilet();
                }
                // -----------------------------

                // 5. Sembunyikan visual NPC
                CanvasGroup canvasGroup = npc.GetComponent<CanvasGroup>();
                if (canvasGroup != null)
                {
                    canvasGroup.alpha = 0f;
                    canvasGroup.blocksRaycasts = false;
                }
            }

            if (isDirty)
            {
                Debug.LogWarning($"Bilik {gameObject.name} gagal dipakai: Toilet Kotor! Harus dibersihkan dulu.");
                return;
            }

            GameObject npc = eventData.pointerDrag;

            // 1. Ambil data dari ArtizarData
            float duration = 5f;
            ArtizarData artizarData = npc.GetComponent<ArtizarData>();
            if (artizarData != null)
            {
                duration = artizarData.poopDuration;
            }

            // 2. Pindahkan parent ke bilik ini
            npc.transform.SetParent(transform);
            npc.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            // 3. TANDAI IS_OCCUPIED
            isOccupied = true;

            // 4. Hapus dari antrean QueueManager agar NPC di belakangnya maju
            if (QueueManager.Instance != null)
            {
                QueueManager.Instance.RemoveNPC(npc);
            }

            // 5. Ubah pintu jadi tertutup
            if (stallImage != null && closedDoorSprite != null)
            {
                stallImage.sprite = closedDoorSprite;
            }

            // 6. Kunci drag & sembunyikan visual NPC
            NPCDragHandler dragHandler = npc.GetComponent<NPCDragHandler>();
            if (dragHandler != null) dragHandler.enabled = false;

            CanvasGroup canvasGroup = npc.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.blocksRaycasts = false;
            }

            // 7. Jalankan timer
            StartCoroutine(StartPoopingRoutine(npc, duration));
        }
    }

    private IEnumerator StartPoopingRoutine(GameObject npc, float duration)
    {
        float timer = 0f;

        if (timerSlider != null)
        {
            timerSlider.gameObject.SetActive(true);
            timerSlider.value = 0f;
        }

        while (timer < duration)
        {
            timer += Time.deltaTime;

            if (timerSlider != null)
            {
                timerSlider.value = timer / duration;
            }

            yield return null;
        }

        // BOKER SELESAI
        if (timerSlider != null)
        {
            timerSlider.gameObject.SetActive(false);
        }

        // 1. Reset Status Occupied DULU SEBELUM Destroy
        isOccupied = false;

        // 2. Jika kamu BELUM mau pake sistem toilet kotor, set isDirty ke false dulu
        // isDirty = true; // Un-comment ini kalau nanti udah bikin mekanik pembersih toilet
        isDirty = false;

        // 3. Ubah sprite ke pintu terbuka
        if (stallImage != null && openDoorSprite != null)
        {
            stallImage.sprite = openDoorSprite;
        }

        // 4. Hapus NPC dari scene
        Destroy(npc);

        Debug.Log($"Bilik {gameObject.name} Selesai Digunakan! isOccupied = {isOccupied}, isDirty = {isDirty}");
    }

    // Fungsi untuk bersihin toilet kotor nantinya
    public void CleanStall()
    {
        isDirty = false;
        isOccupied = false;
        if (stallImage != null && openDoorSprite != null)
        {
            stallImage.sprite = openDoorSprite;
            NPCDragHandler dragHandler = npc.GetComponent<NPCDragHandler>();
            if (dragHandler != null)
            {
                dragHandler.enabled = true;
            }
            
            // Opsional: Jika NPC keluar dari toilet dan butuh di-drag lagi, 
            // kamu mungkin perlu me-reset status kesabarannya di sini.
        }
        Debug.Log($"Bilik {gameObject.name} berhasil dibersihkan!");
    }
}