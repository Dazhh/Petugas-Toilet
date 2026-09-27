using UnityEngine;
using TMPro; // Gunakan ini jika pakai TextMeshPro 

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI coinText; // Ganti ke 'Text' jika tidak pakai TMP

    [Header("Coin Data")]
    private int currentCoins = 0;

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