using UnityEngine;

public class ArtizarData : MonoBehaviour
{
    [Header("NPC Basic Stats")]
    public string npcName = "Artizar";

    [Header("Toilet Behavior")]
    public float poopDuration = 5f; // Durasi boker spesifik untuk tipe Artizar ini
    //public int coinsPaid = 10;      // Pembayaran setelah selesai boker (opsional untuk fitur ekonomi)

    // Kamu bisa tambah variabel behavior lain di sini nantinya (misal: patienceTime, walkSpeed, dll)
}