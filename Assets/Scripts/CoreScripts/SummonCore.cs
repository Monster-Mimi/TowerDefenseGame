using System.Collections;
using UnityEngine;

public class SummonCore : MonoBehaviour
{
    int summonCoreLevel = 1;
    float spawnRadius = 2.5f;
    public GameObject meleeSummon;
    float meleeSpawnCooldown = 10;
    void Start()
    {
        if(summonCoreLevel >= 1)
        {
            StartCoroutine(SpawnMeleeSummon());
        }
    }
    private IEnumerator SpawnMeleeSummon()
    {
        while (true)
        {
            if (!CurrentGameData.instance.isWaveActive)
            {
                yield return null;
                continue;
            }
            float randomAngle = Random.Range(0f, 360f);
            float angleInRadians = randomAngle * Mathf.Deg2Rad;
            Vector2 spawnDirection = new Vector2(Mathf.Cos(angleInRadians), Mathf.Sin(angleInRadians));
            Vector2 spawnOffset = spawnDirection * spawnRadius;
            Vector2 finalSpawnPos = transform.position + (Vector3)spawnOffset;
            Instantiate(meleeSummon, finalSpawnPos, Quaternion.identity);
            yield return new WaitForSeconds(meleeSpawnCooldown);
        }
    }
}
