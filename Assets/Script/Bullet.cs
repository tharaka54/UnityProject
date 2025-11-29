using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 20;
    private Transform target;

    public void Seek(Transform _target)
    {
        target = _target;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 targetBodyPosition = target.position + Vector3.up * 0.5f;
        Vector3 direction = targetBodyPosition - transform.position;
        float distanceThisFrame = speed * Time.deltaTime;

        if (direction.magnitude <= distanceThisFrame)
        {
            HitTarget();
            return;
        }

        transform.Translate(direction.normalized * distanceThisFrame, Space.World);

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    void HitTarget()
    {
        BaseZombieMovement zombie = target.GetComponent<BaseZombieMovement>();
        if (zombie != null && !zombie.IsDead())
        {
            zombie.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}