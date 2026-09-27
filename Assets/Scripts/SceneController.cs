using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    // Fungsi untuk berpindah ke Scene Shop
    public void GoToShop()
    {
        SceneManager.LoadScene("Shop"); // Pastikan nama scene sesuai
    }
}