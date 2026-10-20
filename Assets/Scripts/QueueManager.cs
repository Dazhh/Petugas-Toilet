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

    [Header("Pengaturan Auto Spawn")]
    [SerializeField] private bool autoSpawnEnabled = true; // Centang di Inspector untuk aktifkan spawn otomatis
    [SerializeField] private float minSpawnInterval = 5f;  // Jeda minimal (5 detik)
    [SerializeField] private float maxSpawnInterval = 10f; // Jeda maksimal (10 detik)

    [Header("Setup Antrean")]
    public List<RectTransform> queueSlots = new List<RectTransform>();

    private List<GameObject> activeNPCs = new List<GameObject>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // Jalankan loop Coroutine auto spawn saat game dimulai
        if (autoSpawnEnabled)
        {
            StartCoroutine(AutoSpawnRoutine());
        }
    }

    // Coroutine untuk menghitung jeda acak 5-10 detik secara terus-menerus
    private IEnumerator AutoSpawnRoutine()
    {
        while (autoSpawnEnabled)
        {
            // Ambil jeda acak antara 5 sampai 10 detik
            float randomDelay = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(randomDelay);

            // Coba spawn NPC jika antrean belum penuh
            SpawnNPC();
        }
    }

    // Di dalam fungsi SpawnNPC() pada QueueManager.cs:
    public void SpawnNPC()
    {
        // Cek dulu apakah hari sudah selesai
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

    // Fungsi untuk mengontrol auto spawn dari luar
    public void SetAutoSpawn(bool enable)
    {
        autoSpawnEnabled = enable;
        if (!enable)
        {
            StopAllCoroutines(); // Hentikan coroutine auto spawn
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