using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDealDamage : MonoBehaviour
{
    [SerializeField] private int DamageToDeal;
    private List<Collider2D> alreadyHitTargets = new List<Collider2D>();
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            CheckIfCanHitTarget(other);
        }
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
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
        EnemyValues enemyValues = target.GetComponent<EnemyValues>();
        int hpBeforeAttack = enemyValues.finalHitPoints;
        enemyValues.finalHitPoints -= DamageToDeal * CurrentGameData.instance.playerDamageMultiplier;
        if (enemyValues.finalHitPoints >= 0)
        {
            CurrentGameData.instance.money += DamageToDeal;
        }
        else
        {
            CurrentGameData.instance.money += hpBeforeAttack;
        }
        if (enemyValues.finalHitPoints <= 0)
        {
            Destroy(target.gameObject);
        }
    }
}
