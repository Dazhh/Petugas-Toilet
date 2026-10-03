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

    public void SpawnNPC()
    {
        if (npcPrefabs == null || npcPrefabs.Count == 0 || spawnPoint == null || queueSlots == null || queueSlots.Count == 0)
        {
            Debug.LogWarning("Setup QueueManager belum lengkap! Cek Inspector.");
            return;
        }

        // Cek apakah antrean sudah penuh
        if (activeNPCs.Count >= queueSlots.Count)
        {
            Debug.Log("Antrean penuh! Menunggu slot kosong...");
            return;
        }

        // 1. Pilih 1 Prefab NPC secara acak dari daftar
        int randomIndex = Random.Range(0, npcPrefabs.Count);
        GameObject selectedPrefab = npcPrefabs[randomIndex];

        if (selectedPrefab == null) return;

        // 2. Spawn NPC ke dalam DynamicNPCContainer
        Transform parentTarget = dynamicNPCContainer != null ? dynamicNPCContainer : transform;
        GameObject newNPC = Instantiate(selectedPrefab, spawnPoint.position, Quaternion.identity, parentTarget);

        // 3. Paksa jadi anak paling bawah di Hierarchy agar dirender PALING DEPAN
        newNPC.transform.SetAsLastSibling();

        // 4. Reset Skala & Posisi Z Lokal tepat ke 0
        newNPC.transform.localScale = Vector3.one;
        RectTransform npcRect = newNPC.GetComponent<RectTransform>();
        if (npcRect != null)
        {
            npcRect.anchoredPosition3D = new Vector3(npcRect.anchoredPosition.x, npcRect.anchoredPosition.y, 0f);
        }

        // 5. Pastikan Alpha CanvasGroup = 1 (Tampak)
        CanvasGroup canvasGroup = newNPC.GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
        }

        activeNPCs.Add(newNPC);
        UpdateQueuePositions();

        Debug.Log($"[Auto Spawn] NPC {selectedPrefab.name} muncul di antrean!");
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