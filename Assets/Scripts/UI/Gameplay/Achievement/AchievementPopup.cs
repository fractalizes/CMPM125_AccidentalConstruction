// ian file
using UnityEngine;
using TMPro;
using System.Collections;
using System;

public class AchievementPopup : MonoBehaviour
{
    [Header("WARNING: Do not tamper with references unless you know")]
    [Header("EXACTLY what you are doing!! Thank you! -Ian :]")]
    [Header("[== REFERENCES ==]")]
    [SerializeField] private CanvasGroup popupGroup;
    [SerializeField] private CanvasGroup frameGroup;
    [SerializeField] private CanvasGroup unlockedGroup;
    [SerializeField] private TMP_Text achievementTitle;
    [SerializeField] private TMP_Text achievementDescription;
    [SerializeField] private RectTransform unlockedTransform;
    [SerializeField] private RectTransform titleTransform;
    [SerializeField] private RectTransform descriptionTransform;

    [Header("[== POPUP SETTINGS ==]")]
    [SerializeField] private Vector2 startPos = new Vector2(0, -250);
    [SerializeField] private Vector2 endPos = new Vector2(0, -350);

    [Header("[== DURATION SETTINGS ==]")]
    [SerializeField] private float slideInOutDuration = 2.5f;
    [SerializeField] private float revealDuration = 1f;
    [SerializeField] private float displayDuration = 5f;

    private AnimationCurve easeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private RectTransform popupTransform;

    private void Awake()
    {
        popupTransform = gameObject.GetComponent<RectTransform>();
        frameGroup.alpha = 0f;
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
        yield return StartCoroutine(Wait(revealDuration));
        yield return StartCoroutine(Reveal());
        yield return StartCoroutine(Wait(displayDuration));
        yield return StartCoroutine(SlideOut());
    }

    private IEnumerator SlideIn()
    {
        Display();
        float elapsed = 0f, duration = slideInOutDuration;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float normalizedTime = Mathf.Clamp01(elapsed / duration);

            // calculate new curve based on how much time remaining
            float curveValue = easeCurve.Evaluate(normalizedTime);
            popupTransform.anchoredPosition = Vector2.LerpUnclamped(
                startPos,
                endPos,
                curveValue
            );
            yield return null;
        }
        popupTransform.anchoredPosition = endPos;
    }

    private IEnumerator Wait(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration) {
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    private IEnumerator Reveal()
    {
        Vector2 unlockedOriginPos = unlockedTransform.anchoredPosition;
        Vector2 descriptionOriginPos = descriptionTransform.anchoredPosition;
        descriptionTransform.anchoredPosition = titleTransform.anchoredPosition;

        float elapsed = 0f, duration = revealDuration;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float normalizedTime = Mathf.Clamp01(elapsed / duration);

            // calculate new curve and fade value based on time remaining
            frameGroup.alpha = normalizedTime;
            unlockedGroup.alpha = 1 - normalizedTime;

            float curveValue = easeCurve.Evaluate(normalizedTime);
            unlockedTransform.anchoredPosition = Vector2.LerpUnclamped(
                unlockedOriginPos,
                titleTransform.anchoredPosition,
                curveValue
            );
            descriptionTransform.anchoredPosition = Vector2.LerpUnclamped(
                titleTransform.anchoredPosition,
                descriptionOriginPos,
                curveValue
            );
            yield return null;
        }
        unlockedTransform.anchoredPosition = titleTransform.anchoredPosition;
        descriptionTransform.anchoredPosition = descriptionOriginPos;
    }

    private IEnumerator SlideOut()
    {
        float elapsed = 0f, duration = slideInOutDuration;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float normalizedTime = Mathf.Clamp01(elapsed / duration);

            float curveValue = easeCurve.Evaluate(normalizedTime);
            popupTransform.anchoredPosition = Vector2.LerpUnclamped(
                endPos,
                startPos,
                curveValue
            );
            yield return null;
        }
        popupTransform.anchoredPosition = startPos;
        Hide();
    }

    private void Display()
        => popupGroup.alpha = 1f;

    private void Hide()
        => popupGroup.alpha = 0f;
}
