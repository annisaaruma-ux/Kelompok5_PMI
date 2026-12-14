using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string sceneMenuUtama = "MainMenu";

    public void BukaScene(string namaScene)
    {
        if (string.IsNullOrWhiteSpace(namaScene))
        {
            Debug.LogWarning("[MainMenuController] Nama scene kosong.");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(namaScene);
    }

    public void KembaliKeMenuUtama()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneMenuUtama);
    }

    public void KeluarGame()
    {
        Application.Quit();
        Debug.Log("[MainMenuController] Keluar dari game.");
    }
}