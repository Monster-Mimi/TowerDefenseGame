using TMPro;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerHealth;
    [SerializeField] private TextMeshProUGUI money;
    [SerializeField] private TextMeshProUGUI energy;
    [SerializeField] private TextMeshProUGUI energyInUse;
    [SerializeField] private TextMeshProUGUI wave;
    void Awake()
    {
        playerHealth.text = "Health:" + CurrentGameData.instance.playerHealth;
        money.text = "Money:" + CurrentGameData.instance.money;
        energy.text = "Energy:" + CurrentGameData.instance.energy;
        energyInUse.text = "Energy In Use:" + CurrentGameData.instance.energyInUse;
        wave.text = "Wave:" + CurrentGameData.instance.currentWave;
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
}
