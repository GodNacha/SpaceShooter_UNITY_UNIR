using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesManager : MonoBehaviour
{
    public GameObject fadePanel;

    public float fadeDuration = 1f;

    public bool transitionInProgress = false;

    private void Awake()
    {
        Time.timeScale = 1; // Asegura que no empiece el juego pausado por un fade in o fade out anterior
    }

    void Start()
    {
        transitionInProgress = true;

        fadePanel = GameObject.Find("Fade Panel");

        if (fadePanel != null)
        {
            CanvasGroup canvasGroup = fadePanel.GetComponent<CanvasGroup>();

            canvasGroup.alpha = 0f; //Setear la opacidad/Alpha en 0 cada vez que se inicia el juego para evitar problemas

            canvasGroup.blocksRaycasts = true; //Bloquea los botones al comenzar

            StartCoroutine(FadeIn());
        }

        if (fadePanel == null)
        {
            Debug.LogWarning("No se encontró el panel de fade");
        }

    }

    public void LoadScene(string sceneName) //Esta función permite que se pueda llamar desde UI
    {
        StartCoroutine(FadeOutAndLoadScene(sceneName));

        transitionInProgress = true;
    }

    public IEnumerator FadeIn()
    {
        CanvasGroup canvasGroup = fadePanel.GetComponent<CanvasGroup>();
        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            elapsedTime += Time.deltaTime; //Al usar el deltaTime, el fade se verá afectado por el pausa
            yield return null;
        }
        canvasGroup.alpha = 0f; // Asegurarse de que el panel esté completamente transparente
        canvasGroup.blocksRaycasts = false; //Desbloquea los botones al acabar el fade in.

        transitionInProgress = false;
    }

    public IEnumerator FadeOutAndLoadScene(string sceneName)
    {
        CanvasGroup canvasGroup = fadePanel.GetComponent<CanvasGroup>();
        canvasGroup.blocksRaycasts = true; //Bloquea los botones mientras se hace el fade out

        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
            elapsedTime += Time.unscaledDeltaTime; //UnsacledDeltaTime para que el fade out no se vea afectado por el pausa
            yield return null;
        }
        canvasGroup.alpha = 1f; // Asegurarse de que el panel esté completamente opaco al finalizar el fade
        SceneManager.LoadScene(sceneName);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}

