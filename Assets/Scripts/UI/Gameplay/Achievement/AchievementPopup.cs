using UnityEngine;
using TMPro;
using System.Collections;

public class AchievementPopup : MonoBehaviour
{
    [Header("[== REFERENCES ==]")]
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TMP_Text achievementTitle;
    [SerializeField] private TMP_Text achievementDescription;

    [Header("[== DURATION SETTINGS ==]")]
    [SerializeField] private Vector2 startPos = new Vector2(0, -250);
    [SerializeField] private Vector2 endPos = new Vector2(0, -350);

    [Header("[== DURATION SETTINGS ==]")]
    [SerializeField] private float slideInOutDuration = 2.5f;
    [SerializeField] private float revealDuration = 1f;
    [SerializeField] private float displayDuration = 5f;

    private AnimationCurve easeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = gameObject.GetComponent<RectTransform>();
        Hide();
    }

    public void Initialize(
        string title,
        string description
    )
    {
        achievementTitle.text = title;
        achievementDescription.text = description;

        // play animations
        StopAllCoroutines();
        StartCoroutine(PlayAnimation());
    }

    private IEnumerator PlayAnimation()
    {
        yield return StartCoroutine(SlideIn());
        yield return StartCoroutine(Wait());
        // TODO add animation showcasing title + description
        yield return StartCoroutine(SlideOut());
    }

    private IEnumerator SlideIn()
    {
        Display();
        float elapsed = 0f;
        while (elapsed < slideInOutDuration)
        {
            elapsed += Time.deltaTime;
            float normalizedTime = Mathf.Clamp01(elapsed / slideInOutDuration);

            // calculate new curve based on how much time remaining
            float curveValue = easeCurve.Evaluate(normalizedTime);            
            rectTransform.anchoredPosition = Vector2.LerpUnclamped(
                startPos,
                endPos,
                curveValue
            );
            yield return null;
        }
        rectTransform.anchoredPosition = endPos;
    }

    private IEnumerator Wait()
    {
        float elapsed = 0f;
        while (elapsed < revealDuration) {
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    private IEnumerator SlideOut()
    {
        float elapsed = 0f;
        while (elapsed < slideInOutDuration)
        {
            elapsed += Time.deltaTime;
            float normalizedTime = Mathf.Clamp01(elapsed / slideInOutDuration);

            // calculate new curve based on how much time remaining
            float curveValue = easeCurve.Evaluate(normalizedTime);            
            rectTransform.anchoredPosition = Vector2.LerpUnclamped(
                endPos,
                startPos,
                curveValue
            );
            yield return null;
        }
        rectTransform.anchoredPosition = startPos;
        Hide();
    }

    private void Display()
        => group.alpha = 1f;

    private void Hide()
        => group.alpha = 0f;
}
