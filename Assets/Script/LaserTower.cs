using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserTower : MonoBehaviour
{
    public float range = 6f;
    public int damagePerSecond = 10;
    public LineRenderer laserLine;
    public Transform firePoint;
    public AudioClip laserSound;
    public AudioClip placementSound;

    private Transform target;
    private float damageTimer = 0f;
    private AudioSource audioSource;
    private bool isShooting = false;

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
            if (target == null)
            {
                if (laserLine != null)
                    laserLine.enabled = false;

                StopLaserSound();
                return;
            }
        }

        if (Vector3.Distance(transform.position, target.position) > range)
        {
            target = null;
            return;
        }

        RotateToTarget();
        ShootLaser();
    }

    void FindTarget()
    {
        GameObject[] zombies = GameObject.FindGameObjectsWithTag("Zombie");
        float shortestDistance = Mathf.Infinity;
        GameObject nearestZombie = null;

        foreach (GameObject zombie in zombies)
        {
            if (zombie != null && zombie.activeInHierarchy)
            {
                float distanceToZombie = Vector3.Distance(transform.position, zombie.transform.position);
                if (distanceToZombie < shortestDistance && distanceToZombie <= range)
                {
                    shortestDistance = distanceToZombie;
                    nearestZombie = zombie;
                }
            }
        }

        if (nearestZombie != null)
        {
            target = nearestZombie.transform;
        }
    }

    void RotateToTarget()
    {
        if (target == null) return;

        Vector3 direction = target.position - transform.position;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        Vector3 rotation = Quaternion.Lerp(transform.rotation, lookRotation, Time.deltaTime * 5f).eulerAngles;
        transform.rotation = Quaternion.Euler(0f, rotation.y, 0f);
    }

    void ShootLaser()
    {
        if (target == null) return;

        Vector3 zombieBodyPosition = target.position + Vector3.up * 0.5f;

        if (laserLine != null)
        {
            laserLine.enabled = true;
            laserLine.SetPosition(0, firePoint.position);
            laserLine.SetPosition(1, zombieBodyPosition);
        }

        if (!isShooting && audioSource != null && laserSound != null)
        {
            audioSource.clip = laserSound;
            audioSource.loop = true;
            audioSource.Play();
            isShooting = true;
        }

        damageTimer += Time.deltaTime;
        if (damageTimer >= 0.5f)
        {
            BaseZombieMovement zombie = target.GetComponent<BaseZombieMovement>();

            if (zombie != null)
            {
                zombie.TakeDamage(damagePerSecond / 2);
            }

            damageTimer = 0f;
        }
    }

    void StopLaserSound()
    {
        if (isShooting && audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
            isShooting = false;
        }
    }
}