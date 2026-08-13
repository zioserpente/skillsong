using UnityEngine;
using System.Collections;

public class FlyingEnemy : MonoBehaviour
{
    [Header("Movement Parameters")]
    [SerializeField] private float speed;
    [SerializeField] private float explosionRange;
    [SerializeField] private int explosionDamage;
    [SerializeField] private Animator anim;

    [Header("Explosion Parameters")]
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float explosionDelay = 0.2f; // Durata dell'animazione di esplosione

    [Header("Suoni")]
    [SerializeField] private AudioClip explotandoSound;

    // References
    private Transform player;
    private Health playerHealth;
    private bool isExploding = false;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        if (player != null && !isExploding)
        {
            MoveTowardsPlayer();
            CheckExplosion();
        }
    }

    private void MoveTowardsPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;
    }

    private void CheckExplosion()
    {
        if (Vector3.Distance(transform.position, player.position) <= explosionRange)
        {
            StartCoroutine(ExplosionSequence());
        }
    }

    private IEnumerator ExplosionSequence()
    {
        isExploding = true;
        yield return new WaitForSeconds(explosionDelay);
        anim.SetBool("Allah", true);
        SoundManager.instance.PlaySound(explotandoSound);

        RaycastHit2D hit = Physics2D.CircleCast(transform.position, explosionRange, Vector2.zero, 0, playerLayer);
        if (hit.collider != null)
        {
            playerHealth = hit.transform.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(explosionDamage);
            }
        }
        yield return new WaitForSeconds(1);
        Destroy(gameObject); 
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRange);
    }
}
