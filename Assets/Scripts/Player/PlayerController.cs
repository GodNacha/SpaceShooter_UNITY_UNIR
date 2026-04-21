using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class PlayerController : MonoBehaviour
{
    [Header("Player Settings")]
    public float speed = 5f;
    public Rigidbody2D rb2D;
    public int currentLives = 3;
    public int maxLives = 5;
   // public float inuvulnerabilityTimer = 1.5f; // Tiempo de invulnerabilidad después de recibir daño
   // private float inuvulnerabilityCurrent;

    [Header("UI Life Settings")]
    public Image[] lifeImages; 

    [Header("Bullet")]
    public float bulletSpeed = 10f;
    public float shootCooldown = 0.5f;
    public Transform spawnBullet;
    public GameObject bulletPrefab;

    [Header("Animators")]
    public Animator backgroundAnimator;
    public Animator playerAnimator;

    [Header("Particles")]
    public ParticleSystem hitParticles;
    public ParticleSystem deadParticles;

    [Header("Inputs")]
    public InputActionReference move;
    public InputActionReference shoot;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip hitClip;
    public AudioClip destroyedClip;
    public AudioClip shootClip;
    public AudioClip superShootClip;

    [Header("References")]
    public GameManager gameManager;

    [Header("Variables Lecture")]

    public bool dead = false; // Para evitar que el jugador muera varias veces

    private bool canShoot = true;

    private bool canMove = true; // Para controlar si el jugador puede moverse o no

    public bool normalShoot = true; // Para controlar el tipo de disparo (normal o super)


    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        playerAnimator = GetComponent<Animator>();

        move.action.started += OnMove;
        move.action.canceled += OnMove;
        move.action.performed += OnMove;

      //  inuvulnerabilityCurrent = inuvulnerabilityTimer; // Inicializar el tiempo de invulnerabilidad

    }

    private void Start()
    {
        if (backgroundAnimator == null)
        {
            backgroundAnimator = GameObject.Find("Background").GetComponent<Animator>();
        }

        if (gameManager == null)
        {
            gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        }
    }

    private void OnEnable()
    {
        move.action.Enable();
        shoot.action.Enable();
        
    }

    private void Update()
    {
        if (canMove)
        {
            rb2D.linearVelocity = rawMove * speed; //Movimiento
        }

        if (shoot.action.IsPressed() && canShoot && !dead)
        {
            StartCoroutine(Shoot());
        }
     

    }

    Vector2 rawMove = Vector2.zero;
    void OnMove(InputAction.CallbackContext context)
    {
        rawMove = context.ReadValue<Vector2>();
    }

    public IEnumerator Shoot()
    {
        canShoot = false;

        if (normalShoot)
        {
            audioSource.PlayOneShot(shootClip); // Sonido de disparo normal
        }
        else
        {
            audioSource.PlayOneShot(superShootClip); // Sonido de disparo super
        }    

        GameObject bullet = Instantiate(bulletPrefab, spawnBullet.position, Quaternion.identity); // Crear bala

       
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();  // Darle velocidad 

        if (bulletRb != null)
        {
            bulletRb.linearVelocity = Vector2.right * bulletSpeed; 
        }

        Debug.Log("Shoot!");

        yield return new WaitForSeconds(shootCooldown); //Cooldown

        canShoot = true;
    }

    void UpdateLivesUI()
    {
        for (int i = 0; i < lifeImages.Length; i++)
        {
            if (i < currentLives)
            {
                lifeImages[i].enabled = true; // vida visible
            }
            else
            {
                lifeImages[i].enabled = false; // vida perdida
            }
        }
    }

    public void TakeDamage(int damage)
    {
     
        currentLives -= damage;
        currentLives = Mathf.Clamp(currentLives, 0, maxLives);

        UpdateLivesUI();

        if (currentLives <= 0)
        {
            Debug.Log("Game Over");
            dead = true; // Marcar al jugador como muerto para evitar múltiples muertes
            deadParticles.Play(); // Reproducir partículas de muerte
            gameManager.Defeat(); // Llamar a la función de derrota del GameManager

            playerAnimator.SetTrigger("Dead"); // Animación de daño del jugador
            audioSource.PlayOneShot(destroyedClip); // Sonido de destrucción del jugador

            cancelControllPlayer();
        }
        else
        {
            hitParticles.Play(); // Reproducir partículas de daño
            playerAnimator.SetTrigger("Hit"); // Animación de daño del jugador
            audioSource.PlayOneShot(hitClip); //SOnido de hit del jugador

            // inuvulnerabilityTimer = inuvulnerabilityCurrent; // Reiniciar el tiempo de invulnerabilidad
        }

        backgroundAnimator.SetTrigger("Hit"); // Animación de daño del background
        
    }

    public void AddLife(int amount)
    {
        currentLives += amount;
        currentLives = Mathf.Clamp(currentLives, 0, maxLives);

        UpdateLivesUI();
    }

    public void cancelControllPlayer()
    {
        canMove = false;
        canShoot = false;
    }

    private void OnDisable()
    {
        move.action.Disable();
        shoot.action.Disable();

    }
}


