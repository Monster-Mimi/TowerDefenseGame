using UnityEngine;

public class TowerTower : BaseTower
{
    protected override void ApplyUniqueUpgrades()
    {
        TowerValues towerValuesScript = GetComponent<TowerValues>();
        if(towerValuesScript != null )
        {
            switch (towerLevel)
            {
                case 2:
                    towerValuesScript.maxHp = (int)(towerValuesScript.maxHp * 1.25);
                    towerValuesScript.finalHitPoints = towerValuesScript.maxHp;
                    break;
                case 3:
                    towerValuesScript.maxHp = (int)(towerValuesScript.maxHp * 1.25);
                    towerValuesScript.finalHitPoints = towerValuesScript.maxHp;
                    break;
                case 4:
                    towerValuesScript.maxHp = (int)(towerValuesScript.maxHp * 1.5);
                    towerValuesScript.finalHitPoints = towerValuesScript.maxHp;
                    break;
                default:
                    break;
            }
        }
    }
}
