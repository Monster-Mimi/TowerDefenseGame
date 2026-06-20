using UnityEngine;

public class EnemyValues : MonoBehaviour
{
    [SerializeField] private int hitPoints;
    public int finalHitPoints;
    void Start()
    {
        finalHitPoints = hitPoints * CurrentGameData.instance.enemyHpMultiplier;
    }
}
