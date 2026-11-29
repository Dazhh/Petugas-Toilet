using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Pengaturan Ukuran (Pop-Up)")]
    [Tooltip("Skala pembesaran saat kursor menyentuh tombol (1.1 = membesar 10%)")]
    public float hoverScale = 1.1f;
    [Tooltip("Kecepatan transisi animasi membesar/mengecil")]
    public float animationSpeed = 12f;

    [Header("Pengaturan Warna")]
    [Tooltip("Warna tombol saat disorot kursor (agak gelap)")]
    public Color hoverColor = new Color(0.75f, 0.75f, 0.75f, 1f);

    private Vector3 originalScale;
    private Vector3 targetScale;
    private Image buttonImage;
    private Color originalColor;
    private Color targetColor;

    void Awake()
    {
        // Menggunakan Awake agar skala & warna asli langsung tercatat bahkan sebelum objek aktif
        originalScale = transform.localScale;
        targetScale = originalScale;

        buttonImage = GetComponent<Image>();
        if (buttonImage != null)
        {
            originalColor = buttonImage.color;
            targetColor = originalColor;
        }
    }

    void Update()
    {
        // Animasi perubahan ukuran yang mulus (smooth)
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * animationSpeed);

        // Animasi perubahan warna yang mulus
        if (buttonImage != null)
        {
            buttonImage.color = Color.Lerp(buttonImage.color, targetColor, Time.unscaledDeltaTime * animationSpeed);
        }
    }

    // Dipanggil otomatis saat kursor masuk ke area tombol
    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = originalScale * hoverScale;
        targetColor = hoverColor;
    }

    // Dipanggil otomatis saat kursor keluar dari area tombol
    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = originalScale;
        targetColor = originalColor;
    }

    // Reset otomatis saat Settings UI ditutup agar tidak nyangkut membesar/gelap
    void OnDisable()
    {
        transform.localScale = originalScale;
        targetScale = originalScale;
        if (buttonImage != null)
        {
            buttonImage.color = originalColor;
            targetColor = originalColor;
        }
    }
}