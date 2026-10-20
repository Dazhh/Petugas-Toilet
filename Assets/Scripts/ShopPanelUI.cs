using System.Collections;
using UnityEngine;
using UnityEngine.UI;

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
    [SerializeField] private Vector2 shiftedGameAreaPos = new Vector2(0, 500f); // Disamakan total perpindahannya (+500 Y)

    [Header("Waktu Durasi Animasi (Detik)")]
    [SerializeField] private float slideDuration = 0.35f; // Semakin kecil semakin cepat & responsif

    [Header("Tombol Pemicu Utama")]
    public Button shopToggleButton; 

    [Header("Tombol Kategori Shop")]
    [SerializeField] private Button tabToolsBtn;
    [SerializeField] private Button tabToiletBtn;
    [SerializeField] private Button tabFasilitasBtn;

    [Header("Status Tools (Untuk ToiletDropTarget)")]
    public bool hasPel = false;
    public bool hasPompa = false;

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
            gameplayArea.localScale = Vector3.one; // Memastikan tidak gepeng/zoom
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

        // Jalankan kedua animasi secara serentak dalam satu coroutine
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
            // Gunakan SmoothStep agar awal dan akhir gerakan halus bersamaan
            float t = Mathf.SmoothStep(0f, 1f, elapsedTime / slideDuration);

            // Update posisi Shop Panel
            if (shopPanelRect != null)
            {
                shopPanelRect.anchoredPosition = Vector2.Lerp(startShopPos, targetShopPos, t);
            }

            // Update posisi GameArea persis di frame yang sama
            if (gameplayArea != null)
            {
                gameplayArea.localScale = Vector3.one; // Paksa skala tetap 1:1
                gameplayArea.anchoredPosition = Vector2.Lerp(startGameAreaPos, targetGameAreaPos, t);
            }

            yield return null;
        }

        // Kunci posisi akhir
        if (shopPanelRect != null) shopPanelRect.anchoredPosition = targetShopPos;
        if (gameplayArea != null) gameplayArea.anchoredPosition = targetGameAreaPos;
    }

    public bool HasPel() => hasPel;
    public bool HasPompa() => hasPompa;

    public void UsePel() => Debug.Log("[SHOP] Kain Pel digunakan!");
    public void UsePompa() => Debug.Log("[SHOP] Pompa Toilet digunakan!");
}