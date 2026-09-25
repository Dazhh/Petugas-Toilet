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
        if (eventData.pointerDrag == null) return;

        // 1. Cek validasi kondisi toilet
        if (isOccupied)
        {
            Debug.LogWarning($"Bilik {gameObject.name} gagal dipakai: Masih Terisi (Occupied)!");
            return;
        }

        if (isDirty)
        {
            Debug.LogWarning($"Bilik {gameObject.name} gagal dipakai: Toilet Kotor! Harus dibersihkan dulu.");
            return;
        }

        // 2. Ambil referensi NPC
        GameObject npc = eventData.pointerDrag;

        // 3. Ambil data durasi dari ArtizarData (jika ada)
        float duration = 5f;
        ArtizarData artizarData = npc.GetComponent<ArtizarData>();
        if (artizarData != null)
        {
            duration = artizarData.poopDuration;
        }

        // 4. Pindahkan parent NPC ke bilik ini
        npc.transform.SetParent(transform);
        npc.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        // 5. Tandai bilik terisi (isOccupied)
        isOccupied = true;

        // 6. Hapus NPC dari data antrean QueueManager agar NPC di belakangnya maju
        if (QueueManager.Instance != null)
        {
            QueueManager.Instance.RemoveNPC(npc);
        }

        // 7. Ganti visual bilik ke Pintu Tertutup
        if (stallImage != null && closedDoorSprite != null)
        {
            stallImage.sprite = closedDoorSprite;
        }

        // 8. Kunci drag handler NPC
        NPCDragHandler dragHandler = npc.GetComponent<NPCDragHandler>();
        if (dragHandler != null)
        {
            dragHandler.enabled = false;
        }

        // 9. INTEGRASI NPCPatience (Matikan timer kesabaran karena sukses masuk toilet)
        NPCPatience kesabaran = npc.GetComponent<NPCPatience>();
        if (kesabaran != null)
        {
            kesabaran.SuksesMasukToilet();
        }

        // 10. Sembunyikan visual NPC
        CanvasGroup canvasGroup = npc.GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }

        // 11. Jalankan timer boker
        StartCoroutine(StartPoopingRoutine(npc, duration));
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

        // Reset status
        isOccupied = false;
        isDirty = false; // Set ke true kalau mekanik pembersih toilet sudah aktif

        // Ubah sprite ke pintu terbuka
        if (stallImage != null && openDoorSprite != null)
        {
            stallImage.sprite = openDoorSprite;
        }

        // Hapus NPC dari scene
        Destroy(npc);

        Debug.Log($"Bilik {gameObject.name} Selesai Digunakan!");
    }

    // Fungsi untuk bersihin toilet kotor nantinya
    public void CleanStall()
    {
        isDirty = false;
        isOccupied = false;

        if (stallImage != null && openDoorSprite != null)
        {
            stallImage.sprite = openDoorSprite;
        }

        Debug.Log($"Bilik {gameObject.name} berhasil dibersihkan!");
    }
}