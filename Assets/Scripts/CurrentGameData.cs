using System;
using Unity.Mathematics;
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
    private int m_Money = 100000;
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
    public static event Action<int> onEnergyChange;
    private int m_Energy;
    public int energy
    {
        get { return m_Energy; }
        set
        {
            if(value >= 0)
            {
                m_Energy = value;
                onEnergyChange?.Invoke(m_Energy);
            }
        }
    }
    public static event Action<int> onEnergyInUseChange;
    private int m_EnergyInUse;
    public int energyInUse
    {
        get { return m_EnergyInUse; }
        set
        {
            if (value >= 0)
            {
                m_EnergyInUse = value;
                onEnergyInUseChange?.Invoke(m_EnergyInUse);
            }
        }
    }
    private float m_enemyHpMultiplier = 1;
    public float enemyHpMultiplier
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
    private float m_playerDamageMultiplier = 1;
    public float playerDamageMultiplier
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
    public static event Action<int> onWaveChange;
    private int m_currentWave = 1;
    public int currentWave
    {
        get { return m_currentWave; }
        set
        {
            if(value > m_currentWave)
            {
                m_currentWave = value;
                onWaveChange?.Invoke(m_currentWave);
            }
        }
    }
    public bool isWaveActive;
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
    public int playerLevel = 1;
    public float moneyDampValue = 1;
}
