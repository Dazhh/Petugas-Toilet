using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ToiletDropTarget : MonoBehaviour, IDropHandler, IPointerClickHandler
{
    [Header("UI & Visual Settings")]
    [SerializeField] private Image stallImage;
    [SerializeField] private Sprite openDoorSprite;   // Sprite Pintu Terbuka (Bersih)
    [SerializeField] private Sprite closedDoorSprite; // Sprite Pintu Tertutup
    [SerializeField] private Sprite dirtyStallSprite; // Sprite Toilet Kotor/Mampet
    [SerializeField] private Slider timerSlider;

    [Header("Toilet Health (Persentase)")]
    [SerializeField] private float maxToiletHealth = 100f;
    [SerializeField] private float currentToiletHealth = 100f;

    [Header("State Status")]
    [SerializeField] private bool isOccupied = false;
    [SerializeField] private bool isDirty = false;

    [Header("Sistem Perbaikan (Klik 5 Kali)")]
    [SerializeField] private int maxClicksToClean = 5;
    private int currentClickCount = 0;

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

        if (isDirty)
        {
            Debug.LogWarning($"Bilik {gameObject.name} gagal dipakai: Toilet Mampet! Beli Pompa & tap 5x untuk memperbaiki.");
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
        if (dragHandler != null)
        {
            dragHandler.enabled = false;
        }

        NPCPatience kesabaran = npc.GetComponent<NPCPatience>();
        if (kesabaran != null)
        {
            kesabaran.SuksesMasukToilet();
        }

        CanvasGroup canvasGroup = npc.GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }

        StartCoroutine(StartPoopingRoutine(npc, duration));
    }

    // --- 2. RUTINITAS BOKER / TIMER ---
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

        if (timerSlider != null)
        {
            timerSlider.gameObject.SetActive(false);
        }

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
            
            // Suruh NPC berjalan keluar bilik dan berikan informasi koin
            NPCMovement npcMovement = npc.GetComponent<NPCMovement>();
            if (npcMovement != null)
            {
                npcMovement.KeluarToilet(coinsPaid);
            }
        }

        // Kurangi health toilet (Toilet kotor/rusak)
        currentToiletHealth -= damageToToilet;
        if (currentToiletHealth < 0) currentToiletHealth = 0;

        // Buka pintu bilik toilet SEKARANG agar bisa langsung dipakai NPC lain
        isOccupied = false;

        if (currentToiletHealth <= 0)
        {
            isDirty = true;
            if (stallImage != null && dirtyStallSprite != null)
            {
                stallImage.sprite = dirtyStallSprite;
            }
            Debug.LogWarning($"Bilik {gameObject.name} MAMPET! Beli Pompa di Shop & tap 5 kali.");
        }
        else
        {
            if (stallImage != null && openDoorSprite != null)
            {
                stallImage.sprite = openDoorSprite;
            }
        }
    }

    // --- 3. MEKANISME KLIK 5 KALI DENGAN SYARAT PUNYA POMPA ---
    public void OnPointerClick(PointerEventData eventData)
    {
        if (isDirty && !isOccupied)
        {
            // Syarat: Wajib punya minimal 1 Pompa di ShopPanelUI
            if (ShopPanelUI.Instance != null && ShopPanelUI.Instance.HasPompa())
            {
                currentClickCount++;
                Debug.Log($"Memompa bilik {gameObject.name}... ({currentClickCount}/{maxClicksToClean})");

                if (currentClickCount >= maxClicksToClean)
                {
                    // Gunakan/Kurangi 1 pompa dari inventory saat selesai perbaikan
                    ShopPanelUI.Instance.UsePompa();
                    CleanStall();
                }
            }
            else
            {
                Debug.LogWarning($"Gagal memompa bilik {gameObject.name}! Kamu belum punya item Pompa Toilet. Beli dulu di Shop!");
            }
        }
    }

    // --- 4. FUNGSIONALITAS BERSIHKAN ---
    public void CleanStall()
    {
        isDirty = false;
        isOccupied = false;
        currentToiletHealth = maxToiletHealth;
        currentClickCount = 0;

        if (stallImage != null && openDoorSprite != null)
        {
            stallImage.sprite = openDoorSprite;
        }

        Debug.Log($"Bilik {gameObject.name} berhasil dipompa dan dibersihkan! Health kembali ke {currentToiletHealth}%");
    }
}