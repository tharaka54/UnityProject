using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class BaseZombieMovement : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public int maxHealth = 100;
    public int damageToVillage = 10;
    public int resourceReward = 10;

    public AudioClip movementSound;
    public AudioClip deathSound;

    public Transform villageTarget;

    protected NavMeshAgent navMeshAgent;
    protected bool reachedEnd = false;
    protected int currentHealth;
    protected Animator animator;
    protected AudioSource audioSource;
    protected bool isDead = false;
    protected VillageHealth village;
    private bool hasStartedMoving = false;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        village = FindObjectOfType<VillageHealth>();

        currentHealth = maxHealth;

        if (navMeshAgent != null)
        {
            navMeshAgent.speed = moveSpeed;
            navMeshAgent.stoppingDistance = 1f;
            navMeshAgent.acceleration = 8f;
        }

        StartCoroutine(SetupDestination());
    }

    IEnumerator SetupDestination()
    {
        yield return null;

        if (navMeshAgent != null && !navMeshAgent.isOnNavMesh)
        {
            NavMeshHit hit;
            if (NavMesh.SamplePosition(transform.position, out hit, 5.0f, NavMesh.AllAreas))
            {
                navMeshAgent.Warp(hit.position);
            }
            else
            {
                Destroy(gameObject);
                yield break;
            }
        }

        if (villageTarget == null)
        {
            GameObject villageObj = GameObject.FindWithTag("Village");
            if (villageObj != null) villageTarget = villageObj.transform;
        }

        if (navMeshAgent != null && villageTarget != null && navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.SetDestination(villageTarget.position);

            if (audioSource != null && movementSound != null)
            {
                audioSource.clip = movementSound;
                audioSource.loop = true;
                audioSource.Play();
            }

            if (animator != null)
            {
                animator.SetBool("IsWalking", true);
            }
        }
        else
        {

        }
    }

    void Update()
    {
        if (isDead || reachedEnd) return;

        if (navMeshAgent != null && navMeshAgent.velocity.magnitude > 0.1f)
        {
            hasStartedMoving = true;
        }

        if (hasStartedMoving)
        {
            if (villageTarget != null && Vector3.Distance(transform.position, villageTarget.position) <= 1.5f)
            {
                ReachedVillage();
                return;
            }

            if (navMeshAgent != null && navMeshAgent.isOnNavMesh &&
                !navMeshAgent.pathPending &&
                navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance &&
                navMeshAgent.velocity.magnitude < 0.1f) 
            {
                ReachedVillage();
                return;
            }
        }
    }

    void ReachedVillage()
    {
        if (reachedEnd) return;

        reachedEnd = true;

        if (navMeshAgent != null)
        {
            navMeshAgent.isStopped = true;
            navMeshAgent.ResetPath();
        }

        if (animator != null)
        {
            animator.SetBool("IsWalking", false);
        }

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        if (village != null)
        {
            village.TakeDamage(damageToVillage);
        }

        Destroy(gameObject, 0.1f);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        if (navMeshAgent != null)
        {
            navMeshAgent.isStopped = true;
            navMeshAgent.ResetPath();
        }

        Collider zombieCollider = GetComponent<Collider>();
        if (zombieCollider != null)
        {
            zombieCollider.enabled = false;
        }

        if (animator != null)
        {
            animator.SetBool("IsWalking", false);
            animator.SetTrigger("Die");
        }

        if (audioSource != null && deathSound != null)
        {
            audioSource.Stop();
            audioSource.loop = false;
            audioSource.PlayOneShot(deathSound);
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.AddResources(resourceReward);
        }

        Destroy(gameObject, 3f);
    }

    public bool IsDead()
    {
        return isDead;
    }
}