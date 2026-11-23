using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Day1IntroController : MonoBehaviour
{
    public static Day1IntroController Instance;

    [Header("Day 1 Intro References")]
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
    [SerializeField] private GameObject textstep15;        // Step 15: "Lihat item pel bertambah 1"
    [SerializeField] private GameObject textstep16;        // Step 16: "Klik pel untuk menggunakannya"
    [SerializeField] private GameObject textstep17;        // Step 17: "Usap pada toilet yang kotor..."
    [SerializeField] private GameObject textstep18;        // Step 18: "Toilet sudah dibersihkan"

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

    private Vector2 pointerDownPosition;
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

    private struct ElevatedCanvasData
    {
        public Canvas canvas;
        public int oldOrder;
        public bool overrideWasOn;
        public GraphicRaycaster raycaster;
        public GameObject ownerObject;
    }

    private List<ElevatedCanvasData> elevatedCanvases = new List<ElevatedCanvasData>();
    private List<GraphicRaycaster> spawnedRaycasters = new List<GraphicRaycaster>();
    private List<Canvas> spawnedCanvases = new List<Canvas>();

    public bool IsTutorialActive => isTutorialActive;
    public int CurrentTutorialStep => tutorialStep;
    public bool IsTrialAfterStep8 => isTrialAfterStep8;
    public bool CanDragNPC => !isTutorialActive || tutorialStep == 3;

    private void Awake()
    {
        Instance = this;
        ResolveHudReferences();
        EnsureHudBehindOverlays();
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
            if (buyPelButtonUI == null && ShopPanelUI.Instance.BuyPelButton != null)
            {
                buyPelButtonUI = ShopPanelUI.Instance.BuyPelButton.gameObject;
            }
            if (pelItemUI == null)
            {
                pelItemUI = FindPelItemCard();
            }
        }

        ResolveHudReferences();
        EnsureHudBehindOverlays();

        SetShopButtonInteractable(false);

        StartCoroutine(PlayDay1Intro());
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

    private void EnsureHudBehindOverlays()
    {
        SetObjectBehindOverlays(pompaHudUI);
        SetObjectBehindOverlays(pelHudUI);
        SetObjectBehindOverlays(pompaCountHudUI);
        SetObjectBehindOverlays(pelCountHudUI);
    }

    private void SetObjectBehindOverlays(GameObject target)
    {
        if (target == null) return;

        NormalizeZPosition(target);

        Transform overlayParent = day1Panel != null
            ? day1Panel.transform.parent
            : (tutorialPanel != null ? tutorialPanel.transform.parent : null);

        if (overlayParent != null && target.transform.parent != overlayParent)
        {
            target.transform.SetAsLastSibling();

            Transform container = target.transform.parent;
            while (container != null && container.parent != overlayParent)
            {
                container = container.parent;
            }

            if (container != null)
            {
                MoveBehindPanel(container.gameObject, tutorialPanel);
                MoveBehindPanel(container.gameObject, day1Panel);
            }
            return;
        }

        target.transform.SetAsFirstSibling();
        MoveBehindPanel(target, tutorialPanel);
        MoveBehindPanel(target, day1Panel);
    }

    private void MoveBehindPanel(GameObject target, GameObject overlayPanel)
    {
        if (target == null || overlayPanel == null) return;
        if (target.transform.parent != overlayPanel.transform.parent) return;

        int targetIndex = target.transform.GetSiblingIndex();
        int panelIndex = overlayPanel.transform.GetSiblingIndex();

        if (targetIndex > panelIndex)
        {
            target.transform.SetSiblingIndex(panelIndex);
        }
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

        if (tutorialStep == 3 || tutorialStep == 5 || tutorialStep == 13 || tutorialStep == 16 || tutorialStep == 17 || tutorialStep == 18) return;

        if (Input.GetMouseButtonDown(0))
        {
            pointerDownPosition = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            float dragDistance = Vector2.Distance(pointerDownPosition, Input.mousePosition);

            if (dragDistance <= maxClickDragThreshold)
            {
                AdvanceTutorialStep();
            }
        }
    }

    private IEnumerator PlayDay1Intro()
    {
        Time.timeScale = 0f;
        day1Panel.SetActive(true);
        day1CanvasGroup.alpha = 1f;
        ElevateObject(day1Panel, 90, false);

        yield return new WaitForSecondsRealtime(displayDuration);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            day1CanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            yield return null;
        }

        day1Panel.SetActive(false);
        ClearElevatedCanvases();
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

        ResetAllElements();
        tutorialPanel.SetActive(true);
        ElevateObject(tutorialPanel, 90);

        tutorialStep = 1;
        if (textindikator != null) textindikator.SetActive(true);

        if (highlightFrame != null)
        {
            highlightFrame.SetActive(true);
            if (currentPatienceBar != null)
            {
                highlightFrame.transform.position = currentPatienceBar.transform.position;
                ElevateObject(currentPatienceBar, 100);
            }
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
                ElevateObject(tutorialPanel, 90);
            }

            if (textdragndrop != null) textdragndrop.SetActive(true);

            if (highlightNPC != null)
            {
                highlightNPC.SetActive(true);
                if (currentNPC != null)
                {
                    highlightNPC.transform.position = currentNPC.transform.position;
                    ElevateObject(currentNPC, 100);
                }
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
                ElevateObject(tutorialPanel, 90);
            }

            if (textdragndrop != null) textdragndrop.SetActive(true);

            if (highlightNPC != null)
            {
                highlightNPC.SetActive(true);
                if (currentNPC != null)
                {
                    ElevateObject(currentNPC, 100);
                }
            }

            if (highlightToilet != null)
            {
                highlightToilet.SetActive(true);
                if (firstToiletUI != null)
                {
                    ElevateObject(firstToiletUI, 100);
                }
            }

            if (guideLine != null) guideLine.SetActive(true);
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
            ShowStep11PelTutorial();
        }
        else if (tutorialStep == 11)
        {
            tutorialStep = 12;
            ShowStep12ShopTutorial();
        }
        else if (tutorialStep == 15)
        {
            tutorialStep = 16;
            ShowStep16UsePelTutorial();
        }
    }

    public void ResumeBetweenSteps()
    {
        ResetAllElements();
        ClearElevatedCanvases();

        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        isTutorialActive = false;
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
        tutorialStep = 4;

        ResetAllElements();
        tutorialPanel.SetActive(true);
        ElevateObject(tutorialPanel, 90);

        if (textwaktu != null) textwaktu.SetActive(true);

        GameObject frameTarget = highlightToiletbar != null ? highlightToiletbar : highlightFrame;
        if (frameTarget != null)
        {
            frameTarget.SetActive(true);
            frameTarget.transform.position = toiletProgressBar.transform.position;
        }

        ElevateObject(toiletProgressBar, 100);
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
        tutorialStep = 5;

        CanvasGroup cg = npcGameObject.GetComponent<CanvasGroup>();
        if (cg != null) cg.blocksRaycasts = true;

        ResetAllElements();
        tutorialPanel.SetActive(true);
        ElevateObject(tutorialPanel, 90);

        if (textkeluartoilet != null) textkeluartoilet.SetActive(true);

        if (highlightKeluarToilet != null)
        {
            highlightKeluarToilet.SetActive(true);

            NPCCoinHandler coinHandler = npcGameObject.GetComponent<NPCCoinHandler>();
            GameObject coinObj = (coinHandler != null && coinHandler.ikonKoin != null) ? coinHandler.ikonKoin : null;

            if (coinObj != null)
            {
                coinObj.SetActive(true);
                Vector3 centerPos = (npcGameObject.transform.position + coinObj.transform.position) / 2f;
                highlightKeluarToilet.transform.position = centerPos;
                ElevateObject(coinObj, 100);
            }
            else
            {
                highlightKeluarToilet.transform.position = npcGameObject.transform.position;
            }

            ElevateObject(npcGameObject, 100);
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
        tutorialStep = 6;

        ResetAllElements();
        tutorialPanel.SetActive(true);
        ElevateObject(tutorialPanel, 90);

        if (textkoin != null) textkoin.SetActive(true);

        if (highlightUIKoin != null)
        {
            highlightUIKoin.SetActive(true);
            ElevateObject(highlightUIKoin, 100);
            if (CoinText != null) ElevateObject(CoinText, 102);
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
        tutorialStep = 8;

        ResetAllElements();
        tutorialPanel.SetActive(true);
        ElevateObject(tutorialPanel, 90);

        if (textdayprogress != null)
        {
            textdayprogress.SetActive(true);
        }

        if (dayProgressBarUI == null)
        {
            dayProgressBarUI = GameObject.Find("DayProggres");
            if (dayProgressBarUI == null)
            {
                dayProgressBarUI = GameObject.Find("DayProgress");
            }
        }

        if (highlightDayProgress != null)
        {
            highlightDayProgress.SetActive(true);
            ElevateObject(highlightDayProgress, 95);
        }

        if (dayProgressBarUI != null)
        {
            ElevateObject(dayProgressBarUI, 100);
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
        tutorialStep = 10;

        ResetAllElements();
        tutorialPanel.SetActive(true);
        ElevateObject(tutorialPanel, 90);

        if (highlightToilet != null && lastUsedToilet != null)
        {
            highlightToilet.SetActive(true);
            highlightToilet.transform.position = lastUsedToilet.transform.position;
            ElevateObject(highlightToilet, 95);
        }

        if (lastUsedToilet != null)
        {
            ElevateObject(lastUsedToilet, 100);
        }

        if (texttersumbat != null)
        {
            texttersumbat.SetActive(true);
            SetTutorialTextContent(texttersumbat, "Ketika dipakai\ntoilet bisa\nkotor");
            PositionTextAboveToilet();
        }
    }

    private void ShowStep11PelTutorial()
    {
        if (texttersumbat != null)
        {
            SetTutorialTextContent(texttersumbat, "Untuk mengatasinya, kita\nperlu kain pel");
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
            ElevateObject(tutorialPanel, 90);
        }

        if (highlightShop != null)
        {
            highlightShop.SetActive(true);
            ElevateObject(highlightShop, 95);
        }

        if (shopButtonUI != null)
        {
            ElevateObject(shopButtonUI, 100);
            shopButtonUI.transform.SetAsLastSibling();
        }

        if (textshop != null)
        {
            textshop.SetActive(true);
            textshop.transform.SetAsLastSibling();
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
            tutorialStep = 13;
            ShowStep13BeliPelTutorial();
        }
    }

    private void ShowStep13BeliPelTutorial()
    {
        ResetAllElements();
        ClearElevatedCanvases();

        if (buyPelButtonUI == null && ShopPanelUI.Instance != null && ShopPanelUI.Instance.BuyPelButton != null)
        {
            buyPelButtonUI = ShopPanelUI.Instance.BuyPelButton.gameObject;
        }

        if (pelItemUI == null)
        {
            pelItemUI = FindPelItemCard();
        }

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, 90);
        }

        if (highlightPompa != null)
        {
            highlightPompa.SetActive(true);
            ElevateObject(highlightPompa, 95, false);
        }

        if (pelItemUI != null && pelItemUI != buyPelButtonUI)
        {
            Button accidentalBtn = pelItemUI.GetComponent<Button>();
            if (accidentalBtn != null) accidentalBtn.enabled = false;

            ElevateObject(pelItemUI, 100, false);
            pelItemUI.transform.SetAsLastSibling();
        }

        if (buyPelButtonUI != null)
        {
            ElevateObject(buyPelButtonUI, 100, true);
            buyPelButtonUI.transform.SetAsLastSibling();
        }

        if (textbelipompa != null)
        {
            textbelipompa.SetActive(true);
            textbelipompa.transform.SetAsLastSibling();
        }

        Canvas.ForceUpdateCanvases();
    }

    public void OnPelBoughtInTutorial()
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
            ElevateObject(tutorialPanel, 90);
        }

        GameObject closeHighlightTarget = highlightCloseShop != null ? highlightCloseShop : highlightShop;
        if (closeHighlightTarget != null)
        {
            closeHighlightTarget.SetActive(true);
            ElevateObject(closeHighlightTarget, 95, false);
        }

        if (shopButtonUI != null)
        {
            ElevateObject(shopButtonUI, 100, true);
            shopButtonUI.transform.SetAsLastSibling();
        }

        if (texttutupshop != null)
        {
            texttutupshop.SetActive(true);
            texttutupshop.transform.SetAsLastSibling();
        }

        Canvas.ForceUpdateCanvases();
    }

    public void OnShopClosingStartedInTutorial()
    {
        if (tutorialStep == 14 && isWaitingForShopClose)
        {
            ResetAllElements();
            ClearElevatedCanvases();
            if (tutorialPanel != null) tutorialPanel.SetActive(false);

            isTutorialActive = false;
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
            tutorialStep = 15;
            ShowStep15ToolsHUDTutorial();
        }
    }

    private void ShowStep15ToolsHUDTutorial()
    {
        ResetAllElements();
        ClearElevatedCanvases();
        ResolveHudReferences();

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, 90);
        }

        if (highlightToolsHUD != null)
        {
            highlightToolsHUD.SetActive(true);
            ElevateObject(highlightToolsHUD, 95, false);
        }

        if (pelHudUI != null)
        {
            pelHudUI.SetActive(true);
            ElevateObject(pelHudUI, 100, false);
        }

        if (pelCountHudUI != null)
        {
            pelCountHudUI.SetActive(true);
            SetGraphicsRaycastTarget(pelCountHudUI, false);
            ElevateObject(pelCountHudUI, 101, false);
        }

        if (textstep15 != null)
        {
            textstep15.SetActive(true);
            textstep15.transform.SetAsLastSibling();
        }

        Canvas.ForceUpdateCanvases();
    }

    private void ShowStep16UsePelTutorial()
    {
        ResetAllElements();
        ClearElevatedCanvases();
        ResolveHudReferences();

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, 90);
        }

        if (highlightToolsHUD != null)
        {
            highlightToolsHUD.SetActive(true);
            ElevateObject(highlightToolsHUD, 95, false);
        }

        if (pelHudUI != null)
        {
            pelHudUI.SetActive(true);
            ElevateObject(pelHudUI, 100, true);
        }

        if (pelCountHudUI != null)
        {
            pelCountHudUI.SetActive(true);
            SetGraphicsRaycastTarget(pelCountHudUI, false);
            ElevateObject(pelCountHudUI, 101, false);
        }

        if (textstep16 != null)
        {
            textstep16.SetActive(true);
            textstep16.transform.SetAsLastSibling();
        }

        Canvas.ForceUpdateCanvases();
    }

    public void OnPelHudClickedInTutorial()
    {
        if (tutorialStep == 16)
        {
            tutorialStep = 17;
            ShowStep17TapToiletTutorial();
        }
    }

    private void ShowStep17TapToiletTutorial()
    {
        ResetAllElements();
        ClearElevatedCanvases();
        ResolveHudReferences();

        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            ElevateObject(tutorialPanel, 90);
        }

        if (highlightToilet != null && lastUsedToilet != null)
        {
            highlightToilet.SetActive(true);
            highlightToilet.transform.position = lastUsedToilet.transform.position;
            ElevateObject(highlightToilet, 95, false);
        }

        if (lastUsedToilet != null)
        {
            ElevateObject(lastUsedToilet, 100, true);
        }

        if (highlightToolsHUD != null)
        {
            highlightToolsHUD.SetActive(true);
            ElevateObject(highlightToolsHUD, 95, false);
        }

        if (pelHudUI != null)
        {
            pelHudUI.SetActive(true);
            ElevateObject(pelHudUI, 100, false);
        }

        if (pelCountHudUI != null)
        {
            pelCountHudUI.SetActive(true);
            SetGraphicsRaycastTarget(pelCountHudUI, false);
            ElevateObject(pelCountHudUI, 101, false);
        }

        if (textstep17 != null)
        {
            textstep17.SetActive(true);
            textstep17.transform.SetAsLastSibling();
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
            textstep18.transform.SetAsLastSibling();
        }

        Canvas.ForceUpdateCanvases();

        yield return new WaitForSecondsRealtime(step18TextDuration);

        if (textstep18 != null) textstep18.SetActive(false);

        EndFullTutorial();
    }

    private GameObject FindPelItemCard()
    {
        if (ShopPanelUI.Instance == null) return null;

        Transform shopRoot = ShopPanelUI.Instance.transform;

        foreach (Transform t in shopRoot.GetComponentsInChildren<Transform>(true))
        {
            string txt = GetUITextString(t.gameObject);
            if (!string.IsNullOrEmpty(txt) &&
                (txt.Trim().Equals("pel", System.StringComparison.OrdinalIgnoreCase) ||
                 txt.Trim().Equals("kain pel", System.StringComparison.OrdinalIgnoreCase)))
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
        else if (raycaster != null)
        {
            raycaster.enabled = false;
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
                // Tetap aktifkan GraphicRaycaster agar objek dengan sub-Canvas tetap merespons OnDrop/OnClick saat kembali ke gameplay normal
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
        tutorialStep = 0;
        isTrialAfterStep8 = false;
        Time.timeScale = 1f;

        if (QueueManager.Instance != null)
        {
            QueueManager.Instance.StartNormalSpawning();
        }
    }
}