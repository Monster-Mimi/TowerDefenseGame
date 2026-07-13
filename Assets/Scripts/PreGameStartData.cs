using UnityEngine;
using System.Collections.Generic;

public class PreGameStartData : MonoBehaviour
{
    public static PreGameStartData instance;
    [SerializeField] private System.Collections.Generic.List<string> allowedWeapons;
    private string m_currentWeapon = "Sword";
    public string currentWeapon
    {
        get { return m_currentWeapon; }
        set
        {
            if (allowedWeapons.Contains(value))
            {
                m_currentWeapon = value;
            }
            else
            {
                Debug.LogError("tried to set weapon to an invalid weapon");
            }
        }
    }
    [SerializeField] private List<GameObject> allowedTowers;
    private System.Collections.Generic.List<GameObject> m_currentSelectedTowers = new System.Collections.Generic.List<GameObject>();
    public System.Collections.Generic.List<GameObject> currentSelectedTowers
    {
        get { return m_currentSelectedTowers; }
        set
        {
            if (value != null)
            {
                m_currentSelectedTowers = value;
            }
        }
    }
    public enum StyleMode
    {
        PlayerMode,
        TowerMode,
        BalencedMode
    }
    public StyleMode styleMode = StyleMode.PlayerMode;
    public enum CoreType
    {
        Attack,
        Support,
        Summon
    }
    public CoreType coreType = CoreType.Attack;
    void Awake()
    {
        if(instance == null)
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
