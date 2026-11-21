using UnityEngine;
using UnityEngine.UI;

public class NPCPatience : MonoBehaviour
{
    [Header("Pengaturan Waktu")]
    public float durasiMaksimal = 10f;
    [SerializeField] private float sisaWaktu;

    [Header("UI Visual")]
    public Slider patienceBar;

    // Status NPC
    [HideInInspector] public bool sedangDiDrag = false;
    private bool sudahDilayani = false;
    private bool sudahMarah = false;

    private Image npcImage;
    private NPCMovement movementScript;

    void Start()
    {
        sisaWaktu = durasiMaksimal;

        npcImage = GetComponent<Image>();
        movementScript = GetComponent<NPCMovement>();

        // Sinkronisasi nilai Slider di awal
        if (patienceBar != null)
        {
            patienceBar.maxValue = durasiMaksimal;
            patienceBar.value = durasiMaksimal;
        }
    }

    void Update()
    {
        // Timer berjalan hanya jika NPC belum dilayani, tidak di-drag, dan belum marah
        if (!sudahDilayani && !sudahMarah && !sedangDiDrag)
        {
            sisaWaktu -= Time.deltaTime;

            if (patienceBar != null)
            {
                patienceBar.value = sisaWaktu;
            }

            if (sisaWaktu <= 0)
            {
                MarahDanPergi();
            }
        }
    }

    // Nama fungsi ini sudah disamakan kembali agar tidak error di ToiletDropTarget.cs
    public void SuksesMasukToilet()
    {
        sudahDilayani = true;
        if (patienceBar != null)
        {
            patienceBar.gameObject.SetActive(false);
        }
    }

    // Fungsi ini dikembalikan agar tidak error di NPCDragHandler.cs
    public void SetStatusDrag(bool status)
    {
        sedangDiDrag = status;
    }

    private void MarahDanPergi()
    {
        if (sudahMarah) return;

        sudahMarah = true;
        Debug.Log(gameObject.name + " marah!");

        if (Day1CompletedLayer.Instance != null)
        {
            Day1CompletedLayer.Instance.CatatGagalAtauBocor();
        }

        if (patienceBar != null)
        {
            patienceBar.gameObject.SetActive(false);
        }

        if (npcImage != null)
        {
            npcImage.color = new Color(0.8f, 0f, 0f);
        }

        if (movementScript != null)
        {
            movementScript.Pergi();
        }

        Destroy(gameObject, 3f);
    }
}