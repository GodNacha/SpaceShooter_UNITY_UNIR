using UnityEngine;
using System.Collections;

public class EnemyBullet : MonoBehaviour
{
    [Header("Bullet")]
    public bool isPowerUpBullet = false;

    [Header("References")]
    public PlayerController player;
    public GameManager gameManager;

    [Header("Audio Settings")]
    public AudioSource bulletAudio;
    public AudioClip bigLaserSound;



    private void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<PlayerController>();

        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        if (bulletAudio == null)
        {
            bulletAudio = GameObject.Find("SFX").GetComponent<AudioSource>();
            
        }

        if (isPowerUpBullet)
        {
            StartCoroutine(LaserBullet());
        }
    }


    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isPowerUpBullet && !player.dead)
        {
            
            player.TakeDamage(1); //Daño hecho al jugador

            gameManager.RestScore(1); //Restar puntos al jugador 

            Destroy(gameObject);
        }

        if (collision.CompareTag("Player") && player.dead)
        {
            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Dead Zone") && !isPowerUpBullet)
        {
            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Player") && isPowerUpBullet && !player.dead)
        {
            player.TakeDamage(2); //Daño hecho al jugador

            gameManager.RestScore(1); //Restar puntos al jugador 

        }
    }

    IEnumerator LaserBullet()
    {
        bulletAudio.PlayOneShot(bigLaserSound);
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }
}
