using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ShooterEnemy : MonoBehaviour
{
    protected Transform currentTarget;
    [SerializeField] private LayerMask targetLayer;
    public float enemySightRadius = 15;
    protected float timeTillNextTargetCheck;
    public float timeBetweenTargetChecks = 0.2f;
    protected Rigidbody2D enemyRb;
    public float stopDistance = 5;
    public float speed = 2;
    [SerializeField] GameObject shooterProjectile;
    public float enemyAttackOffset = 1f;
    public float bulletSpeed = 7;
    public float attackCooldown = 1f;
    protected bool isAttackRunning;
    [SerializeField] private Light2D enemyLight;
    public float attackWindupTime = 0.5f;
    protected virtual void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
    }
    protected virtual void FixedUpdate()
    {
        if(timeTillNextTargetCheck < Time.time)
        {
            FindTarget();
            timeTillNextTargetCheck = Time.time + timeBetweenTargetChecks;
        }
        if(currentTarget != null)
        {
            float distance = Vector2.Distance(transform.position,currentTarget.transform.position);
            if(distance > stopDistance)
            {
                Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
                enemyRb.linearVelocity = direction.normalized * speed;
            }
            else
            {
                enemyRb.linearVelocity = Vector2.zero;
                Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
                Vector3 spawnPos = transform.position + (Vector3)(direction * enemyAttackOffset);
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Quaternion spawnAngle = Quaternion.Euler(0, 0, angle);
                if (isAttackRunning == false)
                {
                    StartCoroutine(SpawnAttack(direction, spawnPos, shooterProjectile, spawnAngle));
                }
            }
        }
    }
    protected IEnumerator SpawnAttack(Vector2 direction, Vector3 spawnPos, GameObject projectile, Quaternion spawnAngle)
    {
        isAttackRunning = true;
        enemyLight.enabled = true;
        yield return new WaitForSeconds(attackWindupTime);
        enemyLight.enabled = false;
        GameObject proj = Instantiate(shooterProjectile, spawnPos, spawnAngle);
        Rigidbody2D projectileRb = proj.GetComponent<Rigidbody2D>();
        projectileRb.linearVelocity = direction * bulletSpeed;
        yield return new WaitForSeconds(attackCooldown);
        isAttackRunning = false;
    }
    protected void FindTarget()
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
                return;
            }
            GameObject[] core = GameObject.FindGameObjectsWithTag("Core");
            if (core.Length > 0)
            {
                currentTarget = core[0].transform;
            }
        }
    }
}
