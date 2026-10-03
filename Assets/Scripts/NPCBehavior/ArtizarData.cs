using UnityEngine;

public class ArtizarData : MonoBehaviour
{
    [Header("NPC Basic Stats")]
    public string npcName = "Artizar";

    [Header("Toilet Behavior")]
    public float poopDuration = 5f; // Durasi boker
    public int coinsPaid = 1;       // Imbalan koin

    [Header("Toilet Damage")]
    public float dirtDamage = 50f;  // Berapa % ketahanan toilet yang berkurang setelah NPC ini boker
}