using System.Collections.Generic;
using UnityEngine;

public class QueueManager : MonoBehaviour
{
    public static QueueManager Instance;

    [Header("Setup Container & Spawn")]
    public Transform dynamicNPCContainer;
    public Transform spawnPoint;

    // GANTI: Dari GameObject biasa jadi List/Array Prefab NPC
    [Header("Daftar Prefab NPC")]
    public List<GameObject> npcPrefabs = new List<GameObject>();

    [Header("Setup Antrean")]
    public List<RectTransform> queueSlots = new List<RectTransform>();

    private List<GameObject> activeNPCs = new List<GameObject>();

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnNPC();
        }
    }

    public void SpawnNPC()
    {
        // Validasi: Cek apakah daftar npcPrefabs kosong atau tidak
        if (npcPrefabs == null || npcPrefabs.Count == 0 || spawnPoint == null || queueSlots == null || queueSlots.Count == 0)
        {
            Debug.LogWarning("Setup QueueManager belum lengkap! Cek Inspector.");
            return;
        }

        if (activeNPCs.Count >= queueSlots.Count)
        {
            Debug.LogWarning("Antrean penuh!");
            return;
        }

        // 1. Pilih 1 Prefab NPC secara acak dari daftar (Random Spawn)
        int randomIndex = Random.Range(0, npcPrefabs.Count);
        GameObject selectedPrefab = npcPrefabs[randomIndex];

        // 2. Spawn NPC pilihan acak ke dalam DynamicNPCContainer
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