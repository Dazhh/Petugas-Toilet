using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ToiletDropTarget : MonoBehaviour, IDropHandler, IPointerClickHandler, IDragHandler, IEndDragHandler
{
    [Header("UI & Visual Settings")]
    [SerializeField] private Image stallImage;
    [SerializeField] private Sprite openDoorSprite;   // Sprite Pintu Terbuka (Bersih)
    [SerializeField] private Sprite closedDoorSprite; // Sprite Pintu Tertutup
    [SerializeField] private Sprite dirtyStallSprite; // Sprite Toilet Kotor (Butuh Pel)
    [SerializeField] private Sprite mampetStallSprite;// Sprite Toilet Mampet (Butuh Pompa)
    [SerializeField] private Slider timerSlider;      // Slider Boker & Pel Progress Bar

    [Header("Toilet Health & Kebersihan")]
    [SerializeField] private float maxToiletHealth = 100f;
    [SerializeField] private float currentToiletHealth = 100f;

    [Header("Pengaturan Kotor (Uji Coba)")]
    [SerializeField] private int useCountToDirty = 1; // Toilet kotor tiap x pemakaian
    private int currentUseCount = 0;

    [Header("State Status")]
    [SerializeField] private bool isOccupied = false;
    [SerializeField] private bool isDirty = false;    // Kotor -> Butuh Pel
    [SerializeField] private bool isMampet = false;   // Mampet -> Butuh Pompa

    [Header("Sistem Perbaikan Mampet (Klik 5x)")]
    [SerializeField] private int maxClicksToClean = 5;
    private int currentClickCount = 0;

    [Header("--- TUNING FEELING SWIPE PEL ---")]
    [Tooltip("Total akumulasi jarak drag (piksel) untuk membersihkan. Makin besar = makin banyak swipe!")]
    [SerializeField] private float requiredSwipeDistance = 3000f; // Tingkatkan misal 5000f kalau mau makin berat

    [Tooltip("Kecepatan minimal drag agar hitung sebagai usapan pel (mencegah sekadar nahan mouse).")]
    [SerializeField] private float minDragSpeedThreshold = 5f;

    private float currentSwipeProgress = 0f;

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

    // --- 1. PROSES DROP NPC ---
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        if (isOccupied)
        {
            Debug.LogWarning($"Bilik {gameObject.name} gagal dipakai: Masih Terisi!");
            return;
        }

        if (isMampet)
        {
            Debug.LogWarning($"Bilik {gameObject.name} MAMPET! Butuh Pompa & klik 5x.");
            return;
        }

        if (isDirty)
        {
            Debug.LogWarning($"Bilik {gameObject.name} KOTOR! Beli Pel di Shop & swipe di atas bilik.");
            return;
        }

        GameObject npc = eventData.pointerDrag;

        float duration = 5f;
        NPCData npcData = npc.GetComponent<NPCData>();
        if (npcData != null)
        {
            duration = npcData.poopDuration;
        }

        npc.transform.SetParent(transform);
        npc.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        isOccupied = true;

        if (QueueManager.Instance != null)
        {
            QueueManager.Instance.RemoveNPC(npc);
        }

        if (stallImage != null && closedDoorSprite != null)
        {
            stallImage.sprite = closedDoorSprite;
        }

        NPCDragHandler dragHandler = npc.GetComponent<NPCDragHandler>();
        if (dragHandler != null) dragHandler.enabled = false;

        NPCPatience kesabaran = npc.GetComponent<NPCPatience>();
        if (kesabaran != null) kesabaran.SuksesMasukToilet();

        CanvasGroup canvasGroup = npc.GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }

        StartCoroutine(StartPoopingRoutine(npc, duration));
    }

    // --- 2. RUTINITAS BOKER ---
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

        if (timerSlider != null) timerSlider.gameObject.SetActive(false);

        int coinsPaid = 1;
        float damageToToilet = 50f;

        if (npc != null)
        {
            NPCData npcData = npc.GetComponent<NPCData>();
            if (npcData != null)
            {
                coinsPaid = npcData.coinsPaid;
                damageToToilet = npcData.dirtDamage;
            }
        }

        if (CoinManager.Instance != null) CoinManager.Instance.AddCoins(coinsPaid);

        currentToiletHealth -= damageToToilet;
        if (currentToiletHealth < 0) currentToiletHealth = 0;

        currentUseCount++;
        isOccupied = false;
        Destroy(npc);

        // Pengecekan Mampet vs Kotor
        if (currentToiletHealth <= 0)
        {
            isMampet = true;
            if (stallImage != null && mampetStallSprite != null)
            {
                stallImage.sprite = mampetStallSprite;
            }
            Debug.LogWarning($"Bilik {gameObject.name} MAMPET! Beli Pompa & tap 5 kali.");
        }
        else if (currentUseCount >= useCountToDirty)
        {
            isDirty = true;
            if (stallImage != null && dirtyStallSprite != null)
            {
                stallImage.sprite = dirtyStallSprite;
            }
            Debug.LogWarning($"Bilik {gameObject.name} KOTOR! Beli Pel & swipe untuk membersihkan.");
        }
        else
        {
            if (stallImage != null && openDoorSprite != null)
            {
                stallImage.sprite = openDoorSprite;
            }
        }
    }

    // --- 3. MEKANISME POMPA (KLIK 5x) ---
    public void OnPointerClick(PointerEventData eventData)
    {
        if (isMampet && !isOccupied)
        {
            if (ShopPanelUI.Instance != null && ShopPanelUI.Instance.HasPompa())
            {
                currentClickCount++;
                Debug.Log($"Memompa bilik {gameObject.name}... ({currentClickCount}/{maxClicksToClean})");

                if (currentClickCount >= maxClicksToClean)
                {
                    ShopPanelUI.Instance.UsePompa();
                    CleanStall();
                }
            }
            else
            {
                Debug.LogWarning($"Gagal memompa! Butuh item Pompa dari Shop.");
            }
        }
    }

    // --- 4. MEKANISME SWIPE PEL DENGAN TUNING DETEKSI KOTOR ---
    public void OnDrag(PointerEventData eventData)
    {
        if (isDirty && !isMampet && !isOccupied)
        {
            if (ShopPanelUI.Instance != null && ShopPanelUI.Instance.HasPel())
            {
                float moveDelta = eventData.delta.magnitude;

                // Hanya hitung jika kecepatan usapan melewati batas minimum
                if (moveDelta >= minDragSpeedThreshold)
                {
                    currentSwipeProgress += moveDelta;

                    // Tampilkan slider progress jika ada
                    if (timerSlider != null)
                    {
                        timerSlider.gameObject.SetActive(true);
                        timerSlider.value = Mathf.Clamp01(currentSwipeProgress / requiredSwipeDistance);
                    }

                    Debug.Log($"[PEL] Progress Sapuan: {currentSwipeProgress:F0} / {requiredSwipeDistance}");

                    // Jika progres sapuan sudah memenuhi syarat total jarak
                    if (currentSwipeProgress >= requiredSwipeDistance)
                    {
                        ShopPanelUI.Instance.UsePel();
                        CleanStall();
                    }
                }
            }
            else
            {
                Debug.LogWarning($"Gagal mengepel! Kamu butuh item Pel dari Shop.");
            }
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Sembunyikan slider jika belum selesai tapi pemain melepas drag
        if (isDirty && timerSlider != null && currentSwipeProgress < requiredSwipeDistance)
        {
            // Opsional: Boleh disembunyikan atau biarkan terlihat progress-nya
            // timerSlider.gameObject.SetActive(false); 
        }
    }

    // --- 5. BERSIHKAN TOTAL ---
    public void CleanStall()
    {
        isDirty = false;
        isMampet = false;
        isOccupied = false;
        currentToiletHealth = maxToiletHealth;
        currentUseCount = 0;
        currentClickCount = 0;
        currentSwipeProgress = 0f;

        if (timerSlider != null)
        {
            timerSlider.gameObject.SetActive(false);
        }

        if (stallImage != null && openDoorSprite != null)
        {
            stallImage.sprite = openDoorSprite;
        }

        Debug.Log($"Bilik {gameObject.name} BERHASIL dibersihkan/diperbaiki!");
    }
}