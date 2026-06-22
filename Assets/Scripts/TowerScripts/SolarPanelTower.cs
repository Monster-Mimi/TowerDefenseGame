using System;
using UnityEngine;

public class SolarPanelTower : MonoBehaviour
{
    private int energyGain = 2;
    void Start()
    {
        CurrentGameData.instance.energy += energyGain;
    }
    void OnDestroy()
    {
        CurrentGameData.instance.energy -= energyGain;
    }
}
