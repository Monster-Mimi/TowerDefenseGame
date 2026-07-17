using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class RailgunTower : BaseTower
{
    [SerializeField] private GameObject projectile;
    private GameObject railgunAttack;
    void FixedUpdate()
    {
        if(timeTillNextTargetCheck < Time.time)
        {
            FindTarget();
            timeTillNextTargetCheck = Time.time + timeDelayBeforeTargetCheck;
        }
        if(timeTillNextAttack < Time.time && currentTarget != null)
        {
            StartCoroutine(FireProjectile());
            timeTillNextAttack = Time.time + fireRate;
        }
    }
    private IEnumerator FireProjectile()
    {
        int damageValue = damage;
        if (PreGameStartData.instance.styleMode == PreGameStartData.StyleMode.PlayerMode)
        {
            damageValue = damageValue / 2;
        }
        else if (PreGameStartData.instance.styleMode == PreGameStartData.StyleMode.TowerMode)
        {
            damageValue = damageValue * 2;
        }
        TowerValues towerValuesScript = GetComponent<TowerValues>();
        damageValue = (int)(damageValue * towerValuesScript.damageMuiltiplayerFromCore);
        float distance = Vector2.Distance(transform.position, currentTarget.transform.position);
        Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion spawnAngle = Quaternion.Euler(0, 0, angle);
        Vector3 spawnPos = transform.position + (Vector3)(direction * projectileOffset);
        railgunAttack = Instantiate(projectile, spawnPos, spawnAngle);
        TowerDealDamage railgunDamageScript = railgunAttack.GetComponent<TowerDealDamage>();
        railgunDamageScript.DamageToDeal = damageValue;
        yield return new WaitForSeconds(0.5f);
        Destroy(railgunAttack);
    }
    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded) return;
        if (railgunAttack != null)
        {
            Destroy(railgunAttack);
        }
    }
}
