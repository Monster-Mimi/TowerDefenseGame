using UnityEngine;

public class TowerValues : MonoBehaviour
{
    [SerializeField] private int hitPoints;
    public int finalHitPoints;
    void Start()
    {
        finalHitPoints = hitPoints;
    }
}
