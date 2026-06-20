using System.Collections.Generic;
using UnityEngine;

public class EnemyDealDamage : MonoBehaviour
{
    [SerializeField] private int DamageToDeal;
    private List<Collider2D> alreadyHitTargets = new List<Collider2D>();
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Core") || other.gameObject.CompareTag("Tower"))
        {
            CheckIfCanHitTarget(other);
        }
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Core") || other.gameObject.CompareTag("Tower"))
        {
            CheckIfCanHitTarget(other);
        }
    }
    void CheckIfCanHitTarget(Collider2D target)
    {
        if (alreadyHitTargets.Contains(target))
        {
            return;
        }
        alreadyHitTargets.Add(target);
        TowerValues enemyValues = target.GetComponent<TowerValues>();
        enemyValues.finalHitPoints -= DamageToDeal * CurrentGameData.instance.enemyDamageMultiplier;
        if (enemyValues.finalHitPoints <= 0)
        {
            Destroy(target.gameObject);
        }
    }
}
