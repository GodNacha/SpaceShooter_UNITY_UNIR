using NUnit.Framework;
using System.Collections;
using UnityEngine;

public class PowerUP : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip powerUpClip;
    public AudioClip powerFinishedClip;

    [Header("Power-Up Settings")]
    public string powerUpType; // Tipo de power-up (e.g., "Speed", "Health", etc.)
    public float timerLife = 5f; // Duración del power-up en segundos

    [Header("References")]
    public PlayerController player;

    [Header("Animator")]
    public Animator playerAnimator;

    private bool isActive = false; // Para evitar que el power-up se active varias veces
    private Rigidbody2D rb;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        playerAnimator = GameObject.FindGameObjectWithTag("Player").GetComponent<Animator>();

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        }

        if (audioSource == null)
        {
            audioSource = GameObject.Find("SFX").GetComponent<AudioSource>();
        }

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isActive && !player.dead)
        {
            isActive = true; // Marcar como activo para evitar múltiples activaciones
            PowerUpEffect(powerUpType); // Aplicar el efecto del power-up al jugador que depende del nombre de este

            audioSource.PlayOneShot(powerUpClip); // Reproducir el sonido del power-up

            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.enabled = false; // Ocultar el sprite del power-up para indicar que ha sido recogido
        
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero; // Detener el movimiento del power-up
            }

        }

        if (collision.gameObject.CompareTag("Dead Zone"))
        {
            Destroy(gameObject); // Destruir el power-up si cae en la zona de muerte
        }

    }

    void PowerUpEffect(string powerUpType)
    {
        switch (powerUpType)
        {
            case "PlayerSpeed":
                player.speed += 4f; // Aumenta la velocidad del jugador
                playerAnimator.SetBool("PowerMove", true);
                StartCoroutine(TimeEffect(powerUpType)); 
                break;
            case "Health":
                player.AddLife(1); // Aumenta la salud del jugador
                break;
            case "BulletSpeed":
                player.shootCooldown = 0.25f; // Aumenta la velocidad de las balas del jugador
                playerAnimator.SetBool("PowerBullet", true);
                player.normalShoot = false; // Cambia a disparo super
                StartCoroutine(TimeEffect(powerUpType));
                break;
            default:
                Debug.LogWarning("Tipo de power-up desconocido: " + powerUpType);
                break;
        }
    }

    public IEnumerator TimeEffect(string powerUpType)
    {
        yield return new WaitForSeconds(timerLife);

        switch (powerUpType)
        {
            case "PlayerSpeed":
                player.speed -= 4f; // 
                playerAnimator.SetBool("PowerMove", false); 
                break;
            case "BulletSpeed":
                player.shootCooldown = 0.5f; // 
                playerAnimator.SetBool("PowerBullet", false);
                player.normalShoot = true; // Cambia a disparo super
                break;
            default:
                Debug.LogWarning("Tipo de power-up desconocido: " + powerUpType);
                break;
        }

        audioSource.PlayOneShot(powerFinishedClip); // Reproducir el sonido de que el power-up ha terminado

        Destroy(gameObject); // Destruye el power-up después de que su efecto termine

    }


}
