using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float attackCooldown;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform firePoint2;
    [SerializeField] private GameObject[] fireballs;
    [SerializeField] private GameObject[] fireballs2;
    [SerializeField] private AudioClip fireballSound;
    [SerializeField] private BatteryUIManager batteryUIManager;
    [Header("Enemy Detection")]
    [SerializeField] private float detectionRadius;
    [SerializeField] private LayerMask enemyLayer;
    private float horizontalInput;
    private Animator anim;
    private PlayerMovement playerMovement;
    private float cooldownTimer = Mathf.Infinity;
    private bool attacking;
    private void Awake()
    {
        anim = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
       
    }

    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        if (Input.GetMouseButton(1) && cooldownTimer > attackCooldown && playerMovement.canAttack() && batteryUIManager.getEnergy()>0 &&Time.timeScale > 0)
        {
                Attack();

        }
        if (Input.GetMouseButton(0) && cooldownTimer > attackCooldown && playerMovement.canAttack() && Time.timeScale > 0)
        {
            Attack2();
        }
        cooldownTimer += Time.deltaTime;
        anim.SetBool("nemico", horizontalInput == 0 && isEnemyNearby()&& (!attacking));
    }
    private void Attack()
    {
        attacking=true;
        SoundManager.instance.PlaySound(fireballSound);
        anim.SetTrigger("attack");
        cooldownTimer = 0;
        GameObject fireball = fireballs[FindFireball()];
        fireball.transform.position = firePoint.position;
        fireball.GetComponent<Projectile>().SetDirection(Mathf.Sign(transform.localScale.x));
        batteryUIManager.DecreaseEnergy(1);
        attacking=false;
    }

    private void Attack2()
    {
        attacking=true;
        SoundManager.instance.PlaySound(fireballSound);
        anim.SetTrigger("attack2");
        cooldownTimer = 0;
        // print("AIL");
        GameObject fireball2 = fireballs2[FindFireball2()];
        fireball2.transform.position = firePoint2.position;
        fireball2.GetComponent<Melesht>().SetDirection(Mathf.Sign(transform.localScale.x));
        attacking=false;
    }

    private int FindFireball()
    {
        for (int i = 0; i < fireballs.Length; i++)
        {
            if (!fireballs[i].activeInHierarchy)
                return i;
        }
        return 0;
    }

    private bool isEnemyNearby()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectionRadius, enemyLayer);
        return hits.Length > 0;
    }
    private int FindFireball2()
    {
        for (int j = 0; j < fireballs2.Length; j++)
        {
            if (!fireballs2[j].activeInHierarchy)
                return j;
        }
        return 0;
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
