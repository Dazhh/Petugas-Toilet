using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopPanelUI : MonoBehaviour
{
    public static ShopPanelUI Instance;

    [Header("UI RectTransform")]
    [SerializeField] private RectTransform shopPanelRect;

    [Header("Posisi Panel (X, Y)")]
    [SerializeField] private Vector2 peekPosition = new Vector2(0, -450f);
    [SerializeField] private Vector2 shownPosition = new Vector2(0, 0f);
    [SerializeField] private float slideDuration = 0.3f;

    [Header("Harga Item")]
    public int hargaPompa = 30;
    public int hargaPel = 50;

    [Header("Jumlah Item (Stok)")]
    private int jumlahPompa = 0;
    private int jumlahPel = 0;

    [Header("UI Text Indikator Item")]
    [SerializeField] private TextMeshProUGUI pompaCountText;
    [SerializeField] private TextMeshProUGUI pelCountText;

    [Header("Item Buttons")]
    public Button buyPompaButton;
    public Button buyPelButton;

    [Header("Toggle Button (Buka & Tutup)")]
    public Button toggleShopButton;

    private Coroutine slideCoroutine;
    private bool isOpen = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        if (shopPanelRect == null) shopPanelRect = GetComponent<RectTransform>();

        if (shopPanelRect != null)
        {
            shopPanelRect.anchoredPosition = peekPosition;
        }

        // Set tampilan UI awal secara benar
        UpdateItemUI();

        // Event Listener Tombol
        if (buyPompaButton != null) buyPompaButton.onClick.AddListener(OnBuyPompaClicked);
        if (buyPelButton != null) buyPelButton.onClick.AddListener(OnBuyPelClicked);
        if (toggleShopButton != null) toggleShopButton.onClick.AddListener(ToggleShop);
    }

    // --- FIX 1: UPDATE TEKS INDIKATOR AGAR TEKS ALAS TIDAK HILANG ---
    private void UpdateItemUI()
    {
        if (pompaCountText != null) pompaCountText.text = $"Pompa: {jumlahPompa}";
        if (pelCountText != null) pelCountText.text = $"Pel: {jumlahPel}";
    }

    public bool HasPompa()
    {
        return jumlahPompa > 0;
    }

    public bool UsePompa()
    {
        if (jumlahPompa > 0)
        {
            jumlahPompa--;
            UpdateItemUI();
            return true;
        }
        return false;
    }

    public void ToggleShop()
    {
        isOpen = !isOpen;
        StartSlide(isOpen ? shownPosition : peekPosition);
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
            float t = Mathf.SmoothStep(0f, 1f, elapsedTime / slideDuration);
            shopPanelRect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            yield return null;
        }

        shopPanelRect.anchoredPosition = targetPos;
    }

    // --- FIX 2: LOGIKA PEMBELIAN POMPA ---
    public void OnBuyPompaClicked()
    {
        if (CoinManager.Instance == null)
        {
            Debug.LogError("[SHOP] CoinManager Instance tidak ditemukan di Scene!");
            return;
        }

        // Cek apakah koin cukup via DeductCoins
        bool sukses = CoinManager.Instance.DeductCoins(hargaPompa);
        if (sukses)
        {
            jumlahPompa++;
            UpdateItemUI(); // Mengubah text jadi "Pompa: 1", "Pompa: 2", dst.
            Debug.Log($"[SHOP] Berhasil beli Pompa! Koin berkurang {hargaPompa}. Stok Pompa: {jumlahPompa}");
        }
        else
        {
            Debug.LogWarning($"[SHOP] Koin tidak cukup! Punya: {CoinManager.Instance.GetCurrentCoins()}, Butuh: {hargaPompa}");
        }
    }

    public void OnBuyPelClicked()
    {
        if (CoinManager.Instance == null)
        {
            Debug.LogError("[SHOP] CoinManager Instance tidak ditemukan di Scene!");
            return;
        }

        bool sukses = CoinManager.Instance.DeductCoins(hargaPel);
        if (sukses)
        {
            jumlahPel++;
            UpdateItemUI();
            Debug.Log($"[SHOP] Berhasil beli Pel! Stok Pel: {jumlahPel}");
        }
        else
        {
            Debug.LogWarning($"[SHOP] Koin tidak cukup! Punya: {CoinManager.Instance.GetCurrentCoins()}, Butuh: {hargaPel}");
        }
    }
}