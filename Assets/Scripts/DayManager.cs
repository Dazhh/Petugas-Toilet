using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DayManager : MonoBehaviour
{
    public static DayManager Instance;

    [Header("Pengaturan Durasi Hari")]
    [Tooltip("Durasi 1 hari dalam detik (misal: 60 = 1 menit, 180 = 3 menit)")]
    [SerializeField] private float dayDurationInSeconds = 60f;
    private float currentDayTimer = 0f;

    [Header("UI Progress Bar")]
    [SerializeField] private Slider dayProgressBar;
    [SerializeField] private TextMeshProUGUI dayText;

    [Header("State Status")]
    private int currentDay = 1;
    private bool isDayActive = false;
    private bool isDayEnded = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        StartNewDay();
    }

    private void Update()
    {
        if (!isDayActive || isDayEnded) return;

        // 1. Tambahkan timer secara kontinu tiap frame
        currentDayTimer += Time.deltaTime;

        // 2. Update nilai Slider secara realtime (Smooth terus jalan tanpa henti)
        if (dayProgressBar != null)
        {
            dayProgressBar.value = Mathf.Clamp01(currentDayTimer / dayDurationInSeconds);
        }

        // 3. Cek jika durasi hari sudah habis (Bar Penuh)
        if (currentDayTimer >= dayDurationInSeconds)
        {
            EndDaySpawning();
        }
    }

    public void StartNewDay()
    {
        currentDayTimer = 0f;
        isDayActive = true;
        isDayEnded = false;

        if (dayProgressBar != null)
        {
            dayProgressBar.minValue = 0f;
            dayProgressBar.maxValue = 1f; // Pakai persentase 0 sampai 1
            dayProgressBar.value = 0f;
        }

        if (dayText != null)
        {
            dayText.text = $"Day {currentDay}";
        }

        Debug.Log($"[DAY MANAGER] Hari ke-{currentDay} Dimulai! Durasi: {dayDurationInSeconds} Detik.");
    }

    private void EndDaySpawning()
    {
        isDayActive = false;
        isDayEnded = true;

        if (dayProgressBar != null)
        {
            dayProgressBar.value = 1f;
        }

        Debug.LogWarning($"[DAY MANAGER] Shift Hari ke-{currentDay} SELESAI! Menghentikan Spawn NPC.");

        // Matikan spawning di QueueManager
        if (QueueManager.Instance != null)
        {
            QueueManager.Instance.SetAutoSpawn(false);
        }

        // Tampilkan layer summary & pause game saat hari selesai
        if (Day1CompletedLayer.Instance != null)
        {
            Day1CompletedLayer.Instance.TampilkanDay1Completed();
        }
    }

    public bool IsDayEnded()
    {
        return isDayEnded;
    }

    public int GetCurrentDay()
    {
        return currentDay;
    }
}