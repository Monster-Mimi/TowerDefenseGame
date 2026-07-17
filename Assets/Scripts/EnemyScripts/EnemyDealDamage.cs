using System.Collections.Generic;
using UnityEngine;

public class EnemyDealDamage : MonoBehaviour
{
    [SerializeField] private int DamageToDeal;
    private List<Collider2D> alreadyHitTargets = new List<Collider2D>();
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Core") || other.gameObject.CompareTag("Tower") || other.gameObject.CompareTag("Summon"))
        {
            CheckIfCanHitTarget(other);
        }
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Core") || other.gameObject.CompareTag("Tower") || other.gameObject.CompareTag("Summon"))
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
        TowerValues towerValues = target.GetComponent<TowerValues>();
        towerValues.finalHitPoints -= DamageToDeal * CurrentGameData.instance.enemyDamageMultiplier;
        if (towerValues.finalHitPoints <= 0)
        {
            Destroy(target.gameObject);
        }
    }
    void OnDisable()
    {
        if (!gameObject.scene.isLoaded) return;
        alreadyHitTargets.Clear();
    }
}
