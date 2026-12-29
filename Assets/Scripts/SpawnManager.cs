using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.UI;

public class SpawnManager : MonoBehaviour
{
    float meleeRadius = 40f;
    float rangedRadius = 52f;
    public static SpawnManager Instance;
    public int enemyCount;
    public int waveProgression;
    [SerializeField] private List<Wave> waves = new List<Wave>();
    [SerializeField] private Button startWaveButton;
    void Start()
    {
        Instance = this;
        startWaveButton.gameObject.SetActive(true);
        waveProgression++;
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
        if(enemyCount == 0 && waveProgression != 3)
        {
            waveProgression++;
            StartCoroutine(StartWave(CurrentGameData.instance.currentWave));
            return;
        }
        if (waveProgression == 3 && enemyCount == 0)
        {
            waveProgression = 1;
            CurrentGameData.instance.enemyHpMultiplier += (float)(0.1);
            CurrentGameData.instance.moneyDampValue = 1 / CurrentGameData.instance.enemyHpMultiplier;
            CurrentGameData.instance.currentWave++;
            startWaveButton.gameObject.SetActive(true);
        }
    }
    public void StartButton()
    {
        StartCoroutine(StartWave(CurrentGameData.instance.currentWave));
        CurrentGameData.instance.isWaveActive = true;
        startWaveButton.gameObject.SetActive(false);
    }
    IEnumerator StartWave(int currentWave)
    {
        Wave wave = waves[currentWave - 1];
        foreach(EnemyGroup group in wave.enemiesToSpawn)
        {
            if(group.spawnInBack)
            {
                for (int i = 0; i < group.enemyCount; i++)
                {
                    SpawnRangedEnemy(group.enemy);
                    enemyCount++;
                    yield return new WaitForSeconds(0.1f);
                }
            }
            else
            {
                for (int i = 0; i < group.enemyCount; i++)
                {
                    SpawnMeleeEnemy(group.enemy);
                    enemyCount++;
                    yield return new WaitForSeconds(0.1f);
                }
            }
        }
    }
    void OnDisable()
    {
        if (!gameObject.scene.isLoaded) return;
        StopAllCoroutines();
        CancelInvoke();
    }
}
[System.Serializable]
public class Wave
{
    public int waveNumber;
    public List<EnemyGroup> enemiesToSpawn;
}
[System.Serializable]
public class EnemyGroup
{
    public GameObject enemy;
    public int enemyCount;
    public bool spawnInBack;
}