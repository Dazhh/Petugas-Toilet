using UnityEngine;
using System.Collections;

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

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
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
        }
    }

    public void SetTarget(RectTransform slot)
    {
        targetSlot = slot;
    }

    public void Pergi()
    {
        if (isStopped) return;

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
        // Simpan posisi dunia (World Position) sebelum parent-nya dilepas
        Vector3 currentWorldPos = rectTransform.position;

        // Pindahkan ke luar dari bilik toilet (ke Root / Canvas Utama)
        Transform mainCanvasTransform = FindObjectOfType<Canvas>() != null ? FindObjectOfType<Canvas>().transform : null;
        if (mainCanvasTransform != null)
        {
            transform.SetParent(mainCanvasTransform, false);

            // Kembalikan posisinya ke dunia nyata agar tidak melompat/hilang
            rectTransform.position = currentWorldPos;
        }

        // Paksa posisinya jadi yang paling depan
        transform.SetAsLastSibling();

        rectTransform.localScale = Vector3.one;
        Vector3 posAman = rectTransform.localPosition;
        posAman.z = 0;
        rectTransform.localPosition = posAman;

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

        // Jalan ke BAWAH (keluar dari pintu)
        float timer = 0f;
        while (timer < 0.5f)
        {
            // Pastikan selama jalan ke bawah, dia selalu paling atas di hierarki
            transform.SetAsLastSibling();

            rectTransform.localPosition += new Vector3(0, -kecepatanKeluar * Time.deltaTime, 0);
            timer += Time.deltaTime;
            yield return null;
        }

        // Munculkan koin & refresh sekali lagi posisinya di depan
        transform.SetAsLastSibling();
        NPCCoinHandler coinHandler = GetComponent<NPCCoinHandler>();
        if (coinHandler != null)
        {
            coinHandler.TampilkanKoin(reward);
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