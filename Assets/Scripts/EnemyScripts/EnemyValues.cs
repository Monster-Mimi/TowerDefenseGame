using UnityEngine;

public class EnemyValues : MonoBehaviour
{
    [SerializeField] private int hitPoints;
    public int finalHitPoints;
    public float stunTime;
    public float stopDistince;
    public int enemyDamage;
    public float fireRate;
    public string enemyName;
    void Start()
    {
        finalHitPoints = (int)(hitPoints * CurrentGameData.instance.enemyHpMultiplier);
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
