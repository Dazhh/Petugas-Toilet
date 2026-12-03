using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Day2IntroController : MonoBehaviour
{
    public static Day2IntroController Instance;

    [Header("Day 2 Intro References")]
    [SerializeField] private GameObject day1Panel;
    [SerializeField] private CanvasGroup day1CanvasGroup;
    [SerializeField] private float displayDuration = 3f;
    [SerializeField] private float fadeDuration = 0.5f;

    [Header("Tutorial Text References (Sesuai Hierarchy)")]
    [SerializeField] private GameObject textindikator;
    [SerializeField] private GameObject textdragndrop;
    [SerializeField] private GameObject textwaktu;
    [SerializeField] private GameObject textkeluartoilet;
    [SerializeField] private GameObject textkoin;
    [SerializeField] private GameObject textdayprogress;
    [SerializeField] private GameObject texttersumbat;
    [SerializeField] private GameObject textshop;
    [SerializeField] private GameObject textbelipompa;
    [SerializeField] private GameObject texttutupshop;
    [SerializeField] private GameObject textstep15;
    [SerializeField] private GameObject textstep16;
    [SerializeField] private GameObject textstep17;
    [SerializeField] private GameObject textstep18;

    [Header("Manual Highlight Frames (Sesuai Hierarchy)")]
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject highlightFrame;
    [SerializeField] private GameObject highlightNPC;
    [SerializeField] private GameObject highlightToilet;
    [SerializeField] private GameObject guideLine;
    [SerializeField] private GameObject highlightToiletbar;
    [SerializeField] private GameObject highlightKeluarToilet;
    [SerializeField] private GameObject highlightUIKoin;
    [SerializeField] private GameObject highlightDayProgress;
    [SerializeField] private GameObject highlightShop;
    [SerializeField] private GameObject highlightPompa;
    [SerializeField] private GameObject highlightCloseShop;
    [SerializeField] private GameObject highlightToolsHUD;
    [SerializeField] private GameObject shopButtonUI;
    [SerializeField] private GameObject pelItemUI;
    [SerializeField] private GameObject buyPelButtonUI;
    [SerializeField] private GameObject pompaHudUI;
    [SerializeField] private GameObject pelHudUI;
    [SerializeField] private GameObject CoinText;
    [SerializeField] private GameObject firstToiletUI;
    [SerializeField] private GameObject dayProgressBarUI;

    [Header("Settings & Tuning Text Step 10 - 18")]
    [SerializeField] private float delayBeforeShow = 0.2f;
    [Tooltip("Jeda waktu (detik) sebelum memunculkan NPC kedua setelah Step 6/7 selesai.")]
    [SerializeField] private float delaySpawnSecondNPC = 5f;
    [Tooltip("Batas maksimal jarak geser (piksel) yang masih dianggap sebagai klik/tap murni.")]
    [SerializeField] private float maxClickDragThreshold = 30f;
    [Tooltip("Jarak tinggi celah teks (piksel UI) di atas bingkai highlight toilet.")]
    [SerializeField] private float textGapAboveHighlight = 20f;
    [Tooltip("Durasi teks Step 18 muncul sebelum otomatis hilang dan masuk ke gameplay normal.")]
    [SerializeField] private float step18TextDuration = 1.0f;
    [Tooltip("Jumlah tap-tap pada toilet yang rusak menggunakan pompa.")]
    [SerializeField] private int requiredPompaTaps = 5;

    private const int SORT_PANEL = 90;
    private const int SORT_HIGHLIGHT = 95;
    private const int SORT_TARGET = 105;
    private const int SORT_TARGET_TOP = 106;
    private const int SORT_GUIDE_LINE = 108;
    private const int SORT_TEXT = 110;

    private Vector2 pointerDownPosition;
    private bool hasPointerDown = false;
    private bool isTutorialActive = false;
    private int tutorialStep = 0;

    private bool hasTriggeredToiletTimerTutorial = false;
    private bool hasTriggeredCoinTutorial = false;
    private bool hasTriggeredDayProgressTutorial = false;
    private bool isWaitingForSecondNPC = false;

    private bool isTrialAfterStep8 = false;
    private bool isWaitingForStep10NPC = false;
    private bool hasTriggeredStep10Tutorial = false;
    private bool isWaitingForShopOpen = false;
    private bool isWaitingForShopClose = false;
    private GameObject lastUsedToilet;

    private GameObject currentNPC;
    private GameObject currentPatienceBar;
    private GameObject pompaCountHudUI;
    private GameObject pelCountHudUI;
    private int currentPompaTapCount = 0;

    private struct ElevatedCanvasData
    {
        public Canvas canvas;
        public int oldOrder;
        public bool overrideWasOn;
        public GraphicRaycaster raycaster;
        public GameObject ownerObject;
    }

    private struct SavedHighlightTransform
    {
        public RectTransform rect;
        public Vector2 anchoredPosition;
        public Vector2 sizeDelta;
        public Vector3 localScale;
    }

    private struct SavedHighlightVisual
    {
        public Image image;
        public Sprite originalSprite;
        public Image.Type originalType;
        public bool originalPreserveAspect;
    }

    private List<ElevatedCanvasData> elevatedCanvases = new List<ElevatedCanvasData>();
    private List<GraphicRaycaster> spawnedRaycasters = new List<GraphicRaycaster>();
    private List<Canvas> spawnedCanvases = new List<Canvas>();
    private List<SavedHighlightTransform> savedHighlightTransforms = new List<SavedHighlightTransform>();
    private List<SavedHighlightVisual> savedHighlightVisuals = new List<SavedHighlightVisual>();

    public bool IsTutorialActive => isTutorialActive;
    public int CurrentTutorialStep => tutorialStep;
    public bool IsTrialAfterStep8 => isTrialAfterStep8;
    public bool CanDragNPC => !isTutorialActive || tutorialStep == 3;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        ResolveHudReferences();
        EnsureToolsHudVisible();
    }

    private void Start()
    {
        ResetAllElements();
        if (tutorialPanel != null) tutorialPanel.SetActive(false);

        if (ShopPanelUI.Instance != null)
        {
            if (shopButtonUI == null && ShopPanelUI.Instance.shopToggleButton != null)
            {
                shopButtonUI = ShopPanelUI.Instance.shopToggleButton.gameObject;
            }
            if (buyPelButtonUI == null && ShopPanelUI.Instance.BuyPompaButton != null)
            {
                buyPelButtonUI = ShopPanelUI.Instance.BuyPompaButton.gameObject;
            }
            if (pelItemUI == null)
            {
                pelItemUI = FindPompaItemCard();
            }
        }

        ResolveHudReferences();
        ConfigureToolsForDay2();
        EnsureToolsHudVisible();

        SetShopButtonInteractable(false);

        StartCoroutine(PlayDay2Intro());
    }

    private void ConfigureToolsForDay2()
    {
        if (ShopPanelUI.Instance != null)
        {
            FieldInfo enablePompaField = typeof(ShopPanelUI).GetField(
                "enablePompaFeature",
                BindingFlags.NonPublic | BindingFlags.Instance
            );
            if (enablePompaField != null)
            {
                enablePompaField.SetValue(ShopPanelUI.Instance, true);
            }
        }

        ConfigureSingleToolButton(pompaHudUI, pompaCountHudUI);
        ConfigureSingleToolButton(pelHudUI, pelCountHudUI);

        if (pelItemUI != null)
        {
            pelItemUI.SetActive(true);
        }

        if (buyPelButtonUI != null)
        {
            buyPelButtonUI.SetActive(true);
            Button buyBtn = buyPelButtonUI.GetComponent<Button>();
            if (buyBtn != null)
            {
                buyBtn.enabled = true;
                buyBtn.interactable = true;
            }
        }
    }

    private void ConfigureSingleToolButton(GameObject toolObj, GameObject countObj)
    {
        if (toolObj != null)
        {
            toolObj.SetActive(true);

            CanvasGroup cg = toolObj.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 1f;
                cg.interactable = true;
                cg.blocksRaycasts = true;
            }

            Button btn = toolObj.GetComponent<Button>();
            if (btn != null)
            {
                btn.enabled = true;
                btn.interactable = true;
            }

            foreach (Graphic g in toolObj.GetComponentsInChildren<Graphic>(true))
            {
                if (g == null) continue;
                bool isText = g is Text || g.GetType().Name.Contains("TextMeshPro");
                g.raycastTarget = !isText;
            }
        }

        if (countObj != null)
        {
            countObj.SetActive(true);
            foreach (Graphic g in countObj.GetComponentsInChildren<Graphic>(true))
            {
                if (g != null) g.raycastTarget = false;
            }
        }
    }

    private void SetShopButtonInteractable(bool canClick)
    {
        if (shopButtonUI != null)
        {
            Button btn = shopButtonUI.GetComponent<Button>();
            if (btn != null)
            {
                btn.enabled = canClick;
                btn.interactable = true;
            }
        }

        if (ShopPanelUI.Instance != null && ShopPanelUI.Instance.shopToggleButton != null)
        {
            ShopPanelUI.Instance.shopToggleButton.enabled = canClick;
            ShopPanelUI.Instance.shopToggleButton.interactable = true;
        }
    }

    private void ResolveHudReferences()
    {
        if (ShopPanelUI.Instance != null)
        {
            if (pompaHudUI == null && ShopPanelUI.Instance.pompaHudObject != null)
            {
                pompaHudUI = ShopPanelUI.Instance.pompaHudObject;
            }
            if (pelHudUI == null && ShopPanelUI.Instance.pelHudObject != null)
            {
                pelHudUI = ShopPanelUI.Instance.pelHudObject;
            }
            if (pompaCountHudUI == null && ShopPanelUI.Instance.HudPompaCountObject != null)
            {
                pompaCountHudUI = ShopPanelUI.Instance.HudPompaCountObject;
            }
            if (pelCountHudUI == null && ShopPanelUI.Instance.HudPelCountObject != null)
            {
                pelCountHudUI = ShopPanelUI.Instance.HudPelCountObject;
            }
        }

        if (pompaHudUI == null) pompaHudUI = GameObject.Find("PompaHUD");
        if (pelHudUI == null) pelHudUI = GameObject.Find("PelHUD");
        if (pompaCountHudUI == null) pompaCountHudUI = GameObject.Find("PompaHUDCountText");
        if (pelCountHudUI == null) pelCountHudUI = GameObject.Find("PelHUDCountText");

        NormalizeZPosition(pompaHudUI);
        NormalizeZPosition(pelHudUI);
        NormalizeZPosition(pompaCountHudUI);
        NormalizeZPosition(pelCountHudUI);
    }

    private void NormalizeZPosition(GameObject target)
    {
        if (target == null) return;

        Vector3 localPos = target.transform.localPosition;
        if (!Mathf.Approximately(localPos.z, 0f))
        {
            localPos.z = 0f;
            target.transform.localPosition = localPos;
        }
    }

    private void EnsureToolsHudVisible()
    {
        ConfigureSingleToolButton(pompaHudUI, pompaCountHudUI);
        ConfigureSingleToolButton(pelHudUI, pelCountHudUI);
        NormalizeZPosition(pompaHudUI);
        NormalizeZPosition(pelHudUI);
        NormalizeZPosition(pompaCountHudUI);
        NormalizeZPosition(pelCountHudUI);
    }

    private void SaveHighlightTransformOnce(RectTransform rect)
    {
        if (rect == null) return;
        for (int i = 0; i < savedHighlightTransforms.Count; i++)
        {
            if (savedHighlightTransforms[i].rect == rect) return;
        }

        savedHighlightTransforms.Add(new SavedHighlightTransform
        {
            rect = rect,
            anchoredPosition = rect.anchoredPosition,
            sizeDelta = rect.sizeDelta,
            localScale = rect.localScale
        });
    }

    private void SaveHighlightVisualOnce(Image img)
    {
        if (img == null) return;
        for (int i = 0; i < savedHighlightVisuals.Count; i++)
        {
            if (savedHighlightVisuals[i].image == img) return;
        }

        savedHighlightVisuals.Add(new SavedHighlightVisual
        {
            image = img,
            originalSprite = img.sprite,
            originalType = img.type,
            originalPreserveAspect = img.preserveAspect
        });
    }

    private void RestoreSavedHighlightTransforms()
    {
        for (int i = 0; i < savedHighlightTransforms.Count; i++)
        {
            var item = savedHighlightTransforms[i];
            if (item.rect != null)
            {
                item.rect.anchoredPosition = item.anchoredPosition;
                item.rect.sizeDelta = item.sizeDelta;
                item.rect.localScale = item.localScale;
            }
        }

        for (int i = 0; i < savedHighlightVisuals.Count; i++)
        {
            var vis = savedHighlightVisuals[i];
            if (vis.image != null)
            {
                vis.image.sprite = vis.originalSprite;
                vis.image.type = vis.originalType;
                vis.image.preserveAspect = vis.originalPreserveAspect;
            }
        }
    }

    private void AlignHighlightToTarget(
        GameObject highlightObj,
        GameObject primaryTarget,
        GameObject secondaryTarget = null,
        float padX = 20f,
        float padY = 14f,
        bool resizeFrame = true,
        bool excludeInstructionText = false,
        bool matchTargetSpriteShape = false)
    {
        if (highlightObj == null || primaryTarget == null) return;

        Canvas.ForceUpdateCanvases();

        RectTransform highlightRect = highlightObj.GetComponent<RectTransform>();
        if (highlightRect == null)
        {
            highlightObj.transform.position = primaryTarget.transform.position;
            return;
        }

        SaveHighlightTransformOnce(highlightRect);

        Transform parentSpace = highlightRect.parent != null ? highlightRect.parent : highlightRect;
        Bounds combinedBounds;
        bool hasBounds = TryGetWorldBounds(primaryTarget, excludeInstructionText, out combinedBounds);

        if (secondaryTarget != null && TryGetWorldBounds(secondaryTarget, excludeInstructionText, out Bounds secondBounds))
        {
            if (hasBounds) combinedBounds.Encapsulate(secondBounds);
            else
            {
                combinedBounds = secondBounds;
                hasBounds = true;
            }
        }

        if (!hasBounds)
        {
            highlightRect.position = primaryTarget.transform.position;
            return;
        }

        Vector3 minLocal = parentSpace.InverseTransformPoint(combinedBounds.min);
        Vector3 maxLocal = parentSpace.InverseTransformPoint(combinedBounds.max);
        Vector3 centerLocal = (minLocal + maxLocal) * 0.5f;

        Vector3 worldCenter = parentSpace.TransformPoint(centerLocal);
        worldCenter.z = highlightRect.position.z;
        highlightRect.position = worldCenter;

        if (matchTargetSpriteShape)
        {
            Image targetImg = primaryTarget.GetComponentInChildren<Image>(true);
            Image[] hlImages = highlightObj.GetComponentsInChildren<Image>(true);

            if (targetImg != null && targetImg.sprite != null)
            {
                foreach (Image hImg in hlImages)
                {
                    if (hImg == null) continue;
                    SaveHighlightVisualOnce(hImg);
                    hImg.sprite = targetImg.sprite;
                    hImg.type = Image.Type.Simple;
                    hImg.preserveAspect = true;
                }
            }

            float w = Mathf.Abs(maxLocal.x - minLocal.x);
            float h = Mathf.Abs(maxLocal.y - minLocal.y);
            float diameter = Mathf.Max(w, h);
            if (diameter > 1f)
            {
                highlightRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, diameter);
                highlightRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, diameter);
            }
        }
        else if (resizeFrame)
        {
            float width = Mathf.Abs(maxLocal.x - minLocal.x) + padX;
            float height = Mathf.Abs(maxLocal.y - minLocal.y) + padY;

            if (width > 1f && height > 1f)
            {
                highlightRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
                highlightRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
            }
        }

        NormalizeZPosition(highlightObj);
    }

    private void ShowCircularPompaHighlight()
    {
        if (highlightFrame != null && highlightFrame != highlightToolsHUD)
        {
            highlightFrame.SetActive(false);
        }
        if (highlightPompa != null && highlightPompa != highlightToolsHUD)
        {
            highlightPompa.SetActive(false);
        }

        GameObject hudHighlight = highlightToolsHUD != null ? highlightToolsHUD : highlightFrame;
        if (hudHighlight != null)
        {
            hudHighlight.SetActive(true);
            if (pompaHudUI != null)
            {
                AlignHighlightToTarget(hudHighlight, pompaHudUI, null, 0f, 0f, false, false, true);
            }
            ElevateObject(hudHighlight, SORT_HIGHLIGHT, false);
        }
    }

    private bool TryGetWorldBounds(GameObject target, bool excludeInstructionText, out Bounds resultBounds)
    {
        resultBounds = new Bounds();
        if (target == null) return false;

        bool initialized = false;
        RectTransform[] rects = target.GetComponentsInChildren<RectTransform>(true);

        foreach (RectTransform rt in rects)
        {
            if (rt == null || !rt.gameObject.activeInHierarchy) continue;

            if (excludeInstructionText)
            {
                string lowerName = rt.gameObject.name.ToLowerInvariant();
                if (lowerName.Contains("instruksi") || lowerName.Contains("instruction") || lowerName.Contains("berjalan"))
                {
                    continue;
                }
            }

            if (rt != target.GetComponent<RectTransform>() &&
                rt.GetComponent<Graphic>() == null &&
                rt.GetComponent<LayoutElement>() == null &&
                rt.rect.width <= 0.01f && rt.rect.height <= 0.01f)
            {
                continue;
            }

            Vector3[] corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            for (int i = 0; i < 4; i++)
            {
                if (!initialized)
                {
                    resultBounds = new Bounds(corners[i], Vector3.zero);
                    initialized = true;
                }
                else
                {
                    resultBounds.Encapsulate(corners[i]);
                }
            }
        }

        if (initialized) return true;

        Renderer[] renderers = target.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in renderers)
        {
            if (r == null || !r.gameObject.activeInHierarchy) continue;
            if (!initialized)
            {
                resultBounds = r.bounds;
                initialized = true;
            }
            else
            {
                resultBounds.Encapsulate(r.bounds);
            }
        }

        return initialized;
    }

    private void Update()
    {
        if (!isTutorialActive) return;

        if (tutorialStep == 12 || tutorialStep == 14)
        {
            if (Input.GetKeyDown(KeyCode.K))
            {
                if (ShopPanelUI.Instance != null)
                {
                    ShopPanelUI.Instance.ToggleShop();
                }
            }
            return;
        }

        if (tutorialStep == 17)
        {
            HandleStep17PompaTapInput();
            return;
        }

        if (tutorialStep == 3 || tutorialStep == 5 || tutorialStep == 13 || tutorialStep == 16 || tutorialStep == 18)
        {
            hasPointerDown = false;
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            pointerDownPosition = Input.mousePosition;
            hasPointerDown = true;
        }

        if (Input.GetMouseButtonUp(0) && hasPointerDown)
        {
            hasPointerDown = false;
            float dragDistance = Vector2.Distance(pointerDownPosition, Input.mousePosition);
            float effectiveThreshold = Mathf.Max(maxClickDragThreshold, 45f);

            if (dragDistance <= effectiveThreshold)
            {
                AdvanceTutorialStep();
            }
        }
    }

    public void OnNPCDroppedToToiletInTutorial(GameObject toiletObj = null)
    {
        if (toiletObj != null)
        {
            lastUsedToilet = toiletObj;
        }

        if (isTutorialActive && tutorialStep == 3)
        {
            ResumeBetweenSteps();
        }
    }

    private void HandleStep17PompaTapInput()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (ShopPanelUI.Instance != null && !ShopPanelUI.Instance.IsPompaSelected) return;
        if (lastUsedToilet == null) return;

        if (IsPointerOverTarget(lastUsedToilet, Input.mousePosition))
        {
            currentPompaTapCount++;
            if (currentPompaTapCount >= Mathf.Max(1, requiredPompaTaps))
            {
                currentPompaTapCount = 0;
                if (ShopPanelUI.Instance != null)
                {
                    ShopPanelUI.Instance.UsePompa();
                }

                ToiletDropTarget toiletDrop = lastUsedToilet.GetComponent<ToiletDropTarget>();
                if (toiletDrop != null)
                {
                    toiletDrop.CleanStall();
                }
                else
                {
                    OnToiletCleanedInTutorial();
                }
            }
        }
    }

    private bool IsPointerOverTarget(GameObject target, Vector2 screenPos)
    {
        if (target == null) return false;

        if (EventSystem.current != null)
        {
            PointerEventData eventData = new PointerEventData(EventSystem.current) { position = screenPos };
            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            foreach (var r in results)
            {
                if (r.gameObject == target || r.gameObject.transform.IsChildOf(target.transform))
                {
                    return true;
                }
            }
        }

        Camera cam = Camera.main;
        if (cam != null)
        {
            Collider2D col2D = target.GetComponentInChildren<Collider2D>();
            if (col2D != null)
            {
                Vector3 worldPt = cam.ScreenToWorldPoint(screenPos);
                worldPt.z = col2D.bounds.center.z;
                if (col2D.OverlapPoint(worldPt)) return true;
            }

            RectTransform rect = target.GetComponent<RectTransform>();
            if (rect != null && RectTransformUtility.RectangleContainsScreenPoint(rect, screenPos, cam))
            {
                return true;
            }
        }

        return false;
    }

    private IEnumerator PlayDay2Intro()
    {
        Time.timeScale = 0f;
        if (day1Panel != null)
        {
            day1Panel.SetActive(true);
            if (day1CanvasGroup != null) day1CanvasGroup.alpha = 1f;
            ElevateObject(day1Panel, SORT_PANEL, false);

            yield return new WaitForSecondsRealtime(displayDuration);

            if (day1CanvasGroup != null)
            {
                float elapsed = 0f;
                while (elapsed < fadeDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    day1CanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
                    yield return null;
                }
            }

            day1Panel.SetActive(false);
            ClearElevatedCanvases();
        }

        Time.timeScale = 1f;

        if (QueueManager.Instance != null)
        {
            QueueManager.Instance.SpawnNPCKhususTutorial();
        }
    }

    public void ShowPatienceBarTutorial(GameObject npcGameObject)
    {
        StartCoroutine(ShowPatienceBarTutorialRoutine(npcGameObject));
    }

    private IEnumerator ShowPatienceBarTutorialRoutine(GameObject npcGameObject)
    {
        yield return new WaitForSeconds(delayBeforeShow);

        if (npcGameObject == null) yield break;

        currentNPC = npcGameObject;
        Transform barTransform = npcGameObject.transform.Find("PatienceBAR");
        if (barTransform != null)
        {
            currentPatienceBar = barTransform.gameObject;
        }

        Time.timeScale = 0f;
        isTutorialActive = true;
        hasPointerDown = false;

        ResetAllElements();
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, SORT_PANEL, false);
        }

        tutorialStep = 1;

        if (currentPatienceBar != null)
        {
            ElevateObject(currentPatienceBar, SORT_TARGET, false);
        }

        if (highlightFrame != null)
        {
            highlightFrame.SetActive(true);
            if (currentPatienceBar != null)
            {
                AlignHighlightToTarget(highlightFrame, currentPatienceBar, null, 18f, 12f, false);
            }
            ElevateObject(highlightFrame, SORT_HIGHLIGHT, false);
        }

        if (textindikator != null)
        {
            textindikator.SetActive(true);
            ElevateObject(textindikator, SORT_TEXT, false);
        }
    }

    private void AdvanceTutorialStep()
    {
        if (tutorialStep == 1)
        {
            tutorialStep = 2;
            ResetAllElements();
            ClearElevatedCanvases();

            if (tutorialPanel != null)
            {
                tutorialPanel.SetActive(true);
                ElevateObject(tutorialPanel, SORT_PANEL, false);
            }

            if (currentNPC != null)
            {
                ElevateObject(currentNPC, SORT_TARGET, false);
            }

            if (highlightNPC != null)
            {
                highlightNPC.SetActive(true);
                if (currentNPC != null)
                {
                    AlignHighlightToTarget(highlightNPC, currentNPC, null, 16f, 16f, true);
                }
                ElevateObject(highlightNPC, SORT_HIGHLIGHT, false);
            }

            if (textdragndrop != null)
            {
                textdragndrop.SetActive(true);
                ElevateObject(textdragndrop, SORT_TEXT, false);
            }
        }
        else if (tutorialStep == 2)
        {
            tutorialStep = 3;
            ResetAllElements();
            ClearElevatedCanvases();

            if (tutorialPanel != null)
            {
                tutorialPanel.SetActive(true);
                ElevateObject(tutorialPanel, SORT_PANEL, false);
            }

            if (currentNPC != null)
            {
                ElevateObject(currentNPC, SORT_TARGET, true);
            }

            if (firstToiletUI != null)
            {
                ElevateObject(firstToiletUI, SORT_TARGET, true);
            }

            if (highlightNPC != null)
            {
                highlightNPC.SetActive(true);
                if (currentNPC != null) AlignHighlightToTarget(highlightNPC, currentNPC, null, 16f, 16f, true);
                ElevateObject(highlightNPC, SORT_HIGHLIGHT, false);
            }

            if (highlightToilet != null)
            {
                highlightToilet.SetActive(true);
                if (firstToiletUI != null) AlignHighlightToTarget(highlightToilet, firstToiletUI, null, 16f, 16f, false);
                ElevateObject(highlightToilet, SORT_HIGHLIGHT, false);
            }

            if (guideLine != null)
            {
                guideLine.SetActive(true);
                ElevateObject(guideLine, SORT_GUIDE_LINE, false);
            }

            if (textdragndrop != null)
            {
                textdragndrop.SetActive(true);
                ElevateObject(textdragndrop, SORT_TEXT, false);
            }
        }
        else if (tutorialStep == 4)
        {
            ResumeBetweenSteps();
        }
        else if (tutorialStep == 6 || tutorialStep == 7)
        {
            StartCoroutine(PrepareStep8Routine());
        }
        else if (tutorialStep == 8)
        {
            ResumeBetweenSteps();
            isTrialAfterStep8 = true;
        }
        else if (tutorialStep == 10)
        {
            tutorialStep = 11;
            ShowStep11PompaTutorial();
        }
        else if (tutorialStep == 11)
        {
            tutorialStep = 12;
            ShowStep12ShopTutorial();
        }
        else if (tutorialStep == 15)
        {
            tutorialStep = 16;
            ShowStep16UsePompaTutorial();
        }
    }

    public void ResumeBetweenSteps()
    {
        ResetAllElements();
        ClearElevatedCanvases();
        EnsureToolsHudVisible();

        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        isTutorialActive = false;
        hasPointerDown = false;
        tutorialStep = 0;
        Time.timeScale = 1f;
    }

    public void TriggerToiletTimerTutorial(GameObject toiletProgressBar)
    {
        if (hasTriggeredToiletTimerTutorial) return;

        hasTriggeredToiletTimerTutorial = true;
        StartCoroutine(ToiletTimerTutorialRoutine(toiletProgressBar));
    }

    private IEnumerator ToiletTimerTutorialRoutine(GameObject toiletProgressBar)
    {
        yield return new WaitForSeconds(1.5f);

        if (toiletProgressBar == null) yield break;

        Time.timeScale = 0f;
        isTutorialActive = true;
        hasPointerDown = false;
        tutorialStep = 4;

        ResetAllElements();
        ClearElevatedCanvases();

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, SORT_PANEL, false);
        }

        toiletProgressBar.SetActive(true);
        ElevateObject(toiletProgressBar, SORT_TARGET, false);

        GameObject frameTarget = highlightToiletbar != null ? highlightToiletbar : highlightFrame;
        if (frameTarget != null)
        {
            frameTarget.SetActive(true);
            AlignHighlightToTarget(frameTarget, toiletProgressBar, null, 20f, 14f, true);
            ElevateObject(frameTarget, SORT_HIGHLIGHT, false);
        }

        if (textwaktu != null)
        {
            textwaktu.SetActive(true);
            ElevateObject(textwaktu, SORT_TEXT, false);
        }
    }

    public void TriggerCoinTutorial(GameObject npcGameObject)
    {
        if (hasTriggeredCoinTutorial) return;

        hasTriggeredCoinTutorial = true;

        if (npcGameObject != null)
        {
            CanvasGroup cg = npcGameObject.GetComponent<CanvasGroup>();
            if (cg != null) cg.blocksRaycasts = false;
        }

        StartCoroutine(CoinTutorialRoutine(npcGameObject));
    }

    private IEnumerator CoinTutorialRoutine(GameObject npcGameObject)
    {
        yield return new WaitForSeconds(1f);

        if (npcGameObject == null) yield break;

        currentNPC = npcGameObject;
        Time.timeScale = 0f;
        isTutorialActive = true;
        hasPointerDown = false;
        tutorialStep = 5;

        CanvasGroup cg = npcGameObject.GetComponent<CanvasGroup>();
        if (cg != null) cg.blocksRaycasts = true;

        ResetAllElements();
        ClearElevatedCanvases();

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, SORT_PANEL, false);
        }

        NPCCoinHandler coinHandler = npcGameObject.GetComponent<NPCCoinHandler>();
        GameObject coinObj = (coinHandler != null && coinHandler.ikonKoin != null) ? coinHandler.ikonKoin : null;

        ElevateObject(npcGameObject, SORT_TARGET, true);

        if (coinObj != null)
        {
            coinObj.SetActive(true);
            ElevateObject(coinObj, SORT_TARGET_TOP, true);
        }

        GameObject keluarHighlight = highlightKeluarToilet != null ? highlightKeluarToilet : highlightFrame;
        if (keluarHighlight != null)
        {
            keluarHighlight.SetActive(true);
            AlignHighlightToTarget(keluarHighlight, npcGameObject, coinObj, 20f, 16f, true);
            ElevateObject(keluarHighlight, SORT_HIGHLIGHT, false);
        }

        if (textkeluartoilet != null)
        {
            textkeluartoilet.SetActive(true);
            ElevateObject(textkeluartoilet, SORT_TEXT, false);
        }
    }

    public void OnCoinCollectedInTutorial()
    {
        if (tutorialStep == 5)
        {
            StartCoroutine(TriggerStep6Routine());
        }
    }

    private IEnumerator TriggerStep6Routine()
    {
        ResumeBetweenSteps();

        yield return new WaitForSecondsRealtime(1f);

        Time.timeScale = 0f;
        isTutorialActive = true;
        hasPointerDown = false;
        tutorialStep = 6;

        ResetAllElements();
        ClearElevatedCanvases();

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, SORT_PANEL, false);
        }

        if (CoinText != null)
        {
            CoinText.SetActive(true);
            ElevateObject(CoinText, SORT_TARGET, false);
        }

        GameObject koinHighlight = highlightUIKoin != null ? highlightUIKoin : highlightFrame;
        if (koinHighlight != null)
        {
            koinHighlight.SetActive(true);
            if (CoinText != null) AlignHighlightToTarget(koinHighlight, CoinText, null, 20f, 12f, true);
            ElevateObject(koinHighlight, SORT_HIGHLIGHT, false);
        }

        if (textkoin != null)
        {
            textkoin.SetActive(true);
            ElevateObject(textkoin, SORT_TEXT, false);
        }
    }

    private IEnumerator PrepareStep8Routine()
    {
        ResumeBetweenSteps();

        yield return new WaitForSeconds(delaySpawnSecondNPC);

        isWaitingForSecondNPC = true;

        if (QueueManager.Instance != null)
        {
            QueueManager.Instance.SpawnNPC();
        }
    }

    public void TriggerDayProgressTutorialIfReady()
    {
        if (!isWaitingForSecondNPC || hasTriggeredDayProgressTutorial) return;

        isWaitingForSecondNPC = false;
        hasTriggeredDayProgressTutorial = true;
        StartCoroutine(DayProgressTutorialRoutine());
    }

    private IEnumerator DayProgressTutorialRoutine()
    {
        yield return new WaitForSeconds(0.1f);

        Time.timeScale = 0f;
        isTutorialActive = true;
        hasPointerDown = false;
        tutorialStep = 8;

        ResetAllElements();
        ClearElevatedCanvases();

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, SORT_PANEL, false);
        }

        if (dayProgressBarUI == null)
        {
            dayProgressBarUI = GameObject.Find("DayProggres");
            if (dayProgressBarUI == null)
            {
                dayProgressBarUI = GameObject.Find("DayProgress");
            }
        }

        if (dayProgressBarUI != null)
        {
            dayProgressBarUI.SetActive(true);
            ElevateObject(dayProgressBarUI, SORT_TARGET, false);
        }

        GameObject progressHighlight = highlightDayProgress != null ? highlightDayProgress : highlightFrame;
        if (progressHighlight != null)
        {
            progressHighlight.SetActive(true);
            if (dayProgressBarUI != null)
            {
                RectTransform hlRect = progressHighlight.GetComponent<RectTransform>();
                if (hlRect != null)
                {
                    SaveHighlightTransformOnce(hlRect);
                }
                AlignHighlightToTarget(progressHighlight, dayProgressBarUI, null, 14f, 8f, true, true);
                if (hlRect != null)
                {
                    float trimBottom = hlRect.rect.height * 0.18f;
                    float newHeight = Mathf.Max(28f, hlRect.rect.height - trimBottom);
                    float actualTrim = hlRect.rect.height - newHeight;
                    hlRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, newHeight);
                    hlRect.anchoredPosition += new Vector2(0f, actualTrim * 0.35f);
                }
            }
            ElevateObject(progressHighlight, SORT_HIGHLIGHT, false);
        }

        if (textdayprogress != null)
        {
            textdayprogress.SetActive(true);
            ElevateObject(textdayprogress, SORT_TEXT, false);
        }
    }

    public void ConsumeTrialStep8()
    {
        isTrialAfterStep8 = false;
    }

    public void SetLastUsedToilet(GameObject toiletObj)
    {
        lastUsedToilet = toiletObj;
    }

    public void PrepareStep10()
    {
        isWaitingForStep10NPC = true;
    }

    public void TriggerStep10TutorialIfReady()
    {
        if (!isWaitingForStep10NPC || hasTriggeredStep10Tutorial) return;

        isWaitingForStep10NPC = false;
        hasTriggeredStep10Tutorial = true;
        StartCoroutine(Step10TutorialRoutine());
    }

    private IEnumerator Step10TutorialRoutine()
    {
        yield return new WaitForSeconds(0.1f);

        Time.timeScale = 0f;
        isTutorialActive = true;
        hasPointerDown = false;
        tutorialStep = 10;

        ResetAllElements();
        ClearElevatedCanvases();

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, SORT_PANEL, false);
        }

        if (lastUsedToilet != null)
        {
            ElevateObject(lastUsedToilet, SORT_TARGET, false);
        }

        GameObject toiletHighlight = highlightToilet != null ? highlightToilet : highlightFrame;
        if (toiletHighlight != null && lastUsedToilet != null)
        {
            toiletHighlight.SetActive(true);
            AlignHighlightToTarget(toiletHighlight, lastUsedToilet, null, 16f, 16f, false);
            ElevateObject(toiletHighlight, SORT_HIGHLIGHT, false);
        }

        if (texttersumbat != null)
        {
            texttersumbat.SetActive(true);
            SetTutorialTextContent(texttersumbat, "Ketika dipakai\ntoilet bisa\nrusak");
            ElevateObject(texttersumbat, SORT_TEXT, false);
            PositionTextAboveToilet();
        }
    }

    private void ShowStep11PompaTutorial()
    {
        if (texttersumbat != null)
        {
            SetTutorialTextContent(texttersumbat, "Untuk mengatasinya, kita\nperlu pompa");
            ElevateObject(texttersumbat, SORT_TEXT, false);
            PositionTextAboveToilet();
        }
    }

    private void ShowStep12ShopTutorial()
    {
        ResetAllElements();
        ClearElevatedCanvases();

        currentNPC = null;
        currentPatienceBar = null;

        isWaitingForShopOpen = true;
        SetShopButtonInteractable(true);

        if (shopButtonUI == null && ShopPanelUI.Instance != null && ShopPanelUI.Instance.shopToggleButton != null)
        {
            shopButtonUI = ShopPanelUI.Instance.shopToggleButton.gameObject;
        }

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, SORT_PANEL, false);
        }

        if (shopButtonUI != null)
        {
            shopButtonUI.SetActive(true);
            ElevateObject(shopButtonUI, SORT_TARGET, true);
        }

        GameObject shopHighlight = highlightShop != null ? highlightShop : highlightFrame;
        if (shopHighlight != null)
        {
            shopHighlight.SetActive(true);
            if (shopButtonUI != null) AlignHighlightToTarget(shopHighlight, shopButtonUI, null, 18f, 14f, true);
            ElevateObject(shopHighlight, SORT_HIGHLIGHT, false);
        }

        if (textshop != null)
        {
            textshop.SetActive(true);
            ElevateObject(textshop, SORT_TEXT, false);
        }
    }

    public void OnShopOpeningStartedInTutorial()
    {
        if (tutorialStep == 12 && isWaitingForShopOpen)
        {
            ResetAllElements();
            ClearElevatedCanvases();
            if (tutorialPanel != null) tutorialPanel.SetActive(false);

            isTutorialActive = false;
            hasPointerDown = false;
            tutorialStep = 0;
            Time.timeScale = 1f;
        }
    }

    public void OnShopFullyOpenedInTutorial()
    {
        if (isWaitingForShopOpen)
        {
            isWaitingForShopOpen = false;

            Time.timeScale = 0f;
            isTutorialActive = true;
            hasPointerDown = false;
            tutorialStep = 13;
            ConfigureToolsForDay2();
            ShowStep13BeliPompaTutorial();
        }
    }

    private void ShowStep13BeliPompaTutorial()
    {
        ResetAllElements();
        ClearElevatedCanvases();

        if (buyPelButtonUI == null && ShopPanelUI.Instance != null && ShopPanelUI.Instance.BuyPompaButton != null)
        {
            buyPelButtonUI = ShopPanelUI.Instance.BuyPompaButton.gameObject;
        }

        if (pelItemUI == null)
        {
            pelItemUI = FindPompaItemCard();
        }

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, SORT_PANEL, false);
        }

        if (pelItemUI != null && pelItemUI != buyPelButtonUI)
        {
            pelItemUI.SetActive(true);
            Button accidentalBtn = pelItemUI.GetComponent<Button>();
            if (accidentalBtn != null) accidentalBtn.enabled = false;
            ElevateObject(pelItemUI, SORT_TARGET - 1, false);
        }

        if (buyPelButtonUI != null)
        {
            buyPelButtonUI.SetActive(true);
            ElevateObject(buyPelButtonUI, SORT_TARGET, true);
        }

        GameObject pompaHighlight = highlightPompa != null ? highlightPompa : highlightFrame;
        if (pompaHighlight != null)
        {
            pompaHighlight.SetActive(true);
            GameObject primary = pelItemUI != null ? pelItemUI : buyPelButtonUI;
            GameObject secondary = (pelItemUI != null && buyPelButtonUI != null && pelItemUI != buyPelButtonUI) ? buyPelButtonUI : null;
            if (primary != null)
            {
                AlignHighlightToTarget(pompaHighlight, primary, secondary, 20f, 16f, true);
            }
            ElevateObject(pompaHighlight, SORT_HIGHLIGHT, false);
        }

        if (textbelipompa != null)
        {
            textbelipompa.SetActive(true);
            ElevateObject(textbelipompa, SORT_TEXT, false);
        }

        Canvas.ForceUpdateCanvases();
    }

    public void OnPompaBoughtInTutorial()
    {
        if (tutorialStep == 13)
        {
            tutorialStep = 14;
            ShowStep14CloseShopTutorial();
        }
    }

    private void ShowStep14CloseShopTutorial()
    {
        ResetAllElements();
        ClearElevatedCanvases();

        isWaitingForShopClose = true;

        if (shopButtonUI == null && ShopPanelUI.Instance != null && ShopPanelUI.Instance.shopToggleButton != null)
        {
            shopButtonUI = ShopPanelUI.Instance.shopToggleButton.gameObject;
        }

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, SORT_PANEL, false);
        }

        if (shopButtonUI != null)
        {
            shopButtonUI.SetActive(true);
            ElevateObject(shopButtonUI, SORT_TARGET, true);
        }

        GameObject closeHighlightTarget = highlightCloseShop != null ? highlightCloseShop : (highlightShop != null ? highlightShop : highlightFrame);
        if (closeHighlightTarget != null)
        {
            closeHighlightTarget.SetActive(true);
            if (shopButtonUI != null) AlignHighlightToTarget(closeHighlightTarget, shopButtonUI, null, 18f, 14f, true);
            ElevateObject(closeHighlightTarget, SORT_HIGHLIGHT, false);
        }

        if (texttutupshop != null)
        {
            texttutupshop.SetActive(true);
            ElevateObject(texttutupshop, SORT_TEXT, false);
        }

        Canvas.ForceUpdateCanvases();
    }

    public void OnShopClosingStartedInTutorial()
    {
        if (tutorialStep == 14 && isWaitingForShopClose)
        {
            ResetAllElements();
            ClearElevatedCanvases();
            EnsureToolsHudVisible();
            if (tutorialPanel != null) tutorialPanel.SetActive(false);

            isTutorialActive = false;
            hasPointerDown = false;
            tutorialStep = 0;
            Time.timeScale = 1f;
        }
    }

    public void OnShopFullyClosedInTutorial()
    {
        if (isWaitingForShopClose)
        {
            isWaitingForShopClose = false;

            Time.timeScale = 0f;
            isTutorialActive = true;
            hasPointerDown = false;
            tutorialStep = 15;
            ConfigureToolsForDay2();
            ShowStep15ToolsHUDTutorial();
        }
    }

    private void ShowStep15ToolsHUDTutorial()
    {
        ResetAllElements();
        ClearElevatedCanvases();
        ResolveHudReferences();
        ConfigureToolsForDay2();

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, SORT_PANEL, false);
        }

        if (pompaHudUI != null)
        {
            pompaHudUI.SetActive(true);
            ElevateObject(pompaHudUI, SORT_TARGET, false);
        }

        if (pompaCountHudUI != null)
        {
            pompaCountHudUI.SetActive(true);
            SetGraphicsRaycastTarget(pompaCountHudUI, false);
            ElevateObject(pompaCountHudUI, SORT_TARGET_TOP, false);
        }

        ShowCircularPompaHighlight();

        if (textstep15 != null)
        {
            textstep15.SetActive(true);
            ElevateObject(textstep15, SORT_TEXT, false);
        }

        Canvas.ForceUpdateCanvases();
    }

    private void ShowStep16UsePompaTutorial()
    {
        ResetAllElements();
        ClearElevatedCanvases();
        ResolveHudReferences();
        ConfigureToolsForDay2();

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, SORT_PANEL, false);
        }

        if (pompaHudUI != null)
        {
            pompaHudUI.SetActive(true);
            ElevateObject(pompaHudUI, SORT_TARGET, true);
        }

        if (pompaCountHudUI != null)
        {
            pompaCountHudUI.SetActive(true);
            SetGraphicsRaycastTarget(pompaCountHudUI, false);
            ElevateObject(pompaCountHudUI, SORT_TARGET_TOP, false);
        }

        ShowCircularPompaHighlight();

        if (textstep16 != null)
        {
            textstep16.SetActive(true);
            ElevateObject(textstep16, SORT_TEXT, false);
        }

        Canvas.ForceUpdateCanvases();
    }

    public void OnPompaHudClickedInTutorial()
    {
        if (tutorialStep == 16)
        {
            currentPompaTapCount = 0;
            tutorialStep = 17;
            ShowStep17TapToiletTutorial();
        }
    }

    private void ShowStep17TapToiletTutorial()
    {
        ResetAllElements();
        ClearElevatedCanvases();
        ResolveHudReferences();
        ConfigureToolsForDay2();

        currentPompaTapCount = 0;

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, SORT_PANEL, false);
        }

        if (lastUsedToilet != null)
        {
            ElevateObject(lastUsedToilet, SORT_TARGET, true);
        }

        GameObject toiletHighlight = highlightToilet != null ? highlightToilet : highlightFrame;
        if (toiletHighlight != null && lastUsedToilet != null)
        {
            toiletHighlight.SetActive(true);
            AlignHighlightToTarget(toiletHighlight, lastUsedToilet, null, 16f, 16f, false);
            ElevateObject(toiletHighlight, SORT_HIGHLIGHT, false);
        }

        if (pompaHudUI != null)
        {
            pompaHudUI.SetActive(true);
            ElevateObject(pompaHudUI, SORT_TARGET, false);
        }

        if (pompaCountHudUI != null)
        {
            pompaCountHudUI.SetActive(true);
            SetGraphicsRaycastTarget(pompaCountHudUI, false);
            ElevateObject(pompaCountHudUI, SORT_TARGET_TOP, false);
        }

        ShowCircularPompaHighlight();

        if (textstep17 != null)
        {
            textstep17.SetActive(true);
            ElevateObject(textstep17, SORT_TEXT, false);
        }

        Canvas.ForceUpdateCanvases();
    }

    public void OnToiletCleanedInTutorial()
    {
        if (tutorialStep == 17)
        {
            tutorialStep = 18;
            StartCoroutine(Step18ToiletCleanedRoutine());
        }
    }

    private IEnumerator Step18ToiletCleanedRoutine()
    {
        yield return null;

        ResetAllElements();
        ClearElevatedCanvases();
        EnsureToolsHudVisible();

        if (ShopPanelUI.Instance != null)
        {
            ShopPanelUI.Instance.DeselectAllTools();
        }

        Time.timeScale = 1f;
        isTutorialActive = true;

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            Image bg = tutorialPanel.GetComponent<Image>();
            if (bg != null) bg.enabled = false;
        }

        if (textstep18 != null)
        {
            textstep18.SetActive(true);
            ElevateObject(textstep18, SORT_TEXT, false);
        }

        Canvas.ForceUpdateCanvases();

        yield return new WaitForSecondsRealtime(step18TextDuration);

        if (textstep18 != null) textstep18.SetActive(false);

        EndFullTutorial();
    }

    private GameObject FindPompaItemCard()
    {
        if (ShopPanelUI.Instance == null) return null;

        Transform shopRoot = ShopPanelUI.Instance.transform;

        foreach (Transform t in shopRoot.GetComponentsInChildren<Transform>(true))
        {
            string txt = GetUITextString(t.gameObject);
            if (!string.IsNullOrEmpty(txt) &&
                (txt.Trim().Equals("pompa", System.StringComparison.OrdinalIgnoreCase) ||
                 txt.Trim().Equals("pompa toilet", System.StringComparison.OrdinalIgnoreCase)))
            {
                if (t.parent != null && t.parent != shopRoot && t.parent.GetComponent<Image>() != null)
                {
                    return t.parent.gameObject;
                }
                if (t.GetComponent<Image>() != null)
                {
                    return t.gameObject;
                }
            }
        }

        if (buyPelButtonUI != null)
        {
            RectTransform btnRect = buyPelButtonUI.GetComponent<RectTransform>();
            if (btnRect != null)
            {
                Vector3 btnLocalPos = shopRoot.InverseTransformPoint(btnRect.position);
                GameObject bestCandidate = null;
                float closestVerticalDist = float.MaxValue;

                foreach (Image img in shopRoot.GetComponentsInChildren<Image>(true))
                {
                    if (img == null) continue;
                    GameObject go = img.gameObject;

                    if (go == shopRoot.gameObject || go == buyPelButtonUI) continue;
                    if (go.transform.IsChildOf(buyPelButtonUI.transform) || buyPelButtonUI.transform.IsChildOf(go.transform)) continue;
                    if (go.GetComponent<Button>() != null) continue;

                    RectTransform imgRect = img.GetComponent<RectTransform>();
                    if (imgRect == null) continue;

                    Vector3 imgLocalPos = shopRoot.InverseTransformPoint(imgRect.position);
                    float dx = Mathf.Abs(imgLocalPos.x - btnLocalPos.x);
                    float dy = imgLocalPos.y - btnLocalPos.y;

                    if (dx < 150f && dy > 20f && dy < 450f && dy < closestVerticalDist)
                    {
                        closestVerticalDist = dy;
                        bestCandidate = go;
                    }
                }

                if (bestCandidate != null) return bestCandidate;
            }
        }

        return null;
    }

    private string GetUITextString(GameObject go)
    {
        if (go == null) return null;

        Text uiText = go.GetComponent<Text>();
        if (uiText != null) return uiText.text;

        Component tmpComp = go.GetComponent("TextMeshProUGUI");
        if (tmpComp != null)
        {
            var textProp = tmpComp.GetType().GetProperty("text");
            if (textProp != null) return textProp.GetValue(tmpComp) as string;
        }

        return null;
    }

    private void SetGraphicsRaycastTarget(GameObject target, bool state)
    {
        if (target == null) return;

        foreach (Graphic g in target.GetComponentsInChildren<Graphic>(true))
        {
            if (g != null) g.raycastTarget = state;
        }
    }

    private void SetTutorialTextContent(GameObject targetTextObj, string content)
    {
        if (targetTextObj == null) return;

        Text uiText = targetTextObj.GetComponent<Text>();
        if (uiText != null)
        {
            uiText.text = content;
            uiText.alignment = TextAnchor.MiddleCenter;
            uiText.horizontalOverflow = HorizontalWrapMode.Overflow;
            uiText.verticalOverflow = VerticalWrapMode.Overflow;
        }

        Component tmpComp = targetTextObj.GetComponent("TextMeshProUGUI");
        if (tmpComp != null)
        {
            var textProp = tmpComp.GetType().GetProperty("text");
            if (textProp != null) textProp.SetValue(tmpComp, content);

            var alignmentProp = tmpComp.GetType().GetProperty("alignment");
            if (alignmentProp != null)
            {
                try
                {
                    var enumType = alignmentProp.PropertyType;
                    var centerVal = System.Enum.Parse(enumType, "Center");
                    alignmentProp.SetValue(tmpComp, centerVal);
                }
                catch { }
            }
        }
    }

    private void PositionTextAboveToilet()
    {
        Canvas.ForceUpdateCanvases();

        RectTransform textRect = texttersumbat.GetComponent<RectTransform>();
        GameObject targetObj = (highlightToilet != null && highlightToilet.activeSelf)
            ? highlightToilet
            : lastUsedToilet;

        if (textRect != null && targetObj != null)
        {
            RectTransform targetRect = targetObj.GetComponent<RectTransform>();

            textRect.pivot = new Vector2(0.5f, 0.5f);

            if (targetRect != null)
            {
                Vector3 targetWorldPos = targetRect.transform.position;
                float targetHeightWorld = targetRect.rect.height * targetRect.lossyScale.y;
                float topWorldY = targetWorldPos.y + (targetHeightWorld * (1f - targetRect.pivot.y));

                float gap = textGapAboveHighlight * targetRect.lossyScale.y;

                textRect.position = new Vector3(targetWorldPos.x, topWorldY + gap, targetWorldPos.z);
            }
            else
            {
                Vector3 targetWorldPos = targetObj.transform.position;
                textRect.position = new Vector3(targetWorldPos.x, targetWorldPos.y + 2f, targetWorldPos.z);
            }
        }
    }

    private void ResetAllElements()
    {
        RestoreSavedHighlightTransforms();

        if (tutorialPanel != null)
        {
            foreach (Transform child in tutorialPanel.transform)
            {
                child.gameObject.SetActive(false);
            }
            Image bg = tutorialPanel.GetComponent<Image>();
            if (bg != null) bg.enabled = true;
        }

        if (textindikator != null) textindikator.SetActive(false);
        if (textdragndrop != null) textdragndrop.SetActive(false);
        if (textwaktu != null) textwaktu.SetActive(false);
        if (textkeluartoilet != null) textkeluartoilet.SetActive(false);
        if (textkoin != null) textkoin.SetActive(false);
        if (textdayprogress != null) textdayprogress.SetActive(false);
        if (texttersumbat != null) texttersumbat.SetActive(false);
        if (textshop != null) textshop.SetActive(false);
        if (textbelipompa != null) textbelipompa.SetActive(false);
        if (texttutupshop != null) texttutupshop.SetActive(false);
        if (textstep15 != null) textstep15.SetActive(false);
        if (textstep16 != null) textstep16.SetActive(false);
        if (textstep17 != null) textstep17.SetActive(false);
        if (textstep18 != null) textstep18.SetActive(false);

        if (highlightFrame != null) highlightFrame.SetActive(false);
        if (highlightNPC != null) highlightNPC.SetActive(false);
        if (highlightToilet != null) highlightToilet.SetActive(false);
        if (guideLine != null) guideLine.SetActive(false);
        if (highlightToiletbar != null) highlightToiletbar.SetActive(false);
        if (highlightKeluarToilet != null) highlightKeluarToilet.SetActive(false);
        if (highlightUIKoin != null) highlightUIKoin.SetActive(false);
        if (highlightDayProgress != null) highlightDayProgress.SetActive(false);
        if (highlightShop != null) highlightShop.SetActive(false);
        if (highlightPompa != null) highlightPompa.SetActive(false);
        if (highlightCloseShop != null) highlightCloseShop.SetActive(false);
        if (highlightToolsHUD != null) highlightToolsHUD.SetActive(false);
    }

    private void ElevateObject(GameObject obj, int sortingOrder, bool allowInteraction = true)
    {
        if (obj == null) return;

        NormalizeZPosition(obj);

        Canvas canvas = obj.GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = obj.AddComponent<Canvas>();
            spawnedCanvases.Add(canvas);
        }

        GraphicRaycaster raycaster = obj.GetComponent<GraphicRaycaster>();
        if (allowInteraction)
        {
            if (raycaster == null)
            {
                raycaster = obj.AddComponent<GraphicRaycaster>();
                spawnedRaycasters.Add(raycaster);
            }
            raycaster.enabled = true;

            Button btn = obj.GetComponent<Button>();
            if (btn != null)
            {
                btn.enabled = true;
                btn.interactable = true;
            }

            SetGraphicsRaycastTarget(obj, true);
        }
        else
        {
            if (raycaster != null)
            {
                raycaster.enabled = false;
            }
            SetGraphicsRaycastTarget(obj, false);
        }

        elevatedCanvases.Add(new ElevatedCanvasData
        {
            canvas = canvas,
            oldOrder = canvas.sortingOrder,
            overrideWasOn = canvas.overrideSorting,
            raycaster = raycaster,
            ownerObject = obj
        });

        Canvas.ForceUpdateCanvases();
        canvas.overrideSorting = true;
        canvas.sortingOrder = sortingOrder;
    }

    private void ClearElevatedCanvases()
    {
        for (int i = elevatedCanvases.Count - 1; i >= 0; i--)
        {
            var item = elevatedCanvases[i];
            if (item.canvas != null)
            {
                item.canvas.overrideSorting = item.overrideWasOn;
                item.canvas.sortingOrder = item.oldOrder;
            }
            if (item.raycaster != null)
            {
                item.raycaster.enabled = true;
            }
            if (item.ownerObject != null)
            {
                NormalizeZPosition(item.ownerObject);
            }
        }
        elevatedCanvases.Clear();
    }

    private void CleanupSpawnedTutorialComponents()
    {
        ClearElevatedCanvases();

        for (int i = spawnedRaycasters.Count - 1; i >= 0; i--)
        {
            if (spawnedRaycasters[i] != null)
            {
                Destroy(spawnedRaycasters[i]);
            }
        }
        spawnedRaycasters.Clear();

        for (int i = spawnedCanvases.Count - 1; i >= 0; i--)
        {
            if (spawnedCanvases[i] != null)
            {
                Destroy(spawnedCanvases[i]);
            }
        }
        spawnedCanvases.Clear();
    }

    private void EndFullTutorial()
    {
        ResetAllElements();
        CleanupSpawnedTutorialComponents();

        ResolveHudReferences();
        ConfigureToolsForDay2();
        EnsureToolsHudVisible();

        SetShopButtonInteractable(true);

        if (ShopPanelUI.Instance != null)
        {
            ShopPanelUI.Instance.DeselectAllTools();
        }

        if (tutorialPanel != null)
        {
            Image bg = tutorialPanel.GetComponent<Image>();
            if (bg != null) bg.enabled = true;
            tutorialPanel.SetActive(false);
        }

        isTutorialActive = false;
        hasPointerDown = false;
        tutorialStep = 0;
        isTrialAfterStep8 = false;
        Time.timeScale = 1f;

        if (QueueManager.Instance != null)
        {
            QueueManager.Instance.StartNormalSpawning();
        }
    }
}