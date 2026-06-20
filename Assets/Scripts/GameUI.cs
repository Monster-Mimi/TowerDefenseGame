using TMPro;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerHealth;
    [SerializeField] private TextMeshProUGUI money;
    void Awake()
    {
        playerHealth.text = "Health:" + CurrentGameData.instance.playerHealth;
        money.text = "Money:" + CurrentGameData.instance.money;
    }
    void OnEnable()
    {
        CurrentGameData.onPlayerHealthChange += ChangeHealthValue;
        CurrentGameData.onMoneyChange += ChangeMoneyValue;
    }
    void OnDisable()
    {
        CurrentGameData.onPlayerHealthChange -= ChangeHealthValue;
        CurrentGameData.onMoneyChange -= ChangeMoneyValue;
    }

    void ChangeHealthValue(int value)
    {
        playerHealth.text = "Health:" + value;
    }
    void ChangeMoneyValue(int value)
    {
        money.text = "Money:" + value;
    }
}
