using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawnTower : MonoBehaviour
{
    private List<GameObject> currentTowers;
    private GameObject Tower;
    private float[] placementCooldown = new float[4];
    void Start()
    {
    currentTowers = PreGameStartData.instance.currentSelectedTowers;
    }
    public void PlayerCallTower(int towerToSpawn)
    {
        if (towerToSpawn >= 0 && towerToSpawn < currentTowers.Count)
        {
            Tower = currentTowers[towerToSpawn];
        }
        else
        {
            return;
        }
        Vector3 spawnPos = transform.position + new Vector3(0, 1f, 0);
        Collider2D[] hitObjects = Physics2D.OverlapBoxAll(spawnPos, new Vector2(2,2),0);
        bool foundNonPlayer = false;
        foreach (Collider2D hit in hitObjects)
        {
            if (!hit.CompareTag("Player"))
            {
                foundNonPlayer = true;
                break; // We found something bad, no need to keep checking
            }
        }
        if (foundNonPlayer)
        {
            return;
        }
        if ( Tower != null )
        {
            TowerValues valuesScript = Tower.GetComponent<TowerValues>();
            if(placementCooldown[towerToSpawn] < Time.time)
            {
                placementCooldown[towerToSpawn] = Time.time + valuesScript.placementCooldown;
            }
            else
            {
                return;
            }
            if( valuesScript.placementCost > CurrentGameData.instance.money)
            {
                return;
            }
            else
            {
                Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y + 1.5f, transform.position.z);
                Instantiate(Tower, spawnPosition , Tower.transform.rotation);
                CurrentGameData.instance.money -= valuesScript.placementCost;
            }
        }
    }
}
