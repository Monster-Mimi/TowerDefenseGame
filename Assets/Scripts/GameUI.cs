using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerHealth;
    [SerializeField] private TextMeshProUGUI money;
    [SerializeField] private TextMeshProUGUI energy;
    [SerializeField] private TextMeshProUGUI energyInUse;
    [SerializeField] private TextMeshProUGUI wave;
    [SerializeField] private TextMeshProUGUI[] Towers;
    [SerializeField] private TextMeshProUGUI[] TowerData;
    private GameObject[] player;
    private PlayerSpawnTower spawnTowerScript;
    

    void Awake()
    {
        playerHealth.text = "Health:" + CurrentGameData.instance.playerHealth;
        money.text = "Money:" + CurrentGameData.instance.money;
        energy.text = "Energy:" + CurrentGameData.instance.energy;
        energyInUse.text = "Energy In Use:" + CurrentGameData.instance.energyInUse;
        wave.text = "Wave:" + CurrentGameData.instance.currentWave;
        for(int i = 0; i < PreGameStartData.instance.currentSelectedTowers.Count; i++)
        {
            GameObject tower = PreGameStartData.instance.currentSelectedTowers[i];
            Towers[i].text = (i+1).ToString() + ":" + tower.name;
            TowerValues towerValuesScript = tower.GetComponent<TowerValues>();
            TowerData[i].text = "$" + towerValuesScript.placementCost + ",E" + towerValuesScript.energyUse; 
        }
    }
    void OnEnable()
    {
        CurrentGameData.onPlayerHealthChange += ChangeHealthValue;
        CurrentGameData.onMoneyChange += ChangeMoneyValue;
        CurrentGameData.onEnergyChange += ChangeEnergyValue;
        CurrentGameData.onEnergyInUseChange += ChangeEnergyInUseValue;
        CurrentGameData.onWaveChange += ChangeWaveValue;
    }
    void OnDisable()
    {
        if (!gameObject.scene.isLoaded) return;
        CurrentGameData.onPlayerHealthChange -= ChangeHealthValue;
        CurrentGameData.onMoneyChange -= ChangeMoneyValue;
        CurrentGameData.onEnergyChange -= ChangeEnergyValue;
        CurrentGameData.onEnergyInUseChange -= ChangeEnergyInUseValue;
        CurrentGameData.onWaveChange -= ChangeWaveValue;

    }
    void ChangeHealthValue(int value)
    {
        playerHealth.text = "Health:" + value;
    }
    void ChangeMoneyValue(int value)
    {
        money.text = "Money:" + value;
    }
    void ChangeEnergyValue(int value)
    {
        energy.text = "Energy:" + value;
    }
    void ChangeEnergyInUseValue(int value)
    {
        energyInUse.text = "Energy In Use:" + value;
    }
    void ChangeWaveValue(int value)
    {
        wave.text = "Wave:" + value;
    }
    public void TowerButton(int value)
    {
        player = GameObject.FindGameObjectsWithTag("Player");
        if (player.Length == 0) return;
        spawnTowerScript = player[0].gameObject.GetComponent<PlayerSpawnTower>();
        spawnTowerScript.CreateTowerPreview(value);
    }
}
