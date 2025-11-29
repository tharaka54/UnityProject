using UnityEngine;

public class TowerShooting : MonoBehaviour
{
    public float range = 5f;
    public float fireRate = 1f;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public AudioClip shootingSound;
    public AudioClip placementSound;

    private float fireCountdown = 0f;
    private Transform target;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource != null && placementSound != null)
        {
            audioSource.PlayOneShot(placementSound);
        }
    }

    void Update()
    {
        if (target == null)
        {
            FindTarget();
            return;
        }

        if (Vector3.Distance(transform.position, target.position) > range)
        {
            target = null;
            return;
        }

        Vector3 direction = target.position - transform.position;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        Vector3 rotation = Quaternion.Lerp(transform.rotation, lookRotation, Time.deltaTime * 5f).eulerAngles;
        transform.rotation = Quaternion.Euler(0f, rotation.y, 0f);

        if (fireCountdown <= 0f)
        {
            Shoot();
            fireCountdown = 1f / fireRate;
        }

        fireCountdown -= Time.deltaTime;
    }

    void FindTarget()
    {
        GameObject[] zombies = GameObject.FindGameObjectsWithTag("Zombie");
        float shortestDistance = Mathf.Infinity;
        GameObject nearestZombie = null;

        foreach (GameObject zombie in zombies)
        {
            float distanceToZombie = Vector3.Distance(transform.position, zombie.transform.position);
            if (distanceToZombie < shortestDistance)
            {
                shortestDistance = distanceToZombie;
                nearestZombie = zombie;
            }
        }

        if (nearestZombie != null && shortestDistance <= range)
        {
            target = nearestZombie.transform;
        }
    }

    void Shoot()
    {
        if (bulletPrefab != null && firePoint != null && target != null)
        {
            Vector3 zombieBodyPosition = target.position + Vector3.up * 5f;

            Vector3 directionToBody = (zombieBodyPosition - firePoint.position).normalized;
            GameObject bulletGO = Instantiate(bulletPrefab, firePoint.position, Quaternion.LookRotation(directionToBody));
            Bullet bullet = bulletGO.GetComponent<Bullet>();

            if (bullet != null)
            {
                bullet.Seek(target);
            }

            if (audioSource != null && shootingSound != null)
            {
                audioSource.PlayOneShot(shootingSound);
            }
        }
    }
}