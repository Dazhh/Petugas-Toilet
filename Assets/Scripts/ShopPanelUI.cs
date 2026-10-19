using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ShopPanelUI : MonoBehaviour
{
    public static ShopPanelUI Instance { get; private set; }

    [Header("UI RectTransform Panel Shop")]
    [SerializeField] private RectTransform shopPanelRect;

    [Header("Posisi Panel Shop (Y)")]
    [SerializeField] private Vector2 peekPosition = new Vector2(0, -320f); 
    [SerializeField] private Vector2 shownPosition = new Vector2(0, 350f);    
    [SerializeField] private float slideDuration = 0.35f;

    [Header("Pengaturan Area Gameplay (Gepeng Vertikal)")]
    [SerializeField] private RectTransform gameplayArea; 
    
    // Skala X tetap 1, Hanya Skala Y yang mengecil (membuat efek gepeng/tertekan)
    [SerializeField] private Vector3 normalScale = new Vector3(1f, 1f, 1f);
    [SerializeField] private Vector3 squishedScale = new Vector3(1f, 0.65f, 1f); 

    [SerializeField] private float transitionSpeed = 8f;

    [Header("Tombol Pemicu Utama")]
    public Button shopToggleButton; 

    [Header("Status Tools (Untuk ToiletDropTarget)")]
    public bool hasPel = false;
    public bool hasPompa = false;

    private Coroutine slideCoroutine;
    private Coroutine gameAreaCoroutine;
    private bool isOpen = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        if (shopPanelRect == null) shopPanelRect = GetComponent<RectTransform>();

        if (shopPanelRect != null) shopPanelRect.anchoredPosition = peekPosition;

        if (shopToggleButton != null)
        {
            shopToggleButton.onClick.RemoveAllListeners();
            shopToggleButton.onClick.AddListener(ToggleShop);
        }
    }

    public void ToggleShop()
    {
        isOpen = !isOpen;

        Vector2 targetShopPos = isOpen ? shownPosition : peekPosition;
        Vector3 targetScale = isOpen ? squishedScale : normalScale;

        // 1. Animasikan Slide Panel Shop
        if (slideCoroutine != null) StopCoroutine(slideCoroutine);
        slideCoroutine = StartCoroutine(AnimateSlideRoutine(targetShopPos));

        // 2. Animasikan Efek Gepeng GameArea
        if (gameAreaCoroutine != null) StopCoroutine(gameAreaCoroutine);
        gameAreaCoroutine = StartCoroutine(AnimateGameAreaRoutine(targetScale));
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

    private IEnumerator AnimateGameAreaRoutine(Vector3 targetScale)
    {
        if (gameplayArea == null) yield break;

        while (Vector3.Distance(gameplayArea.localScale, targetScale) > 0.005f)
        {
            gameplayArea.localScale = Vector3.Lerp(gameplayArea.localScale, targetScale, Time.deltaTime * transitionSpeed);
            yield return null;
        }

        gameplayArea.localScale = targetScale;
    }

    public bool HasPel() => hasPel;
    public bool HasPompa() => hasPompa;

    public void UsePel() => Debug.Log("[SHOP] Kain Pel digunakan!");
    public void UsePompa() => Debug.Log("[SHOP] Pompa Toilet digunakan!");
}