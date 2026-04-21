using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject victoryPanel;     
    public GameObject defeatPanel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI scoreText2;
    public TextMeshProUGUI scoreText3;

    [Header("Animators")]
    public Animator scoreAnimator;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip victorySound;
    public AudioClip defeatSound;

    [Header("References")]
    public Pause pause;
    public PlayerController playerController;

    public bool isGameOver = false;

    void Start()
    {
        if (pause == null)
        {
            pause = FindAnyObjectByType<Pause>();
        }

        if (playerController == null)
        {
            playerController = FindAnyObjectByType<PlayerController>();
        }
        scoreText.text = "0";

        isGameOver = false;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Victory()
    {
        pause.blockInputPause = true;
        isGameOver = true;
     
        victoryPanel.SetActive(true);

        playerController.cancelControllPlayer(); // Detener el control del jugador al ganar

        audioSource.PlayOneShot(victorySound); // Reproducir el sonido de victoria

    }

    public void Defeat()
    {
        pause.blockInputPause = true;
        isGameOver = true;
      
        defeatPanel.SetActive(true);

        audioSource.PlayOneShot(defeatSound); // Reproducir el sonido de derrota
    }

    public void SummaryScore(float puntaje)
    {
        //Se suman los puntos indicados al puntaje total que se muestra en la UI
        float currentScore = float.Parse(scoreText.text);
        currentScore += puntaje;
        scoreText.text = currentScore.ToString();
        scoreText2.text = currentScore.ToString();
        scoreText3.text = currentScore.ToString();

        scoreAnimator.SetTrigger("WinScore"); 

    }

    public void RestScore(float puntaje)
    {
        //Se restan los puntos indicados al puntaje total que se muestra en la UI
        float currentScore = float.Parse(scoreText.text);

        if (currentScore > 0)
        {
            currentScore -= puntaje;
            scoreText.text = currentScore.ToString();
            scoreText2.text = currentScore.ToString();
            scoreText3.text = currentScore.ToString();
        }
        else
        {
            Debug.Log("El puntaje está en su mínimo");   
        }

        scoreAnimator.SetTrigger("LoseScore");

    }
}
