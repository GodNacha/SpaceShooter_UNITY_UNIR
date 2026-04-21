using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Spawner : MonoBehaviour
{
    [Header("Enemies Spawn Settings")]
    public GameObject[] enemyPrefab; // 0: PatrolEnemiyPrefab, 1: ChaserEnemiyPrefab, 2: TeleporterEnemiyPrefab
    public Transform[] spawnPoints;

    [Header("UI")]
    public TextMeshProUGUI roundsText;
    public GameObject tutorialText;
    public float delayText = 3f;

    [Header("Rounds")]
    public int TotalRounds;
    public RoundData[] roundsData;
    public int currentRound = 1;
    public int enemyCount;

    [Header("Audio Setting")]
    public AudioSource audioSource;
    public AudioClip roundStartClip;

    private bool tutorialInProgress = false;
    private bool roundStarting = false;
    private bool roundInProgress = false;
    private bool roundCompleted = false;
    private bool finalRound = false;
    private bool finalRoundCompleted = false;

    [Header("PowerUps Spawn Settings")]
    public GameObject[] powerUpPrefabs;
    public float powerUpSpeed = 5f;
    public float spawnProbability = 0.3f; // Probabilidad de que aparezca un power-up en cada spawn
    public float spawnCooldown = 5f; // tiempo entre spawns
    private float timer;

    [Header("References")]   
    public GameManager gameManager;
    public InputActionReference startGame;

    private int lastSpawnIndex = -1;

    private void Awake()
    {
        tutorialInProgress = true;
        roundInProgress = false;
        tutorialText.SetActive(true);
    }

    private void Start()
    {
        roundsText.text = "";

        if (gameManager == null)
        {
            gameManager = FindAnyObjectByType<GameManager>();
        }

        TotalRounds = roundsData.Length;

    }

    private void OnEnable()
    {
        startGame.action.Enable();
    }

    void Update()
    {
        if (gameManager.isGameOver) return; // Evitar que se sigan spawneando enemigos o power-ups si el juego ha terminado

        timer -= Time.deltaTime;

        if (startGame.action.IsPressed() && tutorialInProgress) //skipear tutorial con espacio
        {
            tutorialInProgress = false;
            tutorialText.SetActive(false);
            StartCoroutine(RoundStartText());
        }

        if (tutorialInProgress) return; // Evitar que se spawneen enemigos o power-ups durante el tutorial

        if (timer <= 0f)
        {
            if (Random.value < spawnProbability && roundInProgress) // probabilidad y que la ronda esté en progreso, para evitar que spawneen power-ups durante el tutorial o entre rondas
            {
                SpawnPowerUp();
            }

            timer = spawnCooldown;
        }

        if (enemyCount <= 0 && roundInProgress && !roundCompleted && !roundStarting)
        {
            roundCompleted = true;
        }

        if (roundCompleted && finalRound) // Si se supera el número total de rondas, se activa la ronda final
        {
            currentRound++;
            roundCompleted = false;
            roundInProgress = false;

        }

        if (roundCompleted && !finalRoundCompleted && !finalRound) //Si se completa la última ronda, deja de ejecutar el ciclo
        {
            currentRound++;
            roundCompleted = false;
            roundInProgress = false;

            if (currentRound == TotalRounds)
            {
                finalRound = true;
            }

            StartCoroutine(RoundStartText());
        }
          
        if (finalRoundCompleted && gameManager.isGameOver == false)
        {
            gameManager.Victory();
        }

        if (currentRound > TotalRounds && !finalRoundCompleted)
        {
            finalRoundCompleted = true;
            
        }
    }

    public void SpawnPowerUp()
    {
        float randomY = Random.Range(-4.4f, 4.4f);
        float randomX = 10f;

        Vector3 spawnPos = new Vector3(randomX, randomY, 0f);

        // Elegir prefab aleatorio
        int randomIndex = Random.Range(0, powerUpPrefabs.Length);
        GameObject selectedPrefab = powerUpPrefabs[randomIndex];

        // Guardar instancia
        GameObject newPowerUp = Instantiate(selectedPrefab, spawnPos, Quaternion.identity);

        // Obtener Rigidbody del objeto instanciado
        Rigidbody2D rb = newPowerUp.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.left * powerUpSpeed;
        }
    }

    public IEnumerator RoundStartText()
    {
        
        if (currentRound == 1)
        {
            yield return new WaitForSeconds(1f); // Delay 
            roundsText.text = "Round " + currentRound; // Mostrar el número de ronda
            yield return new WaitForSeconds(delayText); // Otro Delay 
            roundsText.text = "Start!"; // Mostrar texto Start 
            audioSource.PlayOneShot(roundStartClip); // Sonido de inicio de ronda
            yield return new WaitForSeconds(2); // Otro Delay otra vez
            roundsText.text = ""; // Se elimina el texto

            roundStarting = true;
            EnemySpawn(); // Se spawnean los enemigos de la ronda 1
        }

        if (currentRound > 1 && !finalRound)
        {
            roundsText.text = "Round " + currentRound;
            yield return new WaitForSeconds(delayText);
            roundsText.text = "Start!";
            yield return new WaitForSeconds(2);
            roundsText.text = "";

            roundStarting = true;
            EnemySpawn();
        }
        else if (currentRound > 1 && finalRound && !finalRoundCompleted)
        {
            roundsText.text = "Final Round!";
            yield return new WaitForSeconds(delayText);
            roundsText.text = "Start!";
            yield return new WaitForSeconds(2);
            roundsText.text = "";

            roundStarting = true;
            EnemySpawn();
        }

    }

    public void EnemySpawn()
    {
        if (!roundStarting) return;

        RoundData currentData = roundsData[currentRound - 1];

        enemyCount = currentData.totalEnemies;

        StartCoroutine(SpawnEnemies(currentData));

    }

    void SpawnEnemy(GameObject prefab)
    {
        int randomIndex;

        do
        {
            randomIndex = Random.Range(0, spawnPoints.Length);
        }
        while (randomIndex == lastSpawnIndex);

        lastSpawnIndex = randomIndex;

        Transform spawnPoint = spawnPoints[randomIndex];

        Instantiate(prefab, spawnPoint.position, Quaternion.identity);
    }

    IEnumerator SpawnEnemies(RoundData data)
    {
        // Patrol
        for (int i = 0; i < data.patrolEnemies; i++)
        {
            SpawnEnemy(enemyPrefab[0]);
            yield return new WaitForSeconds(data.spawnRate);
        }

        // Chaser
        for (int i = 0; i < data.chaserEnemies; i++)
        {
            SpawnEnemy(enemyPrefab[1]);
            yield return new WaitForSeconds(data.spawnRate);
        }

        // Teleporter
        for (int i = 0; i < data.teleporterEnemies; i++)
        {
            SpawnEnemy(enemyPrefab[2]);
            yield return new WaitForSeconds(data.spawnRate);
        }

        roundInProgress = true;
        roundStarting = false;
    }

    public void EnemyDefeated()
    {
        enemyCount--; //disminuir el conteo de enemigos cada vez que uno es derrotado
    }

    private void OnDisable()
    {
        startGame.action.Disable();

    }
}

    