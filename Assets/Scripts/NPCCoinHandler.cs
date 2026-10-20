using UnityEngine;
using UnityEngine.EventSystems; 
using System.Collections;

public class NPCCoinHandler : MonoBehaviour, IPointerClickHandler
{
    [Header("UI Reference")]
    public GameObject ikonKoin; 

    private int koinDidapat = 0;
    private CanvasGroup canvasGroup;
    private bool bisaDiambil = false; 
    private bool sudahDiambil = false;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        
        if (ikonKoin != null)
        {
            ikonKoin.SetActive(false); 
        }
    }

    public void TampilkanKoin(int jumlah)
    {
        koinDidapat = jumlah;
        bisaDiambil = true; 
        
        if (ikonKoin != null)
        {
            ikonKoin.SetActive(true); 
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (bisaDiambil && !sudahDiambil)
        {
            AmbilKoin();
        }
    }

    private void AmbilKoin()
    {
        sudahDiambil = true;
        bisaDiambil = false; 

        // 1. Tambah uang
        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.AddCoins(koinDidapat);
        }

        // 2. Sembunyikan gambar koin
        if (ikonKoin != null)
        {
            ikonKoin.SetActive(false);
        }

        // 3. Suruh NPC berhenti berjalan
        NPCMovement movement = GetComponent<NPCMovement>();
        if (movement != null)
        {
            movement.HentikanPergerakan();
        }

        // 4. Memudar dan hancur
        StartCoroutine(FadeOutDanHancur());
    }

    private IEnumerator FadeOutDanHancur()
    {
        float kecepatanFade = 2f; 

        while (canvasGroup != null && canvasGroup.alpha > 0f)
        {
            canvasGroup.alpha -= Time.deltaTime * kecepatanFade;
            yield return null; 
        }

        Destroy(gameObject);
    }
}