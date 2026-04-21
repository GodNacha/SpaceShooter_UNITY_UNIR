using System.Collections;
using UnityEngine;
using static Enemy;

public class Enemy : MonoBehaviour
{

    [Header("Enemy Stats")]
    public EnemyType enemyType;
    public PowerType powerType;
    public float enemyPoints;
    public float moveSpeed = 3f;
    public float lifes = 3f;
    [Space(2)]
    public float bulletSpeed = 10f;
    public float timerShoot = 2f;
    public float shootCooldown = 0.4f;
    public float powerUpBulletSpeed = 0.25f; // Duración de los power-ups
    public GameObject bulletPrefab;
    public GameObject laserPrefab;
    public Transform spawnBullet;
    public float powerUpChance = 0.3f; // 30%
    public float powerUpCheckInterval = 2f; // cada cuánto intenta usar power-up

    private float powerUpTimer = 3f;

    private bool inmune = true; // Para evitar que el enemigo reciba daño durante ciertos momentos (como al teletransportarse)

    public float minY = -3.5f;
    public float maxY = 3.5f;

    [Header("Chaser")]
    public Transform player;

    [Header("Particles")]
    public ParticleSystem hitParticles;
    public ParticleSystem deadParticles;

    [Header("Audio Settings")]
    public AudioSource audioSource1;
    public AudioSource audioSource2;
    public AudioClip hitClip;
    public AudioClip deadClip;
    public AudioClip spawnClip;
    public AudioClip laserClip;
    public AudioClip superLaserClip;
    public AudioClip chargingSpeedClip;
    public AudioClip chargingLaserClip;
    public AudioClip teleportInClip;
    public AudioClip teleportOutClip;

    [Header("References")]
    public GameManager gameManager;
    public Spawner spawner;
    public PlayerController playerController;

    [Header("Teleporter")]
    public float teleportCooldown = 2f;
    public float teleportTimer = 4f;
    private bool isTeleporting = false;

    [Header("Animator")]
    public Animator animator;

    private int direction = 1;
    private Rigidbody2D rb2D;
    public bool canShoot = true;
    private bool destroyed = false; // Para evitar que el enemigo se destruya varias veces
    private bool canMove = true; // Para detener el movimiento durante la animación de muerte
    private bool canUsePowerUp = true; // Para evitar que el enemigo use múltiples power ups al mismo tiempo

    private bool isUsingPowerUp = false; // Para evitar que el enemigo use múltiples power ups al mismo tiempo

    private bool stopEnemy = true; // Para evitar que el enemigo siga actuando después de que el juego haya terminado

    private bool normalShoot = true; // Para controlar el tipo de disparo (normal o alterno durante el power up de velocidad de disparo)

    public enum EnemyType
    {
        Patrol,
        Chaser,
        Teleporter
    }
    public enum PowerType
    {
        None,
        BigShot,
        FastShot,
    }

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource2 = GetComponent<AudioSource>();

        if (audioSource1 == null)
        {
            audioSource1 = GameObject.Find("SFX").GetComponent<AudioSource>();
        }

        if (spawner == null)
        {
            spawner = FindAnyObjectByType<Spawner>();
        }

        if (playerController == null)
        {
            playerController = FindAnyObjectByType<PlayerController>();
        }
    }

    void Start()
    {
        if (gameManager == null)
        {
            gameManager = FindAnyObjectByType<GameManager>();
        }
      

        if (player == null)
        {
            player = GameObject.FindWithTag("Player").transform;
        }

        canMove = true;

        inmune = true;

        stopEnemy = true; //Comienza quieto

        normalShoot = true;

        StartCoroutine(EnemyDelayActivation());
    }

    public IEnumerator EnemyDelayActivation()
    {
        audioSource1.PlayOneShot(spawnClip); //Sonido de Spawn
        animator.SetTrigger("Appears"); // Activar animación de aparición

        yield return new WaitForSeconds(1f); // Pequeña pausa antes de activar al enemigo

        animator.ResetTrigger("Appears"); // Reiniciar el trigger para que pueda volver a usarse en futuras apariciones

        stopEnemy = false; // Permitir que el enemigo comience a actuar
        inmune = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (stopEnemy) return; // Si el juego ha terminado o si el enemigo no debe de hacer nada

        timerShoot -= Time.deltaTime;

        teleportTimer -= Time.deltaTime;

        if (timerShoot <= 0f)
        {
            if (canShoot && !destroyed)
            {
                StartCoroutine(EnemyShoot());
            }
            timerShoot = shootCooldown;

        }

        switch (enemyType)
        {
            case EnemyType.Patrol:
                if (canMove && !destroyed)
                    PatrolMovement();
                break;

            case EnemyType.Chaser:
                if (canMove && !destroyed)
                    ChaserMovement();
                break;

            case EnemyType.Teleporter:
                if (canMove && teleportTimer <= 0f && !isTeleporting && !isUsingPowerUp && !destroyed)
                {
                    if (Random.value < 0.5f) // probabilidad fija
                    {
                        StartCoroutine(TeleportRoutine());
                    }

                    teleportTimer = 4f; // reiniciar
                }
                break;
        }

        powerUpTimer -= Time.deltaTime;

        if (PowerType.None != powerType)
        {
            if (powerUpTimer <= 0f && !destroyed)
            {
                TryUsePowerUp();
                powerUpTimer = powerUpCheckInterval;
            }
        }

        if (gameManager.isGameOver && !destroyed && !stopEnemy)
        {
            canUsePowerUp = false;
            canMove = false;
            canShoot = false;
            stopEnemy = true; 
        }
    }

    #region Enemy Normal Shoot
    public IEnumerator EnemyShoot()
    {
        if (isUsingPowerUp) yield break; 

        canShoot = false;

        // Crear bala
        GameObject bullet = Instantiate(bulletPrefab, spawnBullet.position, Quaternion.identity);

        // Darle velocidad 
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();

        if (bulletRb != null)
        {
            bulletRb.linearVelocity = Vector2.left * bulletSpeed;

            if (normalShoot)
            {
                audioSource1.PlayOneShot(laserClip); //Sonido de disparo normal
            }
            else
            {
                audioSource1.PlayOneShot(superLaserClip); //Sonido alterno de disparo en caso de que el enemigo tenga el power up de velocidad de disparo
            }
               
            

        }

        Debug.Log("Shoot!");

        yield return new WaitForSeconds(shootCooldown); //Cooldown

        if (!isUsingPowerUp)
        {
            canShoot = true;
        }
            
    }
    #endregion

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player Bullet") && !destroyed && !inmune && !playerController.dead)
        {
            lifes -= 1;

            if (lifes <= 0)
            {
                StartCoroutine(DestroyEnemy());

                destroyed = true;
             
            }
            else
            {               
                audioSource1.PlayOneShot(hitClip);

                animator.SetTrigger("Hit");

                hitParticles.Play(); // Reproducir partículas de daño

                Debug.Log("Enemy Hit! Remaining Lifes: " + lifes);

            }

        }
        else
        {
            Debug.Log("Enemigo inmune o Jugador muerte, no recibe daño el enemigo");
        }
        
    }

    public IEnumerator DestroyEnemy()
    {
        canMove = false;
        canShoot = false;

        audioSource1.PlayOneShot(deadClip);
        gameManager.SummaryScore(enemyPoints);

        spawner.EnemyDefeated(); // Notificar al Spawner que un enemigo ha sido derrotado

        Debug.Log("Enemy Destroyed! Points Added: " + enemyPoints);
        deadParticles.Play(); // Reproducir partículas de muerte

        animator.SetTrigger("Dead");

        audioSource2.Stop(); // Detener cualquier sonido de disparo o carga que pueda estar sonando

        yield return new WaitForSeconds(deadParticles.main.duration); // Esperar a que terminen las partículas

        Destroy(gameObject); // Destruir el enemigo después de que las partículas hayan terminado
    }

    

    #region Enemy Movements

    // Patrol
    void PatrolMovement()
    {
        transform.position += Vector3.up * direction * moveSpeed * Time.deltaTime;

        if (transform.position.y >= maxY)
            direction = -1;
        else if (transform.position.y <= minY)
            direction = 1;
    }

    // Chaser
    void ChaserMovement()
    {
        if (player == null) return;

        float targetY = player.position.y;

        float newY = Mathf.MoveTowards(transform.position.y, targetY, moveSpeed * Time.deltaTime);
        newY = Mathf.Clamp(newY, minY, maxY);

        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    // Teleporter
    IEnumerator TeleportRoutine()
    {
        isUsingPowerUp = true;
        isTeleporting = true;
        canShoot = false;
        canMove = false;
        canUsePowerUp = false; // Evitar que el enemigo use otros power ups mientras está teletransportándose
        inmune = true; // Hacer al enemigo inmune durante el teletransporte para evitar que reciba daño

        audioSource1.PlayOneShot(teleportInClip); //Sonido de teletransporte de entrada

        animator.SetTrigger("Teleport");
        
        yield return new WaitForSeconds(teleportCooldown);

        float randomY = Random.Range(minY, maxY);

        transform.position = new Vector3(transform.position.x, randomY, transform.position.z);

        animator.SetTrigger("Appears");  

        audioSource1.PlayOneShot(teleportOutClip); //Sonido de teletransporte de salida

        yield return new WaitForSeconds(0.5f); // Pequeña pausa después de teletransportarse

        inmune = false;

        isUsingPowerUp = false;
        isTeleporting = false;
        canMove = true;
        canShoot = true;
        canUsePowerUp = true;

        powerUpTimer = powerUpCheckInterval; //Para que no haga un power Up inmediatamente después de terminar este.

        teleportTimer = 5; // Reiniciar el timer después de teletransportarse
        
    }

    #endregion

    #region Enemy PowerUps

    void TryUsePowerUp()
    {
        if (!canUsePowerUp)
            return;

        if (Random.value < powerUpChance && canUsePowerUp)
        {
            switch (powerType)
            {
                case PowerType.BigShot:
                    LargeShoot();
                    break;

                case PowerType.FastShot:
                    SpeedShoot();
                    break;
            }
        }
    }

    public void LargeShoot()
    {
        StartCoroutine(LargeShootCorrutine()); //Se hará un disparo largo de una linea recta.
    }

    public void SpeedShoot()
    {
        StartCoroutine(SpeedShootCorrutine()); //Se aumentará la velocidad de disparo.
    }

    IEnumerator LargeShootCorrutine() 
    {
        canUsePowerUp = false;
        isUsingPowerUp = true;
        canShoot = false; //Desactivar el disparo normal.
        canMove = false;

        audioSource2.clip = chargingLaserClip;
        audioSource2.Play(); //Sonido de carga de disparo largo

        animator.SetBool("PowerLaser", true);

        yield return new WaitForSeconds(2f); 

        // Crear bala
        GameObject bullet = Instantiate(laserPrefab, spawnBullet.position, Quaternion.identity);

        Debug.Log("Bid Laser Shoot!");

        animator.SetBool("PowerLaser", false);

        yield return new WaitForSeconds(2.5f); //Cooldown

        isUsingPowerUp = false;
        canMove = true;
        canShoot = true;
        canUsePowerUp = true;

        powerUpTimer = powerUpCheckInterval; //Para que no haga un power Up inmediatamente después de terminar este.

        
    }
    IEnumerator SpeedShootCorrutine()
    {
        canUsePowerUp = false;

        audioSource2.clip = chargingSpeedClip;
        audioSource2.Play(); //Sonido de carga de disparo largo //Sonido de carga de velocidad de balas

        canShoot = false;
        normalShoot = false; //Desactivar el disparo normal para usar el sonido alterno de disparo durante el power up de velocidad de disparo.

        animator.SetBool("PowerBullet", true);

        yield return new WaitForSeconds(1f); //Pequeña pausa antes de activar el power up.

        canShoot = true;

        shootCooldown = powerUpBulletSpeed; //Se aumentará la velocidad de disparo.

        yield return new WaitForSeconds(4f); //Durará 5 segundos el power up.

        normalShoot = true; //Vuelve el sonido de disparo normal.

        animator.SetBool("PowerBullet", false);

        shootCooldown = 0.4f; //Volver al cooldown normal.

        canUsePowerUp = true;

        powerUpTimer = powerUpCheckInterval; //Para que no haga un power Up inmediatamente después de terminar este.

        
    }


    #endregion
}

