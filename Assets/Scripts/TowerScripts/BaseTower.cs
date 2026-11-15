using UnityEngine;

public abstract class BaseTower : MonoBehaviour, IUpgradeable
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
    public int towerLevel = 1;
    public int l2cost = 200;
    public int l3cost = 400;
    public int l4cost = 800;
    public int upgradeCost
    {
        get
        {
            Debug.Log("Current towerLevel is: " + towerLevel);
            switch (towerLevel)
            {
                case 1:
                    return l2cost;
                case 2:
                    return l3cost;
                case 3:
                    return l4cost;
                default:
                    return 999;
            }
        }
    }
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
    public void Upgrade()
    {
        Debug.Log(upgradeCost);
        if (upgradeCost > CurrentGameData.instance.money) return;
        CurrentGameData.instance.money -= upgradeCost;
        towerLevel++;
        Debug.Log("running2");
        ApplyUniqueUpgrades();
    }
    protected abstract void ApplyUniqueUpgrades();
}
