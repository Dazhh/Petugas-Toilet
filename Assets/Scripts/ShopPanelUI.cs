using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ShopPanelUI : MonoBehaviour
{
    [Header("UI RectTransform")]
    [SerializeField] private RectTransform shopPanelRect;

    [Header("Posisi Panel (X, Y)")]
    [SerializeField] private Vector2 peekPosition = new Vector2(0, -450f);   // Posisi Mengintip (Bawah)
    [SerializeField] private Vector2 shownPosition = new Vector2(0, 0f);     // Posisi Buka Penuh (Tengah)
    [SerializeField] private float slideDuration = 0.3f;                     // Durasi Animasi (Detik)

    [Header("Harga Item")]
    public int hargaPompa = 30;
    public int hargaPel = 50;

    [Header("Item Buttons")]
    public Button buyPompaButton;
    public Button buyPelButton;

    [Header("Toggle Button (Buka & Tutup)")]
    public Button toggleShopButton; // 1 Tombol ini untuk BUKA dan TUTUP

    private Coroutine slideCoroutine;
    private bool isOpen = false;

    private void Start()
    {
        if (shopPanelRect == null) shopPanelRect = GetComponent<RectTransform>();

        // Posisi awal panel mengintip di bawah
        if (shopPanelRect != null)
        {
            shopPanelRect.anchoredPosition = peekPosition;
        }

        // Event Listener Tombol Item
        if (buyPompaButton != null) buyPompaButton.onClick.AddListener(OnBuyPompaClicked);
        if (buyPelButton != null) buyPelButton.onClick.AddListener(OnBuyPelClicked);
        
        // Event Listener 1 Tombol Toggle
        if (toggleShopButton != null) toggleShopButton.onClick.AddListener(ToggleShop);
    }

    // --- FUNGSI TOGGLE (1 TOMBOL DUA FUNGSI) ---
    public void ToggleShop()
    {
        isOpen = !isOpen; // Balikkan status (jika buka jadi tutup, jika tutup jadi buka)

        if (isOpen)
        {
            StartSlide(shownPosition);
        }
        else
        {
            StartSlide(peekPosition);
        }
    }

    // Fungsi Pembuka / Penutup opsional jika ingin dipanggil terpisah
    public void OpenShop()
    {
        isOpen = true;
        StartSlide(shownPosition);
    }

    public void CloseShop()
    {
        isOpen = false;
        StartSlide(peekPosition);
    }

    private void StartSlide(Vector2 targetPos)
    {
        if (slideCoroutine != null) StopCoroutine(slideCoroutine);
        slideCoroutine = StartCoroutine(AnimateSlideRoutine(targetPos));
    }

    private IEnumerator AnimateSlideRoutine(Vector2 targetPos)
    {
        Vector2 startPos = shopPanelRect.anchoredPosition;
        float elapsedTime = 0f;

        while (elapsedTime < slideDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / slideDuration;
            
            t = Mathf.SmoothStep(0f, 1f, t);

            shopPanelRect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            yield return null;
        }

        shopPanelRect.anchoredPosition = targetPos;
    }

    // --- LOGIKA PEMBELIAN ITEM ---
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
    }
}