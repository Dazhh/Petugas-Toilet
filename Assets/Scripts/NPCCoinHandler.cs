using UnityEngine;
using UnityEngine.EventSystems;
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
        }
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

        // 4. Memudar dan hancur
        StartCoroutine(FadeOutDanHancur());
    }

    private IEnumerator FadeOutDanHancur()
    {
        float kecepatanFade = 2f;

        while (canvasGroup != null && canvasGroup.alpha > 0f)
        {
            canvasGroup.alpha -= Time.deltaTime * kecepatanFade;
            yield return null;
        }

        Destroy(gameObject);
    }
}