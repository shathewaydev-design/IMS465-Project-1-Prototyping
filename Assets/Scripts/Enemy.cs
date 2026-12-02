using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class Enemy : MonoBehaviour
{
    public static Enemy Instance;

    public static event Action<AudioSource> OnEnemyShoot;

    public AudioSource enemyAudioSource;

    public Transform player;
    private NavMeshAgent agent;
    [SerializeField] Animator animator;

    [SerializeField] private Transform weaponTip;
    [SerializeField] private GameObject bullet;
    [SerializeField] private float bulletSpeed;

    [SerializeField] private float attackDistance;
    [SerializeField] private float attackCooldown = 1.5f;
    private float attackTimer = 5f;

    private bool isDead;
    private bool isAttacking;

    [SerializeField] private AudioClip gunShot;

    // LAST UPDATE - PROPER ENEMY ROTATION
    [SerializeField] private float rotationSpeed = 360f;
    [SerializeField] private float rotationOffset = 120f;

    private Quaternion targetRotation;


    private void Awake()
    {
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("player").transform;
        agent = GetComponent<NavMeshAgent>();
        animator.SetBool("isRunning", true);
        isDead = false;
        isAttacking = false;
    }

    // Update is called once per frame
    void Update()
    {
        attackTimer -= Time.deltaTime;

        if (isDead)
        {
            agent.isStopped = true;
            return;
        }

        if (isAttacking) // Or whatever condition determines when the enemy should face the player
        {
            RotateTowardsPlayer();
        }

        if (Vector3.Distance(transform.position, player.transform.position) <= attackDistance)
        {
            animator.SetBool("isRunning", false);
            animator.SetTrigger("Shooting");
            Attack();
            isAttacking = true;
        } 
        else
        {
            agent.isStopped = false;
            animator.SetBool("isRunning", true);
            agent.SetDestination(player.transform.position);
            isAttacking = false;

        }


    }

    // LAST UPDATE - PROPER ENEMY ROTATION
    private void RotateTowardsPlayer()
    {
        Vector3 playerDirection = player.position - transform.position;
        playerDirection.y = 0f; // prevent tilting up or down

        targetRotation = Quaternion.LookRotation(playerDirection);
        targetRotation *= Quaternion.Euler(0f, rotationOffset, 0f);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }



    private void Attack()
    {
        // need to face enemy towards player
        // transform.position.Rotate();
        if (isDead)
            return;

        agent.isStopped = true;

        if (attackTimer > 0f)
            return;

        // Reset timer
        attackTimer = attackCooldown;


        Vector3 playerDirection = (player.position - weaponTip.position).normalized;
        //transform.rotation = Quaternion.LookRotation(playerDirection);

        Ray ray = new Ray(weaponTip.position, playerDirection);
        Vector3 targetPoint;


        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            targetPoint = hit.point;

            if (hit.transform.CompareTag("Player"))
            {
                // play anim
                // damage player
                PullTrigger(targetPoint);
                Player.Instance.TakeDamage();

            }

        }
        else
        {
            targetPoint = ray.GetPoint(100f);
        }

        
        //Vector3 playerDirection = (targetPoint - weaponTip.position).normalized;
        //Quaternion.LookRotation(playerDirection);

    }

    private void PullTrigger(Vector3 targetPoint)
    {
        // play gun shot audio clip
        OnEnemyShoot?.Invoke(enemyAudioSource);

        Vector3 shootDirection = (targetPoint - weaponTip.position).normalized;
        // create bullet from gun tip
        GameObject newBullet = Instantiate(bullet, weaponTip.position,
           Quaternion.LookRotation(shootDirection)); // also rotated 90 to look like a real bullet
        // move bullet in direction created earlier
        newBullet.GetComponent<Rigidbody>().linearVelocity = shootDirection * bulletSpeed; 
    }


    public void Death()
    {
        //Debug.Log("Enemy has died!");
        if (isDead)
            return;

        isDead = true;

        GameManager.Instance.DecreaseEnemyCount();
        GameManager.Instance.IncreaseKillCount();

        animator.SetTrigger("Death");
        
        Destroy(gameObject, 5f);
    }

}
