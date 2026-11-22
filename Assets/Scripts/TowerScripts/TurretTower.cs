using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class TurretTower : BaseTower
{
    [SerializeField] private GameObject projectile;
    [SerializeField] private int attackSpeed;
    void FixedUpdate()
    {
        if(timeTillNextTargetCheck < Time.time)
        {
            timeTillNextTargetCheck = Time.time + timeDelayBeforeTargetCheck;
            FindTarget();
        }
        if(currentTarget != null)
        {
            if(timeTillNextAttack < Time.time)
            {
                timeTillNextAttack = Time.time + fireRate;
                FireProjectile();
            }
        }
    }
    private void FireProjectile()
    {
        int damageValue = CalculateDamage(damage);
        float distance = Vector2.Distance(transform.position, currentTarget.transform.position);
        Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion spawnAngle = Quaternion.Euler(0, 0, angle);
        Vector3 spawnPos = transform.position + (Vector3)(direction * projectileOffset);
        GameObject turretAttack = Instantiate(projectile, spawnPos, spawnAngle);
        Rigidbody2D turretAttackRb = turretAttack.GetComponent<Rigidbody2D>();
        turretAttackRb.linearVelocity = direction * attackSpeed;
        TowerDealDamage turretDamageScript = turretAttack.GetComponent<TowerDealDamage>();
        turretDamageScript.DamageToDeal = damageValue;
    }
    protected override void ApplyUniqueUpgrades()
    {
        string cleanName = gameObject.name.Replace("(Clone)", "").Trim();
        switch (cleanName)
        {
            case "Turret":
                switch (towerLevel)
                {
                    case 2:
                        damage = (int)(damage * 1.3);
                        sightRadius = (float)(sightRadius * 1.1);
                        break;
                    case 3:
                        damage = (int)(damage * 1.3f);
                        sightRadius = (float)(sightRadius * 1.1);
                        break;
                    case 4:
                        damage = (int)(damage * 1.3f);
                        sightRadius = (float)(sightRadius * 1.1);
                        baseFireRate = (float)(baseFireRate / 1.2);
                        break;
                    default:
                        return;
                }
                break;
            case "Minigunner":
                switch (towerLevel)
                {
                    case 2:
                        damage = (int)(damage * 1.15);
                        sightRadius = (int)(sightRadius * 1.2);
                        break;
                    case 3:
                        baseFireRate = (float)(baseFireRate / 1.15);
                        damage = (int)(damage * 1.1);
                        break;
                    case 4:
                        damage = (int)(damage * 1.5);
                        sightRadius = (int)(sightRadius * 1.15);
                        break;
                    default:
                        break;
                }
                break;
            default:
                break;
        }
    }
}
