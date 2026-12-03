using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class NPCCoinHandler : MonoBehaviour, IPointerClickHandler
{
    [Header("UI Reference")]
    public GameObject ikonKoin;

    [Header("Pengaturan Tipe NPC")]
    [SerializeField] private bool isMahasiswa = false; // Centang di Inspector jika NPC ini Mahasiswa

    private int koinDidapat = 0;
    private CanvasGroup canvasGroup;

    private bool bolehMulaiKlik = false; // Pengaman: False saat ngantri, True setelah keluar toilet
    private bool bisaDiambil = false;
    private bool sudahDiambil = false;
    private int clickCountMahasiswa = 0;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        if (ikonKoin != null)
        {
            ikonKoin.SetActive(false);
            PasangClickerPadaKoin();
        }
    }

    private void PasangClickerPadaKoin()
    {
        if (ikonKoin == null) return;

        // Pastikan Image pada koin aktif menangkap raycast
        Image imgKoin = ikonKoin.GetComponent<Image>();
        if (imgKoin != null)
        {
            imgKoin.raycastTarget = true;
        }

        // Pasangkan penangkap klik khusus ke GameObject ikonKoin
        NPCCoinChildClicker clicker = ikonKoin.GetComponent<NPCCoinChildClicker>();
        if (clicker == null)
        {
            clicker = ikonKoin.AddComponent<NPCCoinChildClicker>();
        }
        clicker.mainHandler = this;
    }

    // Fungsi ini dipanggil HANYA KETIKA NPC KELUAR DARI TOILET
    public void TampilkanKoin(int jumlah)
    {
        koinDidapat = jumlah;
        bolehMulaiKlik = true; // BARU BISA DI-TAP SETELAH KELUAR TOILET!

        // AGAR SPRITE NPC BERADA DI LAPISAN PALING ATAS
        transform.SetAsLastSibling();

        // Pastikan CanvasGroup & raycasts aktif penuh
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
        }

        // Pastikan penangkap klik pada koin terkonfigurasi
        PasangClickerPadaKoin();

        if (isMahasiswa)
        {
            bisaDiambil = false;
            if (ikonKoin != null) ikonKoin.SetActive(false);
        }
        else
        {
            bisaDiambil = true;
            if (ikonKoin != null) ikonKoin.SetActive(true);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // JIKA MASIH NGANTRI / BELUM KELUAR TOILET, ABAIKAN KLIK (SUPAYA BISA DI-DRAG)
        if (!bolehMulaiKlik || sudahDiambil) return;

        if (isMahasiswa && !bisaDiambil)
        {
            // Khusus Mahasiswa: Tap pertama dan kedua untuk memunculkan koin
            clickCountMahasiswa++;
            Debug.Log($"[MAHASISWA] Tap ke-{clickCountMahasiswa} (Butuh 2x tap untuk memunculkan koin)");

            if (clickCountMahasiswa >= 2)
            {
                bisaDiambil = true;
                if (ikonKoin != null)
                {
                    ikonKoin.SetActive(true); // Munculkan ikon koin setelah 2x tap
                }
            }
        }
        else if (bisaDiambil)
        {
            // Tap untuk mengambil koin
            AmbilKoin();
        }
    }

    private void AmbilKoin()
    {
        sudahDiambil = true;
        bisaDiambil = false;
        bolehMulaiKlik = false;

        // 1. Tambah uang
        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.AddCoins(koinDidapat);
        }

        // 2. Sembunyikan gambar koin
        if (ikonKoin != null)
        {
            ikonKoin.SetActive(false);
        }

        // 3. Suruh NPC berhenti berjalan
        NPCMovement movement = GetComponent<NPCMovement>();
        if (movement != null)
        {
            movement.HentikanPergerakan();
        }

        // 4. NOTIFIKASI TUTORIAL DAY 2 & DAY 1 (Panggil Step 6 ketika koin di-klik pada Step 5)
        if (Day2IntroController.Instance != null && Day2IntroController.Instance.IsTutorialActive)
        {
            Day2IntroController.Instance.OnCoinCollectedInTutorial();
        }
        else if (Day1IntroController.Instance != null && Day1IntroController.Instance.IsTutorialActive)
        {
            Day1IntroController.Instance.OnCoinCollectedInTutorial();
        }

        // 5. Memudar dan hancur
        StartCoroutine(FadeOutDanHancur());
    }

    private IEnumerator FadeOutDanHancur()
    {
        float kecepatanFade = 2f;

        while (canvasGroup != null && canvasGroup.alpha > 0f)
        {
            // Menggunakan unscaledDeltaTime agar fade out berjalan walau Time.timeScale = 0 (Freeze)
            canvasGroup.alpha -= Time.unscaledDeltaTime * kecepatanFade;
            yield return null;
        }

        Destroy(gameObject);
    }
}

// Sub-class khusus meneruskan event klik dari ikonKoin ke NPCCoinHandler utama
public class NPCCoinChildClicker : MonoBehaviour, IPointerClickHandler
{
    [HideInInspector] public NPCCoinHandler mainHandler;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (mainHandler != null)
        {
            mainHandler.OnPointerClick(eventData);
        }
    }
}