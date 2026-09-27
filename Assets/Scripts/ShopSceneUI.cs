using UnityEngine;
using UnityEngine.UI;

public class ShopSceneUI : MonoBehaviour
{
    // === DEKLARASI VARIABEL DI SINI ===
    [Header("Harga Item")]
    public int hargaPompa = 30;
    public int hargaPel = 30;

    [Header("Item Buttons")]
    public Button buyPompaButton;
    public Button buyPelButton;

    private void Start()
    {
        // Hubungkan tombol otomatis saat Start
        if (buyPompaButton != null)
        {
            buyPompaButton.onClick.AddListener(OnBuyPompaClicked);
        }

        if (buyPelButton != null)
        {
            buyPelButton.onClick.AddListener(OnBuyPelClicked);
        }
    }

    public void OnBuyPompaClicked()
    {
        if (CoinManager.Instance != null)
        {
            bool sukses = CoinManager.Instance.DeductCoins(hargaPompa);

            if (sukses)
            {
                Debug.Log($"[SHOP] Sukses beli Pompa Toilet! Koin berkurang {hargaPompa}");
            }
            else
            {
                Debug.LogWarning($"[SHOP] Koin tidak cukup untuk Pompa Toilet! (Butuh {hargaPompa})");
            }
        }
        else
        {
            Debug.LogError("[SHOP] Error: CoinManager.Instance tidak ditemukan di scene!");
        }
    }

    public void OnBuyPelClicked()
    {
        if (CoinManager.Instance != null)
        {
            bool sukses = CoinManager.Instance.DeductCoins(hargaPel);

            if (sukses)
            {
                Debug.Log($"[SHOP] Sukses beli Kain Pel! Koin berkurang {hargaPel}");
            }
            else
            {
                Debug.LogWarning($"[SHOP] Koin tidak cukup untuk Kain Pel! (Butuh {hargaPel})");
            }
        }
        else
        {
            Debug.LogError("[SHOP] Error: CoinManager.Instance tidak ditemukan di scene!");
        }
    }
}