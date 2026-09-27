using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ToiletDropTarget : MonoBehaviour, IDropHandler
{
    [Header("UI & Visual Settings")]
    [SerializeField] private Image stallImage;
    [SerializeField] private Sprite openDoorSprite;   // Sprite Pintu Terbuka (Bersih)
    [SerializeField] private Sprite closedDoorSprite; // Sprite Pintu Tertutup
    [SerializeField] private Sprite dirtyStallSprite; // Sprite Toilet Kotor/Mampet
    [SerializeField] private Slider timerSlider;

    [Header("Toilet Health (Persentase)")]
    [SerializeField] private float maxToiletHealth = 100f; // Total Health 100%
    [SerializeField] private float currentToiletHealth = 100f;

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
        currentToiletHealth = maxToiletHealth;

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
            Debug.LogWarning($"Bilik {gameObject.name} gagal dipakai: Toilet Kotor/Mampet! Harus dibersihkan dulu.");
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

        // 9. INTEGRASI NPCPatience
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

        // 1. Tambah Koin & Ambil Nilai Damage Kotor NPC
        int coinsPaid = 1;
        float damageToToilet = 50f; // Fallback jika tidak ada ArtizarData

        if (npc != null)
        {
            ArtizarData artizarData = npc.GetComponent<ArtizarData>();
            if (artizarData != null)
            {
                coinsPaid = artizarData.coinsPaid;
                damageToToilet = artizarData.dirtDamage;
            }
        }

        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.AddCoins(coinsPaid);
        }

        // 2. Potong Health/Persentase Toilet
        currentToiletHealth -= damageToToilet;
        if (currentToiletHealth < 0) currentToiletHealth = 0;

        Debug.Log($"Bilik {gameObject.name} menerima damage kotor {damageToToilet}%. Sisa Health Toilet: {currentToiletHealth}%");

        // 3. Reset Status Occupied
        isOccupied = false;

        // 4. Hapus NPC dari scene
        Destroy(npc);

        // 5. Cek Apakah Toilet Sudah Rusak/Kotor (Health <= 0)
        if (currentToiletHealth <= 0)
        {
            isDirty = true;

            if (stallImage != null && dirtyStallSprite != null)
            {
                stallImage.sprite = dirtyStallSprite; // Berubah ke gambar kotor
            }

            Debug.LogWarning($"Bilik {gameObject.name} MAMPET/KOTOR! (Health 0%)");
        }
        else
        {
            // Jika masih ada sisa health %, pintu terbuka lagi
            if (stallImage != null && openDoorSprite != null)
            {
                stallImage.sprite = openDoorSprite;
            }
        }
    }

    // Fungsi untuk bersihin toilet kotor
    public void CleanStall()
    {
        isDirty = false;
        isOccupied = false;
        currentToiletHealth = maxToiletHealth; // Reset kembali ke 100%

        if (stallImage != null && openDoorSprite != null)
        {
            stallImage.sprite = openDoorSprite;
        }

        Debug.Log($"Bilik {gameObject.name} berhasil dibersihkan! Health kembali ke {currentToiletHealth}%");
    }
}