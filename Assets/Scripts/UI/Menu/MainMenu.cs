using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
        => SceneManager.LoadScene("Prototype");

    public void QuitGame()
        => Application.Quit();
}
