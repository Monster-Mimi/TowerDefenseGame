using System.Collections;
using System.Reflection;
using UnityEngine;

public class SupportCore : MonoBehaviour
{
    [SerializeField] private LayerMask towerLayer;
    public int buffRadius;
    public float buffAmount;
    public int buffLevel;
    private Transform currentTarget = null;
    public GameObject healingMissile;
    public int projectileOffset;
    public float fireRate;
    void Start()
    {
        StartCoroutine(FindAndBuffAllTowers());
        StartCoroutine(FindTarget());
        StartCoroutine(FireAttack());
    }
    private IEnumerator FindAndBuffAllTowers()
    {
        while (true)
        {
            Collider2D[] allTowersInRadius = Physics2D.OverlapCircleAll(transform.position, buffRadius, towerLayer);
            foreach (Collider2D tower in allTowersInRadius)
            {
                if (tower.gameObject.CompareTag("Tower"))
                {
                    TowerValues towerValues = tower.gameObject.GetComponent<TowerValues>();
                    if (towerValues != null)
                    {
                        towerValues.damageMuiltiplayerFromCore = 1 + (buffAmount * buffLevel);
                    }
                }
            }
            yield return new WaitForSeconds(1);
        }
    }
    private IEnumerator FindTarget()
    {
        while (true)
        {
            int highestHpLost = 0;
            currentTarget = null;
            Collider2D[] allTowersInRadius = Physics2D.OverlapCircleAll(transform.position, buffRadius, towerLayer);
            foreach (Collider2D tower in allTowersInRadius)
            {
                if (tower.gameObject.CompareTag("Tower"))
                {
                    TowerValues towerValuesScript = tower.gameObject.GetComponent<TowerValues>();
                    int hpLost = towerValuesScript.maxHp - towerValuesScript.finalHitPoints;
                    if (hpLost > highestHpLost)
                    {
                        highestHpLost = hpLost;
                        currentTarget = tower.gameObject.transform;
                    }
                }
            }
            yield return new WaitForSeconds(0.5f);
        }
    }
    private IEnumerator FireAttack()
    {
        while(true)
        {
            if(currentTarget == null)
            {
                yield return null;
                continue;
            }
            if (!CurrentGameData.instance.isWaveActive)
            {
                yield return null;
                continue;
            }
            float distance = Vector2.Distance(transform.position, currentTarget.transform.position);
            Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion spawnAngle = Quaternion.Euler(0, 0, angle);
            Vector3 spawnPos = transform.position + (Vector3)(direction * projectileOffset);
            GameObject currentMissile = Instantiate(healingMissile, spawnPos, spawnAngle);
            HealingAttack healingAttackScript = currentMissile.GetComponent<HealingAttack>();
            if (healingAttackScript != null)
            {
                healingAttackScript.target = currentTarget;
            }
            yield return new WaitForSeconds(fireRate);
        }
    }
}
