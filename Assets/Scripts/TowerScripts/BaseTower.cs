using UnityEngine;

public class BaseTower : MonoBehaviour
{
    public Transform currentTarget;
    public float sightRadius;
    public LayerMask targetLayer;
    public float timeTillNextTargetCheck;
    public float timeDelayBeforeTargetCheck;
    public float timeTillNextAttack;
    public float fireRateSlowDown;
    public float baseFireRate;
    public string towerName;
    public float fireRate
    {
        get
        {
            if (CurrentGameData.instance.energy >= CurrentGameData.instance.energyInUse)
            {
                return baseFireRate;
            }
            int excessEnergy = CurrentGameData.instance.energyInUse - CurrentGameData.instance.energy;
            return baseFireRate + (excessEnergy * fireRateSlowDown);
        }
    }
    public float projectileOffset;
    public int damage;
    public virtual void FindTarget()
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
    public int CalculateDamage(int damage)
    {
        float finalDamage = damage;
        if (PreGameStartData.instance.styleMode == PreGameStartData.StyleMode.PlayerMode)
        {
            finalDamage /= 2;
        }
        else if (PreGameStartData.instance.styleMode == PreGameStartData.StyleMode.TowerMode)
        {
            finalDamage *= 1.5f;
        }
        TowerValues towerValuesScript = GetComponent<TowerValues>();
        if (towerValuesScript != null)
        {
            finalDamage = finalDamage * towerValuesScript.damageMuiltiplayerFromCore;
        }
        return (int)(finalDamage);
    }
}
