using System;
using Unity.VisualScripting;
using UnityEngine;

public class SolarPanelTower : MonoBehaviour
{
    private int energyGain = 2;
    private bool isEnergyZapped;
    void Start()
    {
        CurrentGameData.instance.energy += energyGain;
    }
    void OnDestroy()
    {
        if(isEnergyZapped == false)
        {
            CurrentGameData.instance.energy -= energyGain;
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other.gameObject.name);
        if (other.gameObject.name.Contains("CorruptorBeamVisual"))
        {
            Debug.Log("running");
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
}
