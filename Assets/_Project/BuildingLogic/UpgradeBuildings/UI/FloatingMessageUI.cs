using UnityEngine;
using TMPro;
using System.Collections;

public class FloatingMessageUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float duration = 2f;

    private Coroutine currentRoutine;

    void Awake()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    public void Show(string message)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(ShowRoutine(message));
    }

    IEnumerator ShowRoutine(string message)
    {
        text.text = message;

        canvasGroup.alpha = 1f;

        yield return new WaitForSecondsRealtime(duration);

        canvasGroup.alpha = 0f;
    }
}
