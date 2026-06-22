using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class TurretTower : MonoBehaviour
{
    private Transform currentTarget;
    private float sightRadius = 5f;
    [SerializeField] private LayerMask targetLayer;
    private float timeTillNextTargetCheck = 0;
    private float timeDelayBeforeTargetCheck = 0.25f;
    private float timeTillNextAttack = 0f;
    private float fireRateSlowDown = 0.2f;
    private float baseFireRate = 1f;
    private float fireRate
    {
        get
        {
            if(CurrentGameData.instance.energy >= CurrentGameData.instance.energyInUse)
            {
                return baseFireRate;
            }
            int excessEnergy = CurrentGameData.instance.energyInUse - CurrentGameData.instance.energy;
            return baseFireRate + (excessEnergy * fireRateSlowDown);
        }
    }
    [SerializeField] GameObject projectile;
    private float projectileOffset = 1.5f;
    private float attackSpeed = 7f;
    private int damage = 10;
    private float damageMuiltiplayer = 1;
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
    private void FindTarget()
    {
        float shorestDistance = Mathf.Infinity;
        Collider2D[] objectsInView = Physics2D.OverlapCircleAll(transform.position, sightRadius, targetLayer);
        foreach (Collider2D obj in objectsInView)
        {
            float distanceFromPlayer = Vector2.Distance(transform.position, obj.transform.position);
            if (distanceFromPlayer < shorestDistance)
            {
                shorestDistance = distanceFromPlayer;
                currentTarget = obj.transform;
            }
        }
    }
    private void FireProjectile()
    {
        int damageValue = damage;
        if (PreGameStartData.instance.playerAttackMode)
        {
            damageValue = damageValue / 2;
        }
        else if (PreGameStartData.instance.playerTowerMode)
        {
            damageValue = damageValue * 2;
        }
        damageValue = (int)(damageValue * damageMuiltiplayer);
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
}
