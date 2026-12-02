using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] CameraController cameraController;

    private CanvasGroup pauseScreen;
    private InputAction pauseButton;

    private bool isPaused;
    private bool roundOver = false;

    private void Awake()
    {
        pauseScreen = GetComponent<CanvasGroup>();
        pauseButton = InputSystem.actions.FindAction("Menu");
        GameEvents.onRoundEnd += SetRoundOver;
    }

    private void OnDestroy()
    {
        GameEvents.onRoundEnd -= SetRoundOver;
        cameraController.changeCamState(false);
        Time.timeScale = 1f;
    }

    private void Start()
    {
        SetPause(false);
    }

    private void OnEnable()
        => pauseButton.started += OnPauseStarted;

    private void OnDisable()
        => pauseButton.started -= OnPauseStarted;

    private void OnPauseStarted(InputAction.CallbackContext context)
        => SetPause(!isPaused);

    private void SetRoundOver()
        => roundOver = true;

    private void SetPause(bool paused)
    {
        if (roundOver) return;

        isPaused = paused;
        Time.timeScale = isPaused ? 0f : 1f;
        cameraController.changeCamState(!isPaused);
        pauseScreen.interactable = pauseScreen.blocksRaycasts = isPaused;
        pauseScreen.alpha = isPaused ? 1f : 0f;
    }

    public void ResumeGame()
        => SetPause(false);

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
