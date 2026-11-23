using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QueueManager : MonoBehaviour
{
    public static QueueManager Instance;

    [Header("Setup Container & Spawn")]
    public Transform dynamicNPCContainer;
    public Transform spawnPoint;

    [Header("Daftar Prefab NPC")]
    public List<GameObject> npcPrefabs = new List<GameObject>();

    [Header("Pengaturan Waktu Muncul NPC (Inspector)")]
    [SerializeField] private bool autoSpawnEnabled = true;
    [Tooltip("Jeda minimal (detik) antar kedatangan NPC saat gameplay normal.")]
    [SerializeField] private float minSpawnInterval = 5f;
    [Tooltip("Jeda maksimal (detik) antar kedatangan NPC saat gameplay normal.")]
    [SerializeField] private float maxSpawnInterval = 5f;
    [Tooltip("Jeda waktu (detik) munculnya NPC ke-3 setelah toilet kotor di Step 8.")]
    [SerializeField] private float delaySpawnSetelahStep8 = 5f;
    [Tooltip("Jeda waktu (detik) munculnya NPC normal pertama setelah Step 18 selesai.")]
    [SerializeField] private float delaySpawnSetelahTutorial = 5f;

    [Header("Mode Tutorial Day 1")]
    [SerializeField] private bool isTutorialMode = true; // Kunci spawn acak selama mode tutorial aktif

    [Header("Setup Antrean")]
    public List<RectTransform> queueSlots = new List<RectTransform>();

    [Header("Tutorial Day 1 Reference")]
    [SerializeField] private Day1IntroController day1IntroController;
    private bool hasTriggeredDay1Tutorial = false;

    private List<GameObject> activeNPCs = new List<GameObject>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (autoSpawnEnabled)
        {
            StartCoroutine(AutoSpawnRoutine());
        }
    }

    private IEnumerator AutoSpawnRoutine()
    {
        while (autoSpawnEnabled)
        {
            // TAHAN AUTO SPAWN SELAMA MODE TUTORIAL / UJI COBA AKTIF
            while (isTutorialMode)
            {
                yield return null;
            }

            float minDelay = Mathf.Max(0.1f, minSpawnInterval);
            float maxDelay = Mathf.Max(minDelay, maxSpawnInterval);
            float randomDelay = Random.Range(minDelay, maxDelay);

            yield return new WaitForSeconds(randomDelay);

            if (isTutorialMode) continue;

            SpawnNPC();
        }
    }

    public void SpawnNPCKhususTutorial()
    {
        if (activeNPCs.Count == 0)
        {
            SpawnNPC();
        }
    }

    public void SpawnNPC()
    {
        if (DayManager.Instance != null && DayManager.Instance.IsDayEnded())
        {
            return;
        }

        if (npcPrefabs == null || npcPrefabs.Count == 0 || spawnPoint == null || queueSlots == null || queueSlots.Count == 0) return;

        if (activeNPCs.Count >= queueSlots.Count) return;

        int randomIndex = Random.Range(0, npcPrefabs.Count);
        GameObject selectedPrefab = npcPrefabs[randomIndex];
        if (selectedPrefab == null) return;

        Transform parentTarget = dynamicNPCContainer != null ? dynamicNPCContainer : transform;
        GameObject newNPC = Instantiate(selectedPrefab, spawnPoint.position, Quaternion.identity, parentTarget);

        newNPC.transform.SetAsLastSibling();
        newNPC.transform.localScale = Vector3.one;

        RectTransform npcRect = newNPC.GetComponent<RectTransform>();
        if (npcRect != null)
        {
            npcRect.anchoredPosition3D = new Vector3(npcRect.anchoredPosition.x, npcRect.anchoredPosition.y, 0f);
        }

        CanvasGroup canvasGroup = newNPC.GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
        }

        activeNPCs.Add(newNPC);
        UpdateQueuePositions();
    }

    public void TriggerTutorialIfFirstNPC(GameObject npc)
    {
        if (!hasTriggeredDay1Tutorial && day1IntroController != null)
        {
            hasTriggeredDay1Tutorial = true;
            day1IntroController.ShowPatienceBarTutorial(npc);
        }
        else if (day1IntroController != null)
        {
            // Pemicu Step 8 saat NPC kedua sampai di slot antrean
            day1IntroController.TriggerDayProgressTutorialIfReady();

            // Pemicu Step 10 saat NPC ke-3 sampai di Slot 1 antrean
            day1IntroController.TriggerStep10TutorialIfReady();
        }
    }

    public void SpawnSatuNPCSajaSetelahStep8(float customDelay = -1f)
    {
        float delayToUse = customDelay >= 0f ? customDelay : delaySpawnSetelahStep8;
        StartCoroutine(SpawnSatuNPCDelayedRoutine(delayToUse));
    }

    private IEnumerator SpawnSatuNPCDelayedRoutine(float delay)
    {
        isTutorialMode = true;

        yield return new WaitForSeconds(delay);

        SpawnNPC();
    }

    // --- SPAWNING NORMAL SETELAH TUTORIAL (STEP 18) SELESAI ---
    public void StartNormalSpawning(float customDelay = -1f)
    {
        float delayToUse = customDelay >= 0f ? customDelay : delaySpawnSetelahTutorial;
        StartCoroutine(StartNormalSpawningRoutine(delayToUse));
    }

    private IEnumerator StartNormalSpawningRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);

        isTutorialMode = false;

        if (activeNPCs.Count < queueSlots.Count)
        {
            SpawnNPC();
        }
    }

    public void SelesaiTutorialMode()
    {
        isTutorialMode = false;
    }

    public void SetAutoSpawn(bool enable)
    {
        autoSpawnEnabled = enable;
        if (!enable)
        {
            StopAllCoroutines();
        }
        else
        {
            StartCoroutine(AutoSpawnRoutine());
        }
    }

    public void UpdateQueuePositions()
    {
        for (int i = 0; i < activeNPCs.Count; i++)
        {
            if (activeNPCs[i] != null)
            {
                NPCMovement movement = activeNPCs[i].GetComponent<NPCMovement>();
                if (movement != null)
                {
                    movement.SetTarget(queueSlots[i]);
                }
            }
        }
    }

    public void RemoveNPC(GameObject npc)
    {
        if (activeNPCs.Contains(npc))
        {
            activeNPCs.Remove(npc);
            UpdateQueuePositions();
        }
    }
}