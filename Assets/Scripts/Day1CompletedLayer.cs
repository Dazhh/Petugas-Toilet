using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class Day1CompletedLayer : MonoBehaviour
{
    public static Day1CompletedLayer Instance { get; private set; }

    [Header("1. Pengaturan Waktu & Layer")]
    [SerializeField] private GameObject winLayerObject;
    [Tooltip("Centang jika ingin Day1CompletedLayer menghitung timer sendiri (biarkan OFF jika diatur oleh DayManager)")]
    [SerializeField] private bool useOwnTimer = false;
    [SerializeField] private float dayDuration = 180f;
    [SerializeField] private Slider dayProgressBar;
    [SerializeField] private bool pauseWhenComplete = true;
    [SerializeField] private bool pauseTimerDuringTutorial = false;

    [Header("2. Referensi Teks di Layer (TMP)")]
    [Tooltip("Isi dengan 1 objek TMP di tengah layer untuk menampilkan semua hasil sekaligus")]
    [SerializeField] private TextMeshProUGUI ringkasanTengahText;
    [SerializeField] private TextMeshProUGUI pemasukanText;
    [SerializeField] private TextMeshProUGUI berhasilText;
    [SerializeField] private TextMeshProUGUI gagalText;
    [SerializeField] private TextMeshProUGUI kepuasanText;

    [Header("3. Tombol Aksi")]
    [SerializeField] private Button lanjutHari2Button;
    [SerializeField] private Button closeButton;
    [SerializeField] private string nextSceneName = "Day2";

    [Header("4. Data Perolehan Pemain (Otomatis)")]
    [SerializeField] private int totalPemasukan = 0;
    [SerializeField] private int pengunjungBerhasil = 0;
    [SerializeField] private int pengunjungGagalBocor = 0;
    [SerializeField] private float timerBerjalan = 0f;

    public bool SudahSelesai { get; private set; } = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        ResetDataDay1();
        RapikanLayoutRingkasanTengah();

        if (winLayerObject != null)
            winLayerObject.SetActive(false);

        if (lanjutHari2Button != null)
            lanjutHari2Button.onClick.AddListener(LanjutKeHariBerikutnya);

        if (closeButton != null)
            closeButton.onClick.AddListener(TutupLayer);
    }

    private void RapikanLayoutRingkasanTengah()
    {
        if (ringkasanTengahText == null) return;

        RectTransform rt = ringkasanTengahText.rectTransform;
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, -190f);
        rt.sizeDelta = new Vector2(520f, 260f);

        ringkasanTengahText.alignment = TextAlignmentOptions.Center;
        ringkasanTengahText.textWrappingMode = TextWrappingModes.NoWrap;
        ringkasanTengahText.lineSpacing = 22f;
    }

    private void Update()
    {
        if (SudahSelesai || !useOwnTimer) return;

        if (pauseTimerDuringTutorial && Day1IntroController.Instance != null && Day1IntroController.Instance.IsTutorialActive)
            return;

        timerBerjalan += Time.deltaTime;

        if (dayProgressBar != null)
            dayProgressBar.value = Mathf.Clamp01(timerBerjalan / dayDuration);

        if (timerBerjalan >= dayDuration)
        {
            TampilkanDay1Completed();
        }
    }

    public void CatatBerhasilBoker(int koinDidapat)
    {
        if (SudahSelesai) return;
        pengunjungBerhasil++;
        totalPemasukan += Mathf.Max(0, koinDidapat);
    }

    public void CatatGagalAtauBocor()
    {
        if (SudahSelesai) return;
        pengunjungGagalBocor++;
    }

    public void ResetDataDay1()
    {
        Time.timeScale = 1f;
        timerBerjalan = 0f;
        SudahSelesai = false;
        totalPemasukan = 0;
        pengunjungBerhasil = 0;
        pengunjungGagalBocor = 0;

        if (dayProgressBar != null)
            dayProgressBar.value = 0f;
    }

    [ContextMenu("Tes Tampilkan Day 1 Completed")]
    public void TampilkanDay1Completed()
    {
        if (SudahSelesai) return;
        SudahSelesai = true;

        if (dayProgressBar != null)
            dayProgressBar.value = 1f;

        RapikanLayoutRingkasanTengah();
        UpdateTeksStatistik();

        if (winLayerObject != null)
        {
            winLayerObject.SetActive(true);
            winLayerObject.transform.SetAsLastSibling();
        }

        if (pauseWhenComplete)
            Time.timeScale = 0f;
    }

    private void UpdateTeksStatistik()
    {
        int totalPengunjung = pengunjungBerhasil + pengunjungGagalBocor;
        int kepuasanPersen = totalPengunjung > 0
            ? Mathf.RoundToInt(((float)pengunjungBerhasil / totalPengunjung) * 100f)
            : 100;

        string labelPemasukan = $"Pemasukan : +{totalPemasukan}";
        string labelBerhasil = $"Berhasil : {pengunjungBerhasil}";
        string labelGagal = $"Gagal / Bocor : {pengunjungGagalBocor}";
        string labelKepuasan = $"Kepuasan : {kepuasanPersen}%";

        if (ringkasanTengahText != null)
        {
            ringkasanTengahText.text =
                $"{labelPemasukan}\n" +
                $"{labelBerhasil}\n" +
                $"{labelGagal}\n" +
                $"{labelKepuasan}";
        }

        if (pemasukanText != null)
            pemasukanText.text = labelPemasukan;

        if (berhasilText != null)
            berhasilText.text = labelBerhasil;

        if (gagalText != null)
            gagalText.text = labelGagal;

        if (kepuasanText != null)
            kepuasanText.text = labelKepuasan;
    }

    public void LanjutKeHariBerikutnya()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    public void TutupLayer()
    {
        Time.timeScale = 1f;
        if (winLayerObject != null)
            winLayerObject.SetActive(false);
    }
}