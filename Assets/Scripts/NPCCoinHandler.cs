using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; // Wajib untuk mendeteksi klik
using System.Collections;

// Tambahkan IPointerClickHandler agar NPC bisa mendeteksi klik
public class NPCCoinHandler : MonoBehaviour, IPointerClickHandler
{
    [Header("UI Reference")]
    public GameObject ikonKoin; // Sekarang cukup pakai GameObject/Image biasa, bukan Button

    private int koinDidapat = 0;
    private CanvasGroup canvasGroup;
    private bool bisaDiambil = false; // Penanda apakah koin sudah siap
    private bool sudahDiambil = false;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        
        if (ikonKoin != null)
        {
            ikonKoin.SetActive(false); // Sembunyikan koin di awal
        }
    }

    // Dipanggil oleh NPCMovement saat NPC sudah selesai berjalan ke kanan
    public void TampilkanKoin(int jumlah)
    {
        koinDidapat = jumlah;
        bisaDiambil = true; // Mengizinkan pemain untuk tap NPC ini
        
        if (ikonKoin != null)
        {
            ikonKoin.SetActive(true); // Munculkan gambar koin
        }
    }

    // Fungsi bawaan EventSystems: Dipanggil otomatis saat objek UI ini di-tap/klik
    public void OnPointerClick(PointerEventData eventData)
    {
        // Hanya proses tap jika NPC memang sudah ngeluarin koin
        if (bisaDiambil && !sudahDiambil)
        {
            AmbilKoin();
        }
    }

    private void AmbilKoin()
    {
        sudahDiambil = true;
        bisaDiambil = false; // Kunci agar tidak bisa di-tap berulang kali

        // Tambah uang melalui CoinManager
        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.AddCoins(koinDidapat);
        }

        // Sembunyikan ikon koin setelah diambil
        if (ikonKoin != null)
        {
            ikonKoin.SetActive(false);
        }

        // Mulai memudarkan warna NPC perlahan
        StartCoroutine(FadeOutDanHancur());
    }

    private IEnumerator FadeOutDanHancur()
    {
        float kecepatanFade = 2f; // Semakin besar angka ini, semakin cepat hilangnya

        // Kurangi perlahan alpha (transparansi) sampai 0
        while (canvasGroup != null && canvasGroup.alpha > 0f)
        {
            canvasGroup.alpha -= Time.deltaTime * kecepatanFade;
            yield return null; 
        }

        // Setelah benar-benar tak terlihat, hancurkan NPC
        Destroy(gameObject);
    }
}