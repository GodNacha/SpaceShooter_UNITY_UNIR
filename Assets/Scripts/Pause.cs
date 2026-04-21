using UnityEngine;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    [Header("UI")]
    public GameObject pausePanel;

    [Header("References")]
    public ScenesManager scenesManager;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip pauseClip;

    [Header("Input Reference")]
    public InputActionReference pauseInput;

    [Header("Variable Lecture")]
    public bool blockInputPause = false;    


    void Awake()
    {
        if (pausePanel == null)
        {
            pausePanel = GameObject.Find("Pause Panel");
            
        }

        if (scenesManager == null)
        {
            scenesManager = FindAnyObjectByType<ScenesManager>();
        }
    }

    private void Start()
    {
        pausePanel.SetActive(false);
    }

    private void OnEnable()
    {
        pauseInput.action.Enable();
    }

    void Update()
    {
        if (pauseInput.action.triggered && scenesManager.transitionInProgress == false && blockInputPause == false)
        {
            if (Time.timeScale == 1)
            {
                Time.timeScale = 0; // Pausa el juego
                pausePanel.SetActive(true);

                audioSource.PlayOneShot(pauseClip); // Reproducir el sonido de pausa

                Debug.Log("Juego pausado");
            }
            else
            {
                Time.timeScale = 1; // Reanuda el juego
                pausePanel.SetActive(false);

                Debug.Log("Juego reanudado");
            }
        }
    }

    public void ResumeGame() // Esta función se llama desde el botón de reanudar en el menú de pausa
    {
        Time.timeScale = 1; // Reanuda el juego
        pausePanel.SetActive(false);
        Debug.Log("Juego reanudado");
    }

    private void OnDisable()
    {
        pauseInput.action.Disable();
    }
}
