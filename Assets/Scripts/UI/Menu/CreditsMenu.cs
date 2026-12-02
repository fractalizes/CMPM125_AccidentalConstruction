using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsMenu : MonoBehaviour
{
    public void ReturnMainMenu()
        => SceneManager.LoadScene("MainMenu");
}
