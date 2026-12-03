using UnityEngine;
using System.Collections;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class NPCMovement : MonoBehaviour
{
    private RectTransform rectTransform;
    public RectTransform targetSlot;

    [Header("Pengaturan Kecepatan NPC")]
    [SerializeField] private float queueMoveSpeed = 400f;  // Kecepatan jalan santai di antrean
    [SerializeField] private float escapeSpeed = 1200f;    // Kecepatan kabur saat kesabaran habis (marah)

    [HideInInspector] public bool isBeingDragged = false;
    private bool isLeaving = false;
    private bool isWalkingAwayWithCoin = false;

    // PENANDA BARU: Untuk mengunci semua pergerakan saat koin ditangkap
    private bool isStopped = false;

    // PENANDA TUTORIAL: Memastikan tutorial hanya dicek sekali per slot
    private bool hasReachedSlot = false;

    private bool IsDayCompleted => Day1CompletedLayer.Instance != null && Day1CompletedLayer.Instance.SudahSelesai;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        // 0. JIKA DAY 1 SUDAH SELESAI, HENTIKAN PERGERAKAN NPC
        if (IsDayCompleted) return;

        // 1. JIKA SUDAH DISURUH BERHENTI (KOIN DIAMBIL), JANGAN BERGERAK SAMA SEKALI!
        if (isStopped) return;

        // 2. NPC pergi karena marah (cepat - pakai escapeSpeed)
        if (isLeaving)
        {
            rectTransform.localPosition += new Vector3(escapeSpeed * Time.deltaTime, 0, 0);
            return;
        }

        // 3. NPC pergi bawa koin setelah dari toilet (jalan terus-menerus santai)
        if (isWalkingAwayWithCoin)
        {
            float kecepatanSantai = 300f;
            rectTransform.localPosition += new Vector3(kecepatanSantai * Time.deltaTime, 0, 0);
            return;
        }

        // 4. NPC maju di antrean (pakai queueMoveSpeed)
        if (targetSlot != null && !isBeingDragged)
        {
            rectTransform.position = Vector3.MoveTowards(
                rectTransform.position,
                targetSlot.position,
                queueMoveSpeed * Time.deltaTime
            );

            // Deteksi kedatangan NPC di slot antrean untuk tutorial Day 1
            if (!hasReachedSlot && Vector3.Distance(rectTransform.position, targetSlot.position) < 1f)
            {
                hasReachedSlot = true;

                if (QueueManager.Instance != null)
                {
                    QueueManager.Instance.TriggerTutorialIfFirstNPC(gameObject);
                }
            }
        }
    }

    public void SetTarget(RectTransform slot)
    {
        if (IsDayCompleted) return;

        targetSlot = slot;
        hasReachedSlot = false; // Reset penanda setiap kali diberi slot target baru
    }

    public void Pergi()
    {
        if (IsDayCompleted || isStopped) return;

        isLeaving = true;
        targetSlot = null;
        isBeingDragged = false;

        CanvasGroup cg = GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.blocksRaycasts = false;
        }

        if (QueueManager.Instance != null)
        {
            QueueManager.Instance.RemoveNPC(gameObject);
        }

        Destroy(gameObject, 5f);
    }

    public void KeluarToilet(int rewardAmount)
    {
        if (IsDayCompleted) return;

        // Simpan posisi dunia (World Position) sebelum parent-nya dilepas
        Vector3 currentWorldPos = rectTransform.position;

        // Pindahkan ke luar dari bilik toilet (ke DynamicNPCContainer jika ada, atau Canvas Utama)
        Transform targetContainer = (QueueManager.Instance != null && QueueManager.Instance.dynamicNPCContainer != null)
            ? QueueManager.Instance.dynamicNPCContainer
            : (FindObjectOfType<Canvas>() != null ? FindObjectOfType<Canvas>().transform : null);

        if (targetContainer != null)
        {
            transform.SetParent(targetContainer, false);

            // Kembalikan posisinya ke dunia nyata agar tidak melompat/hilang
            rectTransform.position = currentWorldPos;
        }

        // Paksa posisinya jadi yang paling depan di hierarki
        transform.SetAsLastSibling();

        rectTransform.localScale = Vector3.one;
        Vector3 posAman = rectTransform.localPosition;
        posAman.z = 0;
        rectTransform.localPosition = posAman;

        // --- SOLUSI LAYER & CLICKABILITY ---
        // Tambahkan Canvas dinamis dengan sorting order tinggi agar NPC & Koin SELALU tampil di depan toilet & kasir
        Canvas customCanvas = GetComponent<Canvas>();
        if (customCanvas == null)
        {
            customCanvas = gameObject.AddComponent<Canvas>();
        }
        customCanvas.overrideSorting = true;
        customCanvas.sortingOrder = 30; // Layer di atas bilik toilet & meja kasir

        GraphicRaycaster raycaster = GetComponent<GraphicRaycaster>();
        if (raycaster == null)
        {
            gameObject.AddComponent<GraphicRaycaster>();
        }

        CanvasGroup cg = GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 1f;
            cg.blocksRaycasts = true;
        }

        StartCoroutine(ExitToiletRoutine(rewardAmount));
    }

    private IEnumerator ExitToiletRoutine(int reward)
    {
        CanvasGroup cg = GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 1f;
            cg.blocksRaycasts = true;
        }

        float kecepatanKeluar = 300f;

        // Jalan ke BAWAH (keluar dari pintu) selama 0.5 detik
        float timer = 0f;
        while (timer < 0.5f)
        {
            if (IsDayCompleted) yield break;

            // Pastikan selama jalan ke bawah, dia selalu paling atas di hierarki
            transform.SetAsLastSibling();

            rectTransform.localPosition += new Vector3(0, -kecepatanKeluar * Time.deltaTime, 0);
            timer += Time.deltaTime;
            yield return null;
        }

        if (IsDayCompleted) yield break;

        // Munculkan koin & refresh sekali lagi posisinya di depan
        transform.SetAsLastSibling();
        NPCCoinHandler coinHandler = GetComponent<NPCCoinHandler>();
        if (coinHandler != null)
        {
            coinHandler.TampilkanKoin(reward);
        }

        // -------------------------------------------------------------------------
        // PENAMBAHAN FITUR: Pemicu Tutorial Step 5 setelah NPC keluar dari toilet
        // -------------------------------------------------------------------------
        if (Day2IntroController.Instance != null)
        {
            Day2IntroController.Instance.TriggerCoinTutorial(gameObject);
        }
        else if (Day1IntroController.Instance != null)
        {
            Day1IntroController.Instance.TriggerCoinTutorial(gameObject);
        }

        // Mulai jalan ke kanan
        isWalkingAwayWithCoin = true;

        Destroy(gameObject, 15f);
    }

    // Fungsi ini dipanggil dari NPCCoinHandler.cs saat koin di-klik
    public void HentikanPergerakan()
    {
        isWalkingAwayWithCoin = false;
        isLeaving = false;
        isStopped = true;  // Mengunci pergerakan di fungsi Update()
        targetSlot = null; // Menghapus memori slot antrean
    }
}