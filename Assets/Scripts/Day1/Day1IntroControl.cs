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
    [SerializeField] private GameObject textindikator;     // Step 1: "Indikator Kesabaran..."
    [SerializeField] private GameObject textdragndrop;     // Step 2 & 3: "Tahan dan tarik..."
    [SerializeField] private GameObject textwaktu;         // Step 4: "Waktu penggunaan toilet"
    [SerializeField] private GameObject textkeluartoilet;  // Step 5: "Tekan pengguna toilet..."
    [SerializeField] private GameObject textkoin;          // Step 6: "Koin yang kamu punya sekarang"

    [Header("Manual Highlight Frames (Sesuai Hierarchy)")]
    [SerializeField] private GameObject tutorialPanel;         // TutorPanel (Overlay Hitam Fullscreen)
    [SerializeField] private GameObject highlightFrame;        // Step 1: PatienceBAR
    [SerializeField] private GameObject highlightNPC;          // Step 2 & 3: NPC
    [SerializeField] private GameObject highlightToilet;       // Step 3: Bilik Toilet
    [SerializeField] private GameObject guideLine;             // Step 3: Garis Titik-titik
    [SerializeField] private GameObject highlightToiletbar;    // Step 4: Bar Waktu Toilet
    [SerializeField] private GameObject highlightKeluarToilet; // Step 5: Kotak Putih (NPC + Koin)
    [SerializeField] private GameObject highlightUIKoin;       // Step 6: Slot Baru (Highlight UI Koin Kanan Atas)
    [SerializeField] private GameObject CoinText;
    [SerializeField] private GameObject firstToiletUI;         // Toilet 1 (Paling Kiri)

    [Header("Settings")]
    [SerializeField] private float delayBeforeShow = 0.2f;

    private bool isTutorialActive = false;
    private int tutorialStep = 0; // 1-3 = Onboarding NPC, 4 = Toilet Timer, 5 = Coin Drop, 6 = Coins UI

    private bool hasTriggeredToiletTimerTutorial = false; // Step 4 Pengaman (1x saja)
    private bool hasTriggeredCoinTutorial = false;        // Step 5 Pengaman (1x saja)

    private GameObject currentNPC;
    private GameObject currentPatienceBar;

    private List<(Canvas canvas, int oldOrder)> elevatedCanvases = new List<(Canvas, int)>();

    public bool IsTutorialActive => isTutorialActive;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        ResetAllElements();
        if (tutorialPanel != null) tutorialPanel.SetActive(false);

        StartCoroutine(PlayDay1Intro());
    }

    private void Update()
    {
        if (isTutorialActive && Input.GetMouseButtonDown(0))
        {
            AdvanceTutorialStep();
        }
    }

    private IEnumerator PlayDay1Intro()
    {
        Time.timeScale = 0f;
        day1Panel.SetActive(true);
        day1CanvasGroup.alpha = 1f;

        yield return new WaitForSecondsRealtime(displayDuration);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            day1CanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            yield return null;
        }

        day1Panel.SetActive(false);
        Time.timeScale = 1f;

        if (QueueManager.Instance != null)
        {
            QueueManager.Instance.SpawnNPCKhususTutorial();
        }
    }

    // --- STEP 1–3: TUTORIAL TARIK NPC ---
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
        else if (tutorialStep == 3 || tutorialStep == 4)
        {
            ResumeBetweenSteps();
        }
        else if (tutorialStep == 5)
        {
            // Setelah Step 5 diklik, resume game 1 detik lalu panggil Step 6
            StartCoroutine(TriggerStep6Routine());
        }
        else if (tutorialStep == 6)
        {
            // Selesai seluruh Tutorial Day 1
            EndFullTutorial();
        }
    }

    private void ResumeBetweenSteps()
    {
        ResetAllElements();
        ClearElevatedCanvases();

        tutorialPanel.SetActive(false);
        isTutorialActive = false;
        tutorialStep = 0;
        Time.timeScale = 1f;
    }

    // --- STEP 4: TUTORIAL WAKTU TOILET ---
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

    // --- STEP 5: TUTORIAL KELUAR TOILET (NPC & KOIN) ---
    public void TriggerCoinTutorial(GameObject npcGameObject)
    {
        if (hasTriggeredCoinTutorial) return;

        hasTriggeredCoinTutorial = true;
        StartCoroutine(CoinTutorialRoutine(npcGameObject));
    }

    private IEnumerator CoinTutorialRoutine(GameObject npcGameObject)
    {
        yield return new WaitForSeconds(1f);

        if (npcGameObject == null) yield break;

        Time.timeScale = 0f;
        isTutorialActive = true;
        tutorialStep = 5;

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
            }
            else
            {
                highlightKeluarToilet.transform.position = npcGameObject.transform.position;
            }

            ElevateObject(npcGameObject, 100);
        }
    }

    // --- STEP 6: TUTORIAL UI KOIN (POJOK KANAN ATAS) ---
    private IEnumerator TriggerStep6Routine()
    {
        // 1. Resume gameplay selama 1 detik setelah Step 5 diklik
        ResumeBetweenSteps();

        yield return new WaitForSeconds(1f);

        // 2. Freeze game kembali & set Step 6
        Time.timeScale = 0f;
        isTutorialActive = true;
        tutorialStep = 6;

        // 3. Reset All & tampilkan Overlay Hitam
        ResetAllElements();
        tutorialPanel.SetActive(true);
        ElevateObject(tutorialPanel, 90);

        // 4. Tampilkan Teks Step 6 (Memakai slot textkoin)
        if (textkoin != null) textkoin.SetActive(true);

        // 5. Tampilkan Highlight UI Koin Kanan Atas
        if (highlightUIKoin != null)
        {
            highlightUIKoin.SetActive(true);
            ElevateObject(highlightUIKoin, 100);
            ElevateObject(CoinText, 102);
        }
    }

    private void ResetAllElements()
    {
        // Matikan seluruh child GameObject di dalam TutorPanel
        if (tutorialPanel != null)
        {
            foreach (Transform child in tutorialPanel.transform)
            {
                child.gameObject.SetActive(false);
            }
        }

        if (textindikator != null) textindikator.SetActive(false);
        if (textdragndrop != null) textdragndrop.SetActive(false);
        if (textwaktu != null) textwaktu.SetActive(false);
        if (textkeluartoilet != null) textkeluartoilet.SetActive(false);
        if (textkoin != null) textkoin.SetActive(false);

        if (highlightFrame != null) highlightFrame.SetActive(false);
        if (highlightNPC != null) highlightNPC.SetActive(false);
        if (highlightToilet != null) highlightToilet.SetActive(false);
        if (guideLine != null) guideLine.SetActive(false);
        if (highlightToiletbar != null) highlightToiletbar.SetActive(false);
        if (highlightKeluarToilet != null) highlightKeluarToilet.SetActive(false);
        if (highlightUIKoin != null) highlightUIKoin.SetActive(false);
    }

    private void ElevateObject(GameObject obj, int sortingOrder)
    {
        if (obj == null) return;

        Canvas canvas = obj.GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = obj.AddComponent<Canvas>();
        }

        GraphicRaycaster raycaster = obj.GetComponent<GraphicRaycaster>();
        if (raycaster == null)
        {
            obj.AddComponent<GraphicRaycaster>();
        }

        elevatedCanvases.Add((canvas, canvas.sortingOrder));
        canvas.overrideSorting = true;
        canvas.sortingOrder = sortingOrder;
    }

    private void ClearElevatedCanvases()
    {
        foreach (var item in elevatedCanvases)
        {
            if (item.canvas != null)
            {
                item.canvas.overrideSorting = false;
                item.canvas.sortingOrder = item.oldOrder;
            }
        }
        elevatedCanvases.Clear();
    }

    private void EndFullTutorial()
    {
        ResetAllElements();
        ClearElevatedCanvases();

        tutorialPanel.SetActive(false);
        isTutorialActive = false;
        tutorialStep = 0;
        Time.timeScale = 1f;

        if (QueueManager.Instance != null)
        {
            QueueManager.Instance.SelesaiTutorialMode();
        }
    }
}