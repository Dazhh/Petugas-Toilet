using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class ShopItemData
{
    public string itemName;
    public int price;
    public Sprite itemIcon;
    public Color itemColor = Color.white;
    
    [Header("Sprite / Gambar untuk Indikator Harga (Opsional)")]
    public Sprite priceImageSprite;
}

public class ShopPanelUI : MonoBehaviour
{
    public static ShopPanelUI Instance { get; private set; }

    [Header("Pengaturan Fitur Day 1")]
    [Tooltip("Matikan centang ini di Day 1 agar tombol HUD Pompa disembunyikan dan fitur pompa dimatikan.")]
    [SerializeField] private bool enablePompaFeature = false;

    [Header("UI RectTransform Panel Shop")]
    [SerializeField] private RectTransform shopPanelRect;

    [Header("Posisi Panel Shop (Y)")]
    [SerializeField] private Vector2 peekPosition = new Vector2(0, -250f);
    [SerializeField] private Vector2 shownPosition = new Vector2(0, 250f);

    [Header("Pengaturan Panning Layar GameArea (Main)")]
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

    [Header("Referensi UI Slot Item 1 & 2 di Shop")]
    [SerializeField] private Image item1Image;
    [SerializeField] private Image item1PriceImage;
    [SerializeField] private Image item2Image;
    [SerializeField] private Image item2PriceImage;

    [Header("Data Kategori Shop Items")]
    [SerializeField] private ShopItemData[] toolsItems;
    [SerializeField] private ShopItemData[] toiletItems;
    [SerializeField] private ShopItemData[] fasilitasItems;

    [Header("Harga Item (Default)")]
    public int hargaPompa = 30;
    public int hargaPel = 50;

    [Header("Tombol Pembelian Item")]
    [SerializeField] private Button buyPompaButton;
    [SerializeField] private Button buyPelButton;

    [Header("UI Text Indikator Stok Item (Di Dalam Shop)")]
    [SerializeField] private TextMeshProUGUI pompaCountText;
    [SerializeField] private TextMeshProUGUI pelCountText;

    [Header("UI Tombol & Stok HUD (Pojok Kiri Bawah)")]
    public GameObject pompaHudObject;
    public GameObject pelHudObject;
    [SerializeField] private TextMeshProUGUI hudPompaCountText;
    [SerializeField] private TextMeshProUGUI hudPelCountText;

    [Header("Visual Tombol HUD Saat Dipilih")]
    [Range(0.1f, 1f)]
    [SerializeField] private float fadedAlphaMultiplier = 0.5f;
    [Range(0.1f, 1f)]
    [SerializeField] private float fadedTintMultiplier = 0.85f;

    [Header("Stok / Jumlah Item Saat Ini")]
    [SerializeField] private int jumlahPompa = 0;
    [SerializeField] private int jumlahPel = 0;

    private Coroutine transitionCoroutine;
    private bool isOpen = false;

    private bool isPompaSelected = false;
    private bool isPelSelected = false;

    private Dictionary<Graphic, Color> pompaOriginalColors = new Dictionary<Graphic, Color>();
    private Dictionary<Graphic, Color> pelOriginalColors = new Dictionary<Graphic, Color>();

    public bool IsPompaEnabled => enablePompaFeature;
    public Button BuyPompaButton => buyPompaButton;
    public Button BuyPelButton => buyPelButton;
    public GameObject HudPompaCountObject => hudPompaCountText != null ? hudPompaCountText.gameObject : null;
    public GameObject HudPelCountObject => hudPelCountText != null ? hudPelCountText.gameObject : null;

    public bool IsPompaSelected => enablePompaFeature && isPompaSelected;
    public bool IsPelSelected => isPelSelected;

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

            AttachToMainArea(pompaHudObject);
            AttachToMainArea(pelHudObject);
            if (hudPompaCountText != null) AttachToMainArea(hudPompaCountText.gameObject);
            if (hudPelCountText != null) AttachToMainArea(hudPelCountText.gameObject);
        }

        if (pompaHudObject != null)
        {
            pompaHudObject.SetActive(enablePompaFeature);
            if (enablePompaFeature)
            {
                CacheHudOriginalColors(pompaHudObject, pompaOriginalColors);
                SetupHudButton(pompaHudObject, OnPompaHudClicked);
            }
        }

        if (hudPompaCountText != null)
        {
            hudPompaCountText.gameObject.SetActive(enablePompaFeature);
        }

        if (buyPompaButton != null)
        {
            buyPompaButton.interactable = enablePompaFeature;
        }

        if (pelHudObject != null)
        {
            pelHudObject.SetActive(true);
            CacheHudOriginalColors(pelHudObject, pelOriginalColors);
            SetupHudButton(pelHudObject, OnPelHudClicked);
        }

        if (hudPelCountText != null)
        {
            hudPelCountText.gameObject.SetActive(true);
            hudPelCountText.raycastTarget = false;
        }

        if (shopToggleButton != null)
        {
            shopToggleButton.onClick.RemoveAllListeners();
            shopToggleButton.onClick.AddListener(ToggleShop);
        }

        if (tabToolsBtn != null) tabToolsBtn.onClick.AddListener(() => OnCategoryClicked("Tools"));
        if (tabToiletBtn != null) tabToiletBtn.onClick.AddListener(() => OnCategoryClicked("Toilet"));
        if (tabFasilitasBtn != null) tabFasilitasBtn.onClick.AddListener(() => OnCategoryClicked("Fasilitas"));

        if (buyPompaButton != null) buyPompaButton.onClick.AddListener(OnBuyPompaClicked);
        if (buyPelButton != null) buyPelButton.onClick.AddListener(OnBuyPelClicked);

        UpdateItemUI();
        OnCategoryClicked("Tools");
    }

    private void SetupHudButton(GameObject hudObj, UnityEngine.Events.UnityAction onClickAction)
    {
        if (hudObj == null) return;

        foreach (Graphic g in hudObj.GetComponentsInChildren<Graphic>(true))
        {
            if (g != null) g.raycastTarget = true;
        }

        Button btn = hudObj.GetComponent<Button>();
        if (btn == null)
        {
            btn = hudObj.AddComponent<Button>();
        }

        if (btn.targetGraphic == null)
        {
            btn.targetGraphic = hudObj.GetComponentInChildren<Graphic>(true);
        }

        btn.transition = Selectable.Transition.None;
        btn.onClick.RemoveListener(onClickAction);
        btn.onClick.AddListener(onClickAction);
    }

    private void CacheHudOriginalColors(GameObject hudObj, Dictionary<Graphic, Color> colorCache)
    {
        if (hudObj == null) return;
        colorCache.Clear();

        foreach (Graphic g in hudObj.GetComponentsInChildren<Graphic>(true))
        {
            if (g == null) continue;
            if (hudPompaCountText != null && g.gameObject == hudPompaCountText.gameObject) continue;
            if (hudPelCountText != null && g.gameObject == hudPelCountText.gameObject) continue;

            colorCache[g] = g.color;
        }
    }

    private void SetHudFaded(Dictionary<Graphic, Color> colorCache, bool faded)
    {
        foreach (var kvp in colorCache)
        {
            Graphic g = kvp.Key;
            if (g == null) continue;

            Color orig = kvp.Value;
            if (faded)
            {
                g.color = new Color(
                    orig.r * fadedTintMultiplier,
                    orig.g * fadedTintMultiplier,
                    orig.b * fadedTintMultiplier,
                    orig.a * fadedAlphaMultiplier
                );
            }
            else
            {
                g.color = orig;
            }
        }
    }

    public void OnPompaHudClicked()
    {
        if (!enablePompaFeature) return;

        if (jumlahPompa <= 0)
        {
            Debug.LogWarning("[HUD] Stok Pompa kosong!");
            return;
        }

        isPompaSelected = !isPompaSelected;
        SetHudFaded(pompaOriginalColors, isPompaSelected);

        if (isPompaSelected && isPelSelected)
        {
            isPelSelected = false;
            SetHudFaded(pelOriginalColors, false);
        }
    }

    public void OnPelHudClicked()
    {
        if (jumlahPel <= 0)
        {
            Debug.LogWarning("[HUD] Stok Kain Pel kosong!");
            return;
        }

        if (Day1IntroController.Instance != null &&
            Day1IntroController.Instance.IsTutorialActive &&
            Day1IntroController.Instance.CurrentTutorialStep == 16)
        {
            isPelSelected = true;
            isPompaSelected = false;
            SetHudFaded(pelOriginalColors, true);
            SetHudFaded(pompaOriginalColors, false);

            Day1IntroController.Instance.OnPelHudClickedInTutorial();
            return;
        }

        isPelSelected = !isPelSelected;
        SetHudFaded(pelOriginalColors, isPelSelected);

        if (isPelSelected && isPompaSelected)
        {
            isPompaSelected = false;
            SetHudFaded(pompaOriginalColors, false);
        }
    }

    public void DeselectAllTools()
    {
        isPompaSelected = false;
        isPelSelected = false;
        SetHudFaded(pompaOriginalColors, false);
        SetHudFaded(pelOriginalColors, false);
    }

    private void AttachToMainArea(GameObject target)
    {
        if (target == null || gameplayArea == null) return;

        if (!target.transform.IsChildOf(gameplayArea))
        {
            target.transform.SetParent(gameplayArea, true);
        }

        Vector3 localPos = target.transform.localPosition;
        localPos.z = 0f;
        target.transform.localPosition = localPos;

        if (target.transform.parent == gameplayArea)
        {
            target.transform.SetAsLastSibling();
        }
    }

    private void Update()
    {
        if (Day1IntroController.Instance != null && Day1IntroController.Instance.IsTutorialActive)
            return;

        if (Input.GetKeyDown(KeyCode.K))
        {
            ToggleShop();
        }
    }

    private void UpdateItemUI()
    {
        if (pompaCountText != null) pompaCountText.text = "Pompa: " + jumlahPompa;
        if (pelCountText != null) pelCountText.text = "Pel: " + jumlahPel;

        if (hudPompaCountText != null) hudPompaCountText.text = jumlahPompa.ToString();
        if (hudPelCountText != null) hudPelCountText.text = jumlahPel.ToString();
    }

    private void OnCategoryClicked(string categoryName)
    {
        Debug.Log("[SHOP] Kategori dipilih: " + categoryName);

        if (categoryName == "Tools")
        {
            UpdateShopDisplay(toolsItems);
        }
        else if (categoryName == "Toilet")
        {
            UpdateShopDisplay(toiletItems);
        }
        else if (categoryName == "Fasilitas")
        {
            UpdateShopDisplay(fasilitasItems);
        }
    }

    private void UpdateShopDisplay(ShopItemData[] items)
    {
        if (items == null || items.Length < 2)
        {
            Debug.LogWarning("Data item pada kategori ini kurang dari 2 atau belum diatur!");
            return;
        }

        if (item1Image != null)
        {
            if (items[0].itemIcon != null) item1Image.sprite = items[0].itemIcon;
            item1Image.color = items[0].itemColor;
        }
        if (item1PriceImage != null)
        {
            if (items[0].priceImageSprite != null)
            {
                item1PriceImage.gameObject.SetActive(true);
                item1PriceImage.sprite = items[0].priceImageSprite;
            }
            else
            {
                item1PriceImage.gameObject.SetActive(false);
            }
        }

        if (item2Image != null)
        {
            if (items[1].itemIcon != null) item2Image.sprite = items[1].itemIcon;
            item2Image.color = items[1].itemColor;
        }
        if (item2PriceImage != null)
        {
            if (items[1].priceImageSprite != null)
            {
                item2PriceImage.gameObject.SetActive(true);
                item2PriceImage.sprite = items[1].priceImageSprite;
            }
            else
            {
                item2PriceImage.gameObject.SetActive(false);
            }
        }
    }

    public void ToggleShop()
    {
        isOpen = !isOpen;

        if (Day1IntroController.Instance != null)
        {
            if (isOpen)
            {
                Day1IntroController.Instance.OnShopOpeningStartedInTutorial();
            }
            else
            {
                Day1IntroController.Instance.OnShopClosingStartedInTutorial();
            }
        }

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
            elapsedTime += Time.unscaledDeltaTime;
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

        if (Day1IntroController.Instance != null)
        {
            if (isOpen)
            {
                Day1IntroController.Instance.OnShopFullyOpenedInTutorial();
            }
            else
            {
                Day1IntroController.Instance.OnShopFullyClosedInTutorial();
            }
        }
    }

    public void OnBuyPompaClicked()
    {
        if (!enablePompaFeature) return;

        if (CoinManager.Instance == null)
        {
            Debug.LogError("[SHOP] CoinManager Instance tidak ditemukan di Scene!");
            return;
        }

        if (CoinManager.Instance.DeductCoins(hargaPompa))
        {
            jumlahPompa++;
            UpdateItemUI();
            Debug.Log("[SHOP] Berhasil beli Pompa! Stok Pompa: " + jumlahPompa);
        }
        else
        {
            Debug.LogWarning("[SHOP] Koin tidak cukup untuk membeli Pompa! Butuh: " + hargaPompa);
        }
    }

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
            Debug.Log("[SHOP] Berhasil beli Kain Pel! Stok Pel: " + jumlahPel);

            if (Day1IntroController.Instance != null)
            {
                Day1IntroController.Instance.OnPelBoughtInTutorial();
            }
        }
        else
        {
            Debug.LogWarning("[SHOP] Koin tidak cukup untuk membeli Kain Pel! Butuh: " + hargaPel);
        }
    }

    public bool HasPel() => jumlahPel > 0;
    public bool HasPompa() => enablePompaFeature && jumlahPompa > 0;

    public void UsePel()
    {
        if (jumlahPel > 0)
        {
            jumlahPel--;
            isPelSelected = false;
            SetHudFaded(pelOriginalColors, false);
            UpdateItemUI();
            Debug.Log("[SHOP] Kain Pel digunakan! Stok tersisa: " + jumlahPel);
        }
    }

    public void UsePompa()
    {
        if (!enablePompaFeature) return;

        if (jumlahPompa > 0)
        {
            jumlahPompa--;
            isPompaSelected = false;
            SetHudFaded(pompaOriginalColors, false);
            UpdateItemUI();
            Debug.Log("[SHOP] Pompa Toilet digunakan! Stok tersisa: " + jumlahPompa);
        }
    }
}