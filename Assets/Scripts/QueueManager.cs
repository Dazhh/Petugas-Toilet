using System.Collections.Generic;
using UnityEngine;

public class QueueManager : MonoBehaviour
{
    public static QueueManager Instance;

    [Header("Setup Container & Spawn")]
    public Transform dynamicNPCContainer; // Masukkan DynamicNPCContainer ke slot ini!
    public Transform spawnPoint;
    public GameObject npcPrefab;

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
        if (npcPrefab == null || spawnPoint == null || queueSlots == null || queueSlots.Count == 0) return;

        if (activeNPCs.Count >= queueSlots.Count)
        {
            Debug.LogWarning("Antrean penuh!");
            return;
        }

        // 1. Spawn NPC sebagai anak dari DynamicNPCContainer
        Transform parentTarget = dynamicNPCContainer != null ? dynamicNPCContainer : transform;
        GameObject newNPC = Instantiate(npcPrefab, spawnPoint.position, Quaternion.identity, parentTarget);

        // 2. Paksa jadi urutan paling bawah di bawah container (Render Paling Depan)
        newNPC.transform.SetAsLastSibling();

        // 3. Reset Skala & Posisi Z Lokal tepat ke 0
        newNPC.transform.localScale = Vector3.one;
        RectTransform npcRect = newNPC.GetComponent<RectTransform>();
        if (npcRect != null)
        {
            npcRect.anchoredPosition3D = new Vector3(npcRect.anchoredPosition.x, npcRect.anchoredPosition.y, 0f);
        }

        // 4. Pastikan Alpha CanvasGroup = 1 (Tampak)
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
            // 1. Hapus NPC yang masuk toilet dari list aktif
            activeNPCs.Remove(npc);

            // 2. Panggil update posisi agar NPC index ke-1 maju ke slot 0, index ke-2 maju ke slot 1, dst.
            UpdateQueuePositions();

            Debug.Log($"NPC dihapus dari antrean. Sisa antrean: {activeNPCs.Count}");
        }
    }
}