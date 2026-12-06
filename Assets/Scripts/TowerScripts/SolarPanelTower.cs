using System;
using Unity.VisualScripting;
using UnityEngine;

public class SolarPanelTower : BaseTower
{
    private int energyGain = 4;
    private bool isEnergyZapped;
    new void Start()
    {
        CurrentGameData.instance.energy += energyGain;
    }
    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded) return;
        TowerValues towerValuesScript = GetComponent<TowerValues>();
        if(isEnergyZapped == false && towerValuesScript.isPreview == false)
        {
            CurrentGameData.instance.energy -= energyGain;
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name.Contains("CorruptorBeamVisual"))
        {
            isEnergyZapped = true;
            CurrentGameData.instance.energy -= energyGain;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.name.Contains("CorruptorBeamVisual"))
        {
            isEnergyZapped = false;
            CurrentGameData.instance.energy += energyGain;
        }
    }
    protected override void ApplyUniqueUpgrades()
    {
        switch (towerLevel)
        {
            case 2:
                energyGain += 2;
                CurrentGameData.instance.energy += 2;
                break;
            case 3:
                energyGain += 3;
                CurrentGameData.instance.energy += 3;
                break;
            case 4:
                energyGain += 4;
                CurrentGameData.instance.energy += 4;
                break;
            default:
                break;
        }
    }
}
