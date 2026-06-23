using System.Collections;
using UnityEngine;

public class ShooterEnemy : MonoBehaviour
{
    private Transform currentTarget;
    [SerializeField] private LayerMask targetLayer;
    private float enemySightRadius = 15;
    private float timeTillNextTargetCheck;
    private float timeBetweenTargetChecks;
    private Rigidbody2D enemyRb;
    private float stoppingDistance = 5;
    private float speed = 2;
    [SerializeField] GameObject shooterProjectile;
    private float enemyAttackOffset = 1f;
    private float bulletSpeed = 7;
    private float attackCooldown = 1f;
    private bool isAttackRunning;
    void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        if(timeTillNextTargetCheck < Time.time)
        {
            FindTarget();
            timeTillNextTargetCheck = Time.time + timeBetweenTargetChecks;
        }
        if(currentTarget != null)
        {
            float distance = Vector2.Distance(transform.position,currentTarget.transform.position);
            if(distance > stoppingDistance)
            {
                Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
                enemyRb.linearVelocity = direction.normalized * speed;
            }
            else
            {
                enemyRb.linearVelocity = Vector2.zero;
                Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
                Vector3 spawnPos = transform.position + (Vector3)(direction * enemyAttackOffset);
                if(isAttackRunning == false)
                {
                    StartCoroutine(SpawnAttack(direction, spawnPos, shooterProjectile));
                }
            }
        }
    }
    private IEnumerator SpawnAttack(Vector2 direction, Vector3 spawnPos, GameObject projectile)
    {
        isAttackRunning = true;
        GameObject proj = Instantiate(shooterProjectile, spawnPos, shooterProjectile.transform.rotation);
        Rigidbody2D projectileRb = proj.GetComponent<Rigidbody2D>();
        projectileRb.linearVelocity = direction * bulletSpeed;
        yield return new WaitForSeconds(attackCooldown);
        isAttackRunning = false;
    }
    private void FindTarget()
    {
        float shorestDistance = Mathf.Infinity;
        Collider2D[] objectsInView = Physics2D.OverlapCircleAll(transform.position, enemySightRadius, targetLayer);
        foreach (Collider2D obj in objectsInView)
        {
            float distanceFromPlayer = Vector2.Distance(transform.position, obj.transform.position);
            if (distanceFromPlayer < shorestDistance)
            {
                shorestDistance = distanceFromPlayer;
                currentTarget = obj.transform;
            }
        }
        if (currentTarget == null)
        {
            GameObject[] player = GameObject.FindGameObjectsWithTag("Player");
            if(player.Length > 0)
            {
                currentTarget = player[0].transform;
            }
        }
    }
}
