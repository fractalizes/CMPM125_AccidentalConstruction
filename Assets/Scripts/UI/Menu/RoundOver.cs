using UnityEngine;
using UnityEngine.SceneManagement;

public class RoundOver : MonoBehaviour
{
    [SerializeField] CameraController cameraController;

    private CanvasGroup roundOverGroup;

    private void Awake()
    {
        roundOverGroup = GetComponent<CanvasGroup>();
        GameEvents.onRoundStart += RemoveRoundOverMenu;
        GameEvents.onRoundEnd += DisplayRoundOverMenu;
    }

    private void OnDestroy()
    {
        GameEvents.onRoundStart -= RemoveRoundOverMenu;
        GameEvents.onRoundEnd -= DisplayRoundOverMenu;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        RemoveRoundOverMenu();
    }

    private void RemoveRoundOverMenu()
    {
        roundOverGroup.alpha = 0;
        roundOverGroup.interactable = false;
        roundOverGroup.blocksRaycasts = false;
        cameraController.changeCamState(true);
        Time.timeScale = 1f;
    }

    private void DisplayRoundOverMenu()
    {
        roundOverGroup.alpha = 1;
        roundOverGroup.interactable = true;
        roundOverGroup.blocksRaycasts = true;
        cameraController.changeCamState(false);
        // Time.timeScale = 0f;
    }

    // TODO replace with next round logic!
    public void NextRound()
        //=> SceneManager.LoadSceneAsync("Prototype");
        {Debug.Log("testing!"); SceneManager.LoadSceneAsync("Prototype");}

    public void RestartRound()
        //=> SceneManager.LoadSceneAsync("Prototype");
        {Debug.Log("testing!!!!"); SceneManager.LoadSceneAsync("Prototype");}

    public void QuitGame()
        => Application.Quit();
}
