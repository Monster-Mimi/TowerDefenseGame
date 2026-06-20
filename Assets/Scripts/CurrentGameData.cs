using System;
using UnityEngine;

public class CurrentGameData : MonoBehaviour
{
    public static CurrentGameData instance;
    private int m_maxPlayerHealth;
    public int maxPlayerHealth
    {
        get { return m_maxPlayerHealth; }
        set
        {
            if(value > 0)
            {
                m_maxPlayerHealth = value;
                if(m_playerHealth == 0)
                {
                    playerHealth = m_maxPlayerHealth;
                }
            }
        }
    }
    public static event Action<int> onPlayerHealthChange;
    private int m_playerHealth;
    public int playerHealth
    {
        get { return m_playerHealth; }
        set
        {
            if( value >= 0 )
            {
                m_playerHealth = value;
                onPlayerHealthChange?.Invoke( m_playerHealth );
            }
        }
    }
    public static event Action<int> onMoneyChange;
    private int m_Money;
    public int money
    {
        get { return m_Money; }
        set
        {
            if (value >= 0)
            {
                m_Money = value;
                onMoneyChange?.Invoke(m_Money);
            }
        }
    }
    private int m_enemyHpMultiplier = 1;
    public int enemyHpMultiplier
    {
        get { return m_enemyHpMultiplier; }
        set
        {
            if(value >= 1)
            {
                m_enemyHpMultiplier = value;
            }
        }
    }
    private int m_playerDamageMultiplier = 1;
    public int playerDamageMultiplier
    {
        get { return m_playerDamageMultiplier; }
        set
        {
            if (value > 0)
            {
                m_playerDamageMultiplier = value;
            }
        }
    }
    private int m_enemyDamageMultiplier = 1;
    public int enemyDamageMultiplier
    {
        get { return m_enemyDamageMultiplier; }
        set
        {
            if (value > 0)
            {
                m_enemyDamageMultiplier = value;
            }
        }
    }
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }
}
