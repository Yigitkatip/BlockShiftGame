using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        Time.timeScale = 1f;               // oyunu dondurduysan geri açar
        SceneManager.LoadScene("Game");    // sahne adın "Game" olmalı
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}





