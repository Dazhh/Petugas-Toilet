using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopSceneUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI coinText; // Menampilkan koin dari skrip teman kamu
    
    [Header("Item Buttons")]
    public Button buyPompaButton;
    public Button buyPelButton;

    private void Start()
    {
        // Pasang listener pada tombol beli
        if (buyPompaButton != null)
            buyPompaButton.onClick.AddListener(OnBuyPompaClicked);

        if (buyPelButton != null)
            buyPelButton.onClick.AddListener(OnBuyPelClicked);
    }

    // Fungsi saat tombol Beli Pompa Toilet diklik
    public void OnBuyPompaClicked()
    {
        Debug.Log("Tombol Beli Pompa Toilet Diklik!");
        // Teman kamu nanti bisa memasukkan fungsi pemotongan koin di sini
    }

    // Fungsi saat tombol Beli Kain Pel diklik
    public void OnBuyPelClicked()
    {
        Debug.Log("Tombol Beli Kain Pel Diklik!");
        // Teman kamu nanti bisa memasukkan fungsi pemotongan koin di sini
    }
}