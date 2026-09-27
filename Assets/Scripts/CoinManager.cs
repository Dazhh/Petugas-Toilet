using UnityEngine;
using TMPro; // Gunakan ini jika pakai TextMeshPro 

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI coinText; // Ganti ke 'Text' jika tidak pakai TMP

    [Header("Coin Data")]
    private int currentCoins = 100;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

public bool DeductCoins(int amount)
    {
        // Cek apakah koin cukup
        if (currentCoins >= amount)
        {
            currentCoins -= amount;
            UpdateCoinUI();
            Debug.Log($"Koin berkurang {amount}! Sisa Koin: {currentCoins}");
            return true; // Transaksi berhasil
        }
        else
        {
            Debug.LogWarning($"Koin tidak cukup! Butuh: {amount}, Koin saat ini: {currentCoins}");
            return false; // Transaksi gagal
        }
    }
    private void Start()
    {
        UpdateCoinUI();
    }

    public void AddCoins(int amount)
    {
        currentCoins += amount;
        UpdateCoinUI();
        Debug.Log($"Koin bertambah {amount}! Total Koin: {currentCoins}");
    }

    private void UpdateCoinUI()
    {
        if (coinText != null)
        {
            coinText.text = $"Coins: {currentCoins}";
        }
    }

    public int GetCurrentCoins()
    {
        return currentCoins;
    }
}