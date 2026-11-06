using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Wajib ada untuk TextMeshProUGUI

public class ShopPanelUI : MonoBehaviour
{
    public static ShopPanelUI Instance { get; private set; }

    [Header("UI RectTransform Panel Shop")]
    [SerializeField] private RectTransform shopPanelRect;

    [Header("Posisi Panel Shop (Y)")]
    [SerializeField] private Vector2 peekPosition = new Vector2(0, -250f);
    [SerializeField] private Vector2 shownPosition = new Vector2(0, 250f);

    [Header("Pengaturan Panning Layar GameArea")]
    [SerializeField] private RectTransform gameplayArea;
    [SerializeField] private Vector2 normalGameAreaPos = new Vector2(0, 0f);
    [SerializeField] private Vector2 shiftedGameAreaPos = new Vector2(0, 500f);

    [Header("Waktu Durasi Animasi (Detik)")]
    [SerializeField] private float slideDuration = 0.35f;

    [Header("Tombol Pemicu Utama")]
    public Button shopToggleButton;

    [Header("Tombol Kategori Shop")]
    [SerializeField] private Button tabToolsBtn;
    [SerializeField] private Button tabToiletBtn;
    [SerializeField] private Button tabFasilitasBtn;

    [Header("Harga Item")]
    public int hargaPompa = 30;
    public int hargaPel = 50;

    [Header("Tombol Pembelian Item")]
    [SerializeField] private Button buyPompaButton;
    [SerializeField] private Button buyPelButton;

    [Header("UI Text Indikator Stok Item")]
    [SerializeField] private TextMeshProUGUI pompaCountText; // Contoh format teks di Inspector: "Pompa: 0"
    [SerializeField] private TextMeshProUGUI pelCountText;   // Contoh format teks di Inspector: "Pel: 0"

    [Header("Stok / Jumlah Item Saat Ini")]
    [SerializeField] private int jumlahPompa = 0;
    [SerializeField] private int jumlahPel = 0;

    private Coroutine transitionCoroutine;
    private bool isOpen = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        if (shopPanelRect == null) shopPanelRect = GetComponent<RectTransform>();
        if (shopPanelRect != null) shopPanelRect.anchoredPosition = peekPosition;

        if (gameplayArea != null)
        {
            gameplayArea.localScale = Vector3.one;
            gameplayArea.anchoredPosition = normalGameAreaPos;
        }

        if (shopToggleButton != null)
        {
            shopToggleButton.onClick.RemoveAllListeners();
            shopToggleButton.onClick.AddListener(ToggleShop);
        }

        // Event Listener Tombol Kategori
        if (tabToolsBtn != null) tabToolsBtn.onClick.AddListener(() => OnCategoryClicked("Tools"));
        if (tabToiletBtn != null) tabToiletBtn.onClick.AddListener(() => OnCategoryClicked("Toilet"));
        if (tabFasilitasBtn != null) tabFasilitasBtn.onClick.AddListener(() => OnCategoryClicked("Fasilitas"));

        // Event Listener Tombol Beli Item
        if (buyPompaButton != null) buyPompaButton.onClick.AddListener(OnBuyPompaClicked);
        if (buyPelButton != null) buyPelButton.onClick.AddListener(OnBuyPelClicked);

        // Update tampilan awal teks stok
        UpdateItemUI();
    }

    private void UpdateItemUI()
    {
        if (pompaCountText != null) pompaCountText.text = $"Pompa: {jumlahPompa}";
        if (pelCountText != null) pelCountText.text = $"Pel: {jumlahPel}";
    }

    private void OnCategoryClicked(string categoryName)
    {
        Debug.Log($"[SHOP] Kategori dipilih: {categoryName}");
    }

    public void ToggleShop()
    {
        isOpen = !isOpen;

        Vector2 targetShopPos = isOpen ? shownPosition : peekPosition;
        Vector2 targetGameAreaPos = isOpen ? shiftedGameAreaPos : normalGameAreaPos;

        if (transitionCoroutine != null) StopCoroutine(transitionCoroutine);
        transitionCoroutine = StartCoroutine(AnimateTogetherRoutine(targetShopPos, targetGameAreaPos));
    }

    private IEnumerator AnimateTogetherRoutine(Vector2 targetShopPos, Vector2 targetGameAreaPos)
    {
        Vector2 startShopPos = shopPanelRect.anchoredPosition;
        Vector2 startGameAreaPos = gameplayArea != null ? gameplayArea.anchoredPosition : Vector2.zero;

        float elapsedTime = 0f;

        while (elapsedTime < slideDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsedTime / slideDuration);

            if (shopPanelRect != null)
            {
                shopPanelRect.anchoredPosition = Vector2.Lerp(startShopPos, targetShopPos, t);
            }

            if (gameplayArea != null)
            {
                gameplayArea.localScale = Vector3.one;
                gameplayArea.anchoredPosition = Vector2.Lerp(startGameAreaPos, targetGameAreaPos, t);
            }

            yield return null;
        }

        if (shopPanelRect != null) shopPanelRect.anchoredPosition = targetShopPos;
        if (gameplayArea != null) gameplayArea.anchoredPosition = targetGameAreaPos;
    }

    // --- LOGIKA PEMBELIAN POMPA ---
    public void OnBuyPompaClicked()
    {
        if (CoinManager.Instance == null)
        {
            Debug.LogError("[SHOP] CoinManager Instance tidak ditemukan di Scene!");
            return;
        }

        if (CoinManager.Instance.DeductCoins(hargaPompa))
        {
            jumlahPompa++;
            UpdateItemUI();
            Debug.Log($"[SHOP] Berhasil beli Pompa! Stok Pompa: {jumlahPompa}");
        }
        else
        {
            Debug.LogWarning($"[SHOP] Koin tidak cukup untuk membeli Pompa! Butuh: {hargaPompa}");
        }
    }

    // --- LOGIKA PEMBELIAN PEL ---
    public void OnBuyPelClicked()
    {
        if (CoinManager.Instance == null)
        {
            Debug.LogError("[SHOP] CoinManager Instance tidak ditemukan di Scene!");
            return;
        }

        if (CoinManager.Instance.DeductCoins(hargaPel))
        {
            jumlahPel++;
            UpdateItemUI();
            Debug.Log($"[SHOP] Berhasil beli Kain Pel! Stok Pel: {jumlahPel}");
        }
        else
        {
            Debug.LogWarning($"[SHOP] Koin tidak cukup untuk membeli Kain Pel! Butuh: {hargaPel}");
        }
    }

    // --- INTEGRASI KE TOILET DROP TARGET ---
    public bool HasPel() => jumlahPel > 0;
    public bool HasPompa() => jumlahPompa > 0;

    public void UsePel()
    {
        if (jumlahPel > 0)
        {
            jumlahPel--;
            UpdateItemUI();
            Debug.Log("[SHOP] Kain Pel digunakan! Stok tersisa: " + jumlahPel);
        }
    }

    public void UsePompa()
    {
        if (jumlahPompa > 0)
        {
            jumlahPompa--;
            UpdateItemUI();
            Debug.Log("[SHOP] Pompa Toilet digunakan! Stok tersisa: " + jumlahPompa);
        }
    }
}