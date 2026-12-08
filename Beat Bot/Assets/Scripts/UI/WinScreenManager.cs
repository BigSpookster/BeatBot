
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class WinScreenManager : MonoBehaviour
{
    [SerializeField] private GameObject winScreen;
    [SerializeField] private CanvasGroup winText;
    [SerializeField] private CanvasGroup winBackground;
    [SerializeField] private float winTextFadeTime;
    [SerializeField] private float blackScreenFadeTime;

    private float elapsedTime;

    // Activate win screen
    public void ShowWinScreen()
    {
        // Freeze gameplay
        Time.timeScale = 0f;

        winScreen.SetActive(true);
        winText.alpha = 0f;
        winBackground.alpha = 0f;

        StartCoroutine(WinSequence());
    }

    // Perform win screen animation
    private IEnumerator WinSequence()
    {
        // Fade screen to black
        yield return StartCoroutine(FadeToBlack());

        // Keep visible
        yield return new WaitForSecondsRealtime(0.5f);

        // Fade in victory text
        yield return StartCoroutine(FadeInWinText());

        // Keep visible
        yield return new WaitForSecondsRealtime(1f);

        // Reset time before transitioning to Main Menu
        Time.timeScale = 1f;

        // Transition to Main Menu
        SceneManager.LoadScene("TitleScreen");
    }

    // Fade in victory text
    private IEnumerator FadeInWinText()
    {
        elapsedTime = 0f;

        while (elapsedTime < winTextFadeTime)
        {
            elapsedTime += Time.unscaledDeltaTime;
            winText.alpha = Mathf.Lerp(0f, 1f, elapsedTime / winTextFadeTime);

            yield return null;
        }

        winText.alpha = 1f;
    }

    // Fade in black screen
    private IEnumerator FadeToBlack()
    {
        elapsedTime = 0f;

        while (elapsedTime < blackScreenFadeTime)
        {
            elapsedTime += Time.unscaledDeltaTime;
            winBackground.alpha = Mathf.Lerp(0f, 1f, elapsedTime / blackScreenFadeTime);

            yield return null;
        }

        winBackground.alpha = 1f;
    }
}
