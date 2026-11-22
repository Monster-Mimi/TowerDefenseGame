using System.Collections;
using UnityEngine;

public class SpinnerTower : BaseTower
{
    [SerializeField] private GameObject towerAttackPrefab;
    private GameObject towerAttack;
    void Update()
    {
        if(timeTillNextTargetCheck <= Time.time)
        {
            timeTillNextTargetCheck = Time.time + timeDelayBeforeTargetCheck;
            FindTarget();
        }
        if(currentTarget != null)
        {
            float distance = Vector2.Distance(transform.position, currentTarget.transform.position);
            if(distance <= sightRadius && timeTillNextAttack < Time.time)
            {
                timeTillNextAttack = Time.time + fireRate;
                StartCoroutine(Attack());
            }
        }
    }
    private IEnumerator Attack()
    {
        int finalDamage = CalculateDamage(damage);
        towerAttack = Instantiate(towerAttackPrefab, transform.position, Quaternion.identity);
        TowerDealDamage towerDamageScript = towerAttack.GetComponent<TowerDealDamage>();
        if(towerDamageScript != null)
        {
            towerDamageScript.DamageToDeal = finalDamage;
        }
        yield return new WaitForSeconds(0.3f);
        Destroy(towerAttack);
    }
    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded) return;
        Destroy(towerAttack);
    }
    protected override void ApplyUniqueUpgrades()
    {
        switch (towerLevel)
        {
            case 2:
                damage = (int)(damage * 1.25);
                break;
            case 3:
                baseFireRate = (float)(baseFireRate / 1.2);
                damage = (int)(damage * 1.25);
                break;
            case 4:
                damage = (int)(damage * 1.33);
                baseFireRate = (float)(baseFireRate / 1.2);
                break;
            default:
                break;
        }
    }
}
