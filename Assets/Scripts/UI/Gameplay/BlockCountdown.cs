using System.Collections;
using TMPro;
using UnityEngine;
// ava created file
//https://www.reddit.com/r/Unity3D/comments/1cq4htw/why_script_is_replaced_with_monobehaviour_script/
public class BlockCountdown : MonoBehaviour
{
    [Header("[References]")]
    [SerializeField] private TMP_Text countText;
    [SerializeField] private BarTimer bar;

    [Header("[Settings]")]
    [SerializeField] private Color fullColor = Color.white;
    [SerializeField] private Color emptyColor = Color.red;
    [SerializeField] private float endDelay = 1f;

    [Header("Last Block JUICE")]
    [SerializeField] float slowMoSpeed = 0.25f; // we slowin it downnnn https://discussions.unity.com/t/slowing-down-time/423320
    [SerializeField] float slowMoHold = 0.5f;
    [SerializeField] float slowMoRecover = 0.4f;
    float defaultFixedStep;

    private int totalBlocks = 0;
    private int landedBlocks = 0; //bah
    private bool roundActive = false;
    private bool countdownPlayed = false;



    private void Awake()
    {
        defaultFixedStep = Time.fixedDeltaTime;  //  fixed
        GameEvents.StructureChosen += OnStructureChosen;
        GameEvents.onBlockSpawn += OnBlockLanded;

    }

    private void OnDestroy()
    {
        GameEvents.StructureChosen -= OnStructureChosen;
        GameEvents.onBlockSpawn -= OnBlockLanded;
        SetGameSpeed(1f);
    }

    private void OnStructureChosen(structurePattern structure)
    {
        StopAllCoroutines(); // cancel end of round wait if new round statrted
        totalBlocks = structure.BlockCount; // same numner BlockSpawn uses so the two always agree
        landedBlocks = 0;
        roundActive = true;
        countdownPlayed = false;
        RefreshUI();
    }

    private void OnBlockLanded(GameObject block)
    {
        // i gotta comment here - ava (will do soon 11/28)
        //done
        if (!roundActive) return;
        if (!GameStateManager.Instance.IsState(GameStateManager.GameState.Play)) return;


        landedBlocks = landedBlocks + 1;

        // Kevin. for music countdown
        int blocksLeft = totalBlocks - landedBlocks;
        if (blocksLeft == 1 && !countdownPlayed && roundActive)
        {
            MusicManager.Instance.PlayCountdown();
            countdownPlayed = true;
        }

        RefreshUI();

        if (landedBlocks >= totalBlocks)
        {
            roundActive = false;
            StartCoroutine(FinishRound());
        }
    }

    //coroutine time babyyyyy
    private IEnumerator FinishRound()
    {
        countText.text = "structure is complete FiRE";
        yield return StartCoroutine(SlowMo());
        yield return new WaitForSeconds(endDelay);
        GameEvents.EndRound(); // whole game now know rounds ended
    }
        IEnumerator SlowMo() // https://discussions.unity.com/t/slowing-down-time/423320
    {
        SetGameSpeed(slowMoSpeed); // slow speed
        yield return new WaitForSecondsRealtime(slowMoHold);
        float timer = 0f;
        while (timer < slowMoRecover)
        {
            timer += Time.unscaledDeltaTime;
            float progress = timer / slowMoRecover;
            SetGameSpeed(Mathf.Lerp(slowMoSpeed, 1f, progress));
            yield return null; }

        SetGameSpeed(1f);
    }

    void SetGameSpeed(float speed)
    {
        Time.timeScale = speed;
        Time.fixedDeltaTime = defaultFixedStep * speed;
    }

    private void RefreshUI()
    {
        int blocksLeft = totalBlocks - landedBlocks; // remaining is what needs to be shown duh doy
        countText.text = "blocks left: " + blocksLeft + " / " + totalBlocks;
        float progress = 0f;

        if (totalBlocks > 0)
        {
            progress = (float)blocksLeft / totalBlocks;
            // so is doesnt round down and rounds to exact now instead
        }

        //Bar
        bar.SetFillAmount(progress);
        Color color = Color.Lerp(emptyColor, fullColor, progress);
        countText.color = color;
        bar.SetColor(color);
    }
}