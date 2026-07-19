using UnityEngine;

public class EnemyValues : MonoBehaviour
{
    [SerializeField] private int hitPoints;
    public int finalHitPoints;
    public float stunTime;
    void Start()
    {
        finalHitPoints = hitPoints * CurrentGameData.instance.enemyHpMultiplier;
    }
    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded) return;
        if (SpawnManager.Instance != null)
        {
            SpawnManager.Instance.LowerEnemyCount();
        }
    }
}
