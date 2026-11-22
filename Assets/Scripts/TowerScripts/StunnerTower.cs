using UnityEngine;

public class StunnerTower : BaseTower
{
    [SerializeField] private GameObject projectile;
    [SerializeField] private int attackSpeed;
    void FixedUpdate()
    {
        if (timeTillNextTargetCheck < Time.time)
        {
            timeTillNextTargetCheck = Time.time + timeDelayBeforeTargetCheck;
            FindTarget();
        }
        if (currentTarget != null)
        {
            if (timeTillNextAttack < Time.time)
            {
                timeTillNextAttack = Time.time + fireRate;
                FireProjectile();
            }
        }
    }
    private void FireProjectile()
    {
        float distance = Vector2.Distance(transform.position, currentTarget.transform.position);
        Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion spawnAngle = Quaternion.Euler(0, 0, angle);
        Vector3 spawnPos = transform.position + (Vector3)(direction * projectileOffset);
        GameObject stunnerAttack = Instantiate(projectile, spawnPos, spawnAngle);
        Rigidbody2D stunnerAttackRb = stunnerAttack.GetComponent<Rigidbody2D>();
        stunnerAttackRb.linearVelocity = direction * attackSpeed;
    }
    protected override void ApplyUniqueUpgrades()
    {
        switch (towerLevel)
        {
            case 2:
                baseFireRate -= 0.2f;
                break;
            case 3:
                baseFireRate -= 0.2f;
                break;
            case 4:
                baseFireRate -= 0.3f;
                break;
            default:
                break;
        }
    }
}