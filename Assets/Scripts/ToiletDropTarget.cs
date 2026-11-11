using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ToiletDropTarget : MonoBehaviour, IDropHandler, IPointerClickHandler, IDragHandler
{
    [Header("UI & Visual Settings")]
    [SerializeField] private Image stallImage;
    [SerializeField] private Sprite openDoorSprite;   // Sprite Pintu Terbuka (Bersih)
    [SerializeField] private Sprite closedDoorSprite; // Sprite Pintu Tertutup
    [SerializeField] private Sprite dirtyStallSprite; // Sprite Toilet Kotor (Butuh Pel)
    [SerializeField] private Sprite mampetStallSprite;// Sprite Toilet Mampet (Butuh Pompa)
    [SerializeField] private Slider timerSlider;

    [Header("Toilet Health (Persentase)")]
    [SerializeField] private float maxToiletHealth = 100f;
    [SerializeField] private float currentToiletHealth = 100f;

    [Header("Pengaturan Kondisi Kotor (Uji Coba)")]
    [Tooltip("Berapa kali pemakaian sebelum toilet menjadi kotor (Butuh Pel)")]
    [SerializeField] private int useCountToDirty = 1;
    private int currentUseCount = 0;

    [Header("State Status")]
    [SerializeField] private bool isOccupied = false;
    [SerializeField] private bool isDirty = false;   // Kondisi Kotor -> Butuh Pel & Swipe
    [SerializeField] private bool isMampet = false;  // Kondisi Mampet -> Butuh Pompa & Tap 5x

    [Header("Sistem Perbaikan Mampet (Klik 5 Kali)")]
    [SerializeField] private int maxClicksToClean = 5;
    private int currentClickCount = 0;

    [Header("--- TUNING FEELING SWIPE PEL ---")]
    [Tooltip("Total akumulasi jarak drag (piksel) untuk membersihkan kotoran. Makin besar = makin banyak swipe!")]
    [SerializeField] private float requiredSwipeDistance = 3000f;
    [Tooltip("Kecepatan minimal drag agar terhitung sebagai usapan mengepel.")]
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
            Debug.LogWarning($"Bilik {gameObject.name} MAMPET! Beli Pompa di Shop & tap 5 kali.");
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
            canvasGroup.alpha = 0.0f;
            canvasGroup.blocksRaycasts = false;
        }

        // PEMICU STEP 4: Lepas overlay Step 3 & panggil Step 4 setelah NPC berhasil masuk bilik
        if (Day1IntroController.Instance != null)
        {
            Day1IntroController.Instance.ResumeBetweenSteps();
            if (timerSlider != null)
            {
                Day1IntroController.Instance.TriggerToiletTimerTutorial(timerSlider.gameObject);
            }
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

            NPCMovement npcMovement = npc.GetComponent<NPCMovement>();
            if (npcMovement != null)
            {
                npcMovement.KeluarToilet(coinsPaid);
            }
        }

        currentUseCount++;
        isOccupied = false;

        // PENANGANAN KHUSUS UJI COBA SETELAH STEP 8
        if (Day1IntroController.Instance != null && Day1IntroController.Instance.IsTrialAfterStep8)
        {
            Day1IntroController.Instance.ConsumeTrialStep8();
            Day1IntroController.Instance.SetLastUsedToilet(gameObject); // Simpan bilik yang dipilih pemain
            Day1IntroController.Instance.PrepareStep10();               // Persiapkan penanda untuk Step 10

            // Ubah status toilet yang dituju menjadi KOTOR
            isDirty = true;
            isMampet = false;
            if (stallImage != null && dirtyStallSprite != null)
            {
                stallImage.sprite = dirtyStallSprite;
            }

            Debug.LogWarning($"[STEP 8 TRIAL] Bilik {gameObject.name} otomatis KOTOR setelah dipakai!");

            if (QueueManager.Instance != null)
            {
                QueueManager.Instance.SpawnSatuNPCSajaSetelahStep8(3f);
            }
        }
        else
        {
            // Logika Kerusakan Normal Gameplay
            currentToiletHealth -= damageToToilet;
            if (currentToiletHealth < 0) currentToiletHealth = 0;

            if (currentToiletHealth <= 0)
            {
                isMampet = true;
                if (stallImage != null && mampetStallSprite != null)
                {
                    stallImage.sprite = mampetStallSprite;
                }
                Debug.LogWarning($"Bilik {gameObject.name} MAMPET! Beli Pompa di Shop & tap 5 kali.");
            }
            else if (currentUseCount >= useCountToDirty)
            {
                isDirty = true;
                if (stallImage != null && dirtyStallSprite != null)
                {
                    stallImage.sprite = dirtyStallSprite;
                }
                Debug.LogWarning($"Bilik {gameObject.name} KOTOR! Beli Pel di Shop & swipe untuk membersihkan.");
            }
            else
            {
                if (stallImage != null && openDoorSprite != null)
                {
                    stallImage.sprite = openDoorSprite;
                }
            }
        }
    }

    // --- 3. MEKANISME KLIK 5 KALI UNTUK TOILET MAMPET (POMPA) ---
    public void OnPointerClick(PointerEventData eventData)
    {
        if (isMampet && !isOccupied)
        {
            bool isPompaReady = ShopPanelUI.Instance != null && 
                                ShopPanelUI.Instance.HasPompa() && 
                                (ShopPanelUI.Instance.IsPompaSelected || (Day1IntroController.Instance != null && Day1IntroController.Instance.IsTutorialActive && Day1IntroController.Instance.CurrentTutorialStep == 16));

            if (isPompaReady)
            {
                currentClickCount++;
                Debug.Log($"Memompa bilik {gameObject.name}... ({currentClickCount}/{maxClicksToClean})");

                if (currentClickCount >= maxClicksToClean)
                {
                    if (ShopPanelUI.Instance != null)
                    {
                        ShopPanelUI.Instance.UsePompa();
                    }
                    CleanStall();
                }
            }
            else
            {
                Debug.LogWarning($"Gagal memompa bilik {gameObject.name}! Pilih item Pompa terlebih dahulu di HUD.");
            }
        }
    }

    // --- 4. MEKANISME SWIPE / DRAG UNTUK TOILET KOTOR (PEL) ---
    public void OnDrag(PointerEventData eventData)
    {
        if (isDirty && !isMampet && !isOccupied)
        {
            bool isPelReady = ShopPanelUI.Instance != null && 
                              ShopPanelUI.Instance.HasPel() && 
                              (ShopPanelUI.Instance.IsPelSelected || (Day1IntroController.Instance != null && Day1IntroController.Instance.IsTutorialActive && Day1IntroController.Instance.CurrentTutorialStep == 17));

            if (isPelReady)
            {
                float moveDelta = eventData.delta.magnitude;

                if (moveDelta >= minDragSpeedThreshold)
                {
                    currentSwipeProgress += moveDelta;

                    if (timerSlider != null)
                    {
                        timerSlider.gameObject.SetActive(true);
                        timerSlider.value = Mathf.Clamp01(currentSwipeProgress / requiredSwipeDistance);
                    }

                    Debug.Log($"[PEL] Progress Mengepel: {currentSwipeProgress:F0} / {requiredSwipeDistance}");

                    if (currentSwipeProgress >= requiredSwipeDistance)
                    {
                        if (ShopPanelUI.Instance != null)
                        {
                            ShopPanelUI.Instance.UsePel();
                        }
                        CleanStall();
                    }
                }
            }
            else
            {
                Debug.LogWarning($"Gagal mengepel bilik {gameObject.name}! Pilih item Pel terlebih dahulu di HUD.");
            }
        }
    }

    // --- 5. FUNGSIONALITAS BERSIHKAN TOTAL ---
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

        // Pemicu otomatis dari Step 17 ke Step 18 saat toilet selesai dibersihkan
        if (Day1IntroController.Instance != null && Day1IntroController.Instance.CurrentTutorialStep == 17)
        {
            Day1IntroController.Instance.OnToiletCleanedInTutorial();
        }

        Debug.Log($"Bilik {gameObject.name} berhasil dibersihkan dan siap digunakan kembali!");
    }
}