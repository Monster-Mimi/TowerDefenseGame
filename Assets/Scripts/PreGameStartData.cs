using System.Collections.Generic;
using UnityEngine;

public class PreGameStartData : MonoBehaviour
{
    public static PreGameStartData instance;
    [SerializeField] private List<string> allowedWeapons;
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
