using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    float meleeRadius = 20f;
    float rangedRadius = 25f;
    public static SpawnManager Instance;
    public int enemyCount;
    [SerializeField] private List<Wave> waves = new List<Wave>();
    void Start()
    {
        Instance = this;
        StartCoroutine(StartWave(CurrentGameData.instance.currentWave));
    }
    void SpawnMeleeEnemy(GameObject meleeEnemy)
    {
        Vector2 spawnPos = GenerateRandomPosition(meleeRadius);
        Instantiate(meleeEnemy, spawnPos, Quaternion.identity);
    }
    void SpawnRangedEnemy(GameObject rangedEnemy)
    {
        Vector2 spawnPos = GenerateRandomPosition(rangedRadius);
        Instantiate(rangedEnemy, spawnPos, Quaternion.identity);
    }
    Vector2 GenerateRandomPosition(float radius)
    {
        float randomAngle = Random.Range(0.0f, Mathf.PI * 2);
        float x = Mathf.Cos(randomAngle) * radius;
        float y = Mathf.Sin(randomAngle) * radius;
        Vector2 position = new Vector2(x, y);
        return position;
    }
    public void LowerEnemyCount()
    {
        enemyCount--;
        if(enemyCount == 0)
        {
            CurrentGameData.instance.currentWave++;
            StartCoroutine(StartWave(CurrentGameData.instance.currentWave));
        }
    }
    IEnumerator StartWave(int currentWave)
    {
        Wave wave = waves[currentWave - 1];
        List<GameObject> meleeEnemies = wave.meleeEnemiesToSpawn;
        List<GameObject> rangedEnemies = wave.rangedEnemiesToSpawn;
        enemyCount = meleeEnemies.Count + rangedEnemies.Count;
        foreach(GameObject meleeEnemy in meleeEnemies)
        {
            SpawnMeleeEnemy(meleeEnemy);
            yield return new WaitForSeconds(0.1f);
        }
        foreach(GameObject rangedEnemy in rangedEnemies)
        {
            SpawnRangedEnemy(rangedEnemy);
            yield return new WaitForSeconds(0.1f);
        }
    }
}
[System.Serializable]
public class Wave
{
    public int waveNumber;
    public List<GameObject> meleeEnemiesToSpawn;
    public List<GameObject> rangedEnemiesToSpawn;
}
