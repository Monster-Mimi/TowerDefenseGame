using System;
using Unity.VisualScripting;
using UnityEngine;

public class SolarPanelTower : BaseTower
{
    private int energyGain = 4;
    private bool isEnergyZapped;
    void Start()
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
    }
}
