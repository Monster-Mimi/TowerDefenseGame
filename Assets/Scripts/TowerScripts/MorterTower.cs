using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class MorterTower : BaseTower
{
    [SerializeField] private GameObject markPrefab;
    [SerializeField] private GameObject attackPrefab;
    private GameObject attack;
    private GameObject mark;
    public float deadzoneDistance;
    void Update()
    {
        if(timeTillNextTargetCheck < Time.time)
        {
            timeTillNextTargetCheck = Time.time + timeDelayBeforeTargetCheck;
            FindTarget();
        }
        if(currentTarget!= null)
        {
            float distance = Vector2.Distance(currentTarget.transform.position, transform.position);
            if (distance < sightRadius && timeTillNextAttack < Time.time)
            {
                timeTillNextAttack = Time.time + fireRate;
                StartCoroutine(Attack());
            }
        }
    }
    private IEnumerator Attack()
    {
        int finalDamage = CalculateDamage(damage);
        Vector2 targetPos = currentTarget.transform.position;
        mark = Instantiate(markPrefab, targetPos, Quaternion.identity);
        yield return new WaitForSeconds(1f);
        Destroy(mark);
        attack = Instantiate(attackPrefab, targetPos, Quaternion.identity);
        TowerDealDamage towerDamageScript = attack.GetComponent<TowerDealDamage>();
        towerDamageScript.DamageToDeal = finalDamage;
        yield return new WaitForSeconds(0.3f);
        Destroy(attack);
    }
    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded) return;
        Destroy(mark);
        Destroy(attack);
    }
    public override void FindTarget()
    {
        float shorestDistance = Mathf.Infinity;
        Collider2D[] objectsInView = Physics2D.OverlapCircleAll(transform.position, sightRadius, targetLayer);
        foreach (Collider2D obj in objectsInView)
        {
            float distanceFromPlayer = Vector2.Distance(transform.position, obj.transform.position);
            if(distanceFromPlayer < deadzoneDistance)
            {
                if(obj.transform == currentTarget)
                {
                    currentTarget = null;
                }
                continue;
            }
            if (distanceFromPlayer < shorestDistance)
            {
                shorestDistance = distanceFromPlayer;
                currentTarget = obj.transform;
            }
        }
    }
    protected override void ApplyUniqueUpgrades()
    {
        switch (towerLevel)
        {
            case 2:
                damage = (int)(damage * 1.25);
                break;
            case 3:
                sightRadius = (float)(sightRadius * 1.33);
                baseFireRate = (float)(baseFireRate / 1.2);
                break;
            case 4:
                damage = (int)(damage * 1.33);
                deadzoneDistance = (float)(deadzoneDistance / 1.5);
                break;
        }
    }
}
