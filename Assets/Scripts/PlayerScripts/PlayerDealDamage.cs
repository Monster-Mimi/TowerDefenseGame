using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Collections;
using UnityEngine;

public class PlayerDealDamage : MonoBehaviour
{
    public int DamageToDeal;
    private HashSet<Collider2D> alreadyHitTargets = new HashSet<Collider2D>();
    void Awake()
    {
        alreadyHitTargets.Clear();
    }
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
        if (enemyValues.finalHitPoints <= 0)
        {
            return;
        }
        int hpBeforeAttack = enemyValues.finalHitPoints;
        enemyValues.finalHitPoints -= DamageToDeal;
        if (enemyValues.finalHitPoints >= 0)
        {
            CurrentGameData.instance.money += (int)(DamageToDeal/2 * CurrentGameData.instance.moneyDampValue);
        }
        else
        {
            CurrentGameData.instance.money += (int)(hpBeforeAttack/2 * CurrentGameData.instance.moneyDampValue);
        }
        if (enemyValues.finalHitPoints <= 0)
        {
            Destroy(target.gameObject);
        }
    }
}
