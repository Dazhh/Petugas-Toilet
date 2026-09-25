using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ToiletDropTarget : MonoBehaviour, IDropHandler
{
    [Header("UI & Visual Settings")]
    [SerializeField] private Image stallImage;
    [SerializeField] private Sprite openDoorSprite;   // Masukkan Sprite Pintu Terbuka
    [SerializeField] private Sprite closedDoorSprite; // Masukkan Sprite Pintu Tertutup

    [Header("State Status")]
    [SerializeField] private bool isOccupied = false;
    [SerializeField] private bool isDirty = false;

    private void Awake()
    {
        if (stallImage == null)
        {
            stallImage = GetComponent<Image>();
        }
    }

    private void Start()
    {
        if (stallImage != null && openDoorSprite != null)
        {
            stallImage.sprite = openDoorSprite;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            if (!isOccupied && !isDirty)
            {
                GameObject npc = eventData.pointerDrag;

                // 1. Pindahkan parent ke bilik ini
                npc.transform.SetParent(transform);
                npc.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

                // 2. Tandai bilik terisi
                isOccupied = true;

                // Hapus NPC dari data antrean QueueManager & pemicu pergeseran antrean
                if (QueueManager.Instance != null)
                {
                    QueueManager.Instance.RemoveNPC(npc);
                }

                // 3. Ganti visual bilik ke Pintu Tertutup
                if (stallImage != null && closedDoorSprite != null)
                {
                    stallImage.sprite = closedDoorSprite;
                }

                // 4. Kunci drag handler NPC
                NPCDragHandler dragHandler = npc.GetComponent<NPCDragHandler>();
                if (dragHandler != null)
                {
                    dragHandler.enabled = false;
                }

                // --- INTEGRASI NPCPatience ---
                // Matikan timer kesabaran karena NPC sudah berhasil dilayani
                NPCPatience kesabaran = npc.GetComponent<NPCPatience>();
                if (kesabaran != null)
                {
                    kesabaran.SuksesMasukToilet();
                }
                // -----------------------------

                // 5. Sembunyikan visual NPC
                CanvasGroup canvasGroup = npc.GetComponent<CanvasGroup>();
                if (canvasGroup != null)
                {
                    canvasGroup.alpha = 0f;
                    canvasGroup.blocksRaycasts = false;
                }
            }
        }
    }

    public void ResetStall(GameObject npc)
    {
        isOccupied = false;

        if (stallImage != null && openDoorSprite != null)
        {
            stallImage.sprite = openDoorSprite;
        }

        if (npc != null)
        {
            CanvasGroup canvasGroup = npc.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.blocksRaycasts = true;
            }

            NPCDragHandler dragHandler = npc.GetComponent<NPCDragHandler>();
            if (dragHandler != null)
            {
                dragHandler.enabled = true;
            }
            
            // Opsional: Jika NPC keluar dari toilet dan butuh di-drag lagi, 
            // kamu mungkin perlu me-reset status kesabarannya di sini.
        }
    }
}