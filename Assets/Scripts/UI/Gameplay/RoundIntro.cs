using System.Collections;
using TMPro;
using UnityEngine;

// ava - this is the script that shows a big 3, 2, 1, at the start of every round and holds the game still until GO
public class RoundIntro : MonoBehaviour
{
    [Header("[References]")]
    [SerializeField] private TMP_Text countdownText;

    [Header("[Settings]")]
    [SerializeField] private float secondsPerWord = 0.8f;
    [SerializeField] private float popScale = 1.6f; //number size pre shrink

    private void Awake()
    {
        GameEvents.StructureChosen += OnStructureChosen;
        countdownText.text = "";
    }

    private void OnDestroy()
    {
        GameEvents.StructureChosen -= OnStructureChosen;
    }

    private void OnStructureChosen(structurePattern structure)
    {
        StopAllCoroutines();
        StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        countdownText.gameObject.SetActive(true);
        GameStateManager.Instance.state = GameStateManager.GameState.Intermission;

        yield return ShowWord("3");
        yield return ShowWord("2");
        yield return ShowWord("1");

        GameStateManager.Instance.state = GameStateManager.GameState.Play;
        yield return ShowWord("GO!!");
        countdownText.text = "";
        //Branson 11/29 - turn off object so it doesnt block the rest of the UI
        // ava ^ thank u
        countdownText.gameObject.SetActive(false);
    }

    private IEnumerator ShowWord(string word)
    {
        countdownText.text = word;
        float timePassed = 0f;

        while (timePassed < secondsPerWord)
        {
            timePassed += Time.deltaTime;
            float t = timePassed / secondsPerWord; //0 to 1 transition good
            float scale = Mathf.Lerp(popScale, 1f, t);
            countdownText.transform.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }
    }
}