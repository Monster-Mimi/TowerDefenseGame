using System.Collections;
using UnityEngine;

public class EngineerEnemy : BasicMeleeEnemy
{
    private bool isCurrentlySpawning;
    public float spawnCooldown;
    [SerializeField] private GameObject rusher;
    [SerializeField] private GameObject charger;
    public bool spawnCharger;
    public float meleeAttackRange;
    private bool isInMeleeRange;
    protected override void FixedUpdate()
    {
        if (timeTillNextCheck < Time.time)
        {
            timeTillNextCheck = Time.time + intervalForCheck;
            FindTarget();
        }
        if (currentTarget != null)
        {
            float distance = Vector2.Distance(transform.position, currentTarget.transform.position);
            if (distance > stopDistance)
            {
                direction = (currentTarget.transform.position - transform.position).normalized;
                enemyRb.linearVelocity = direction * enemySpeed;
            }
            else
            {
                direction = (currentTarget.transform.position - transform.position).normalized;
                enemyRb.linearVelocity = Vector2.zero;
                Vector3 spawnPos = transform.position + (Vector3)(direction * enemyAttackOffset);
                if (isCurrentlySpawning == false)
                {
                    if (spawnCharger == false && isInMeleeRange == false)
                    {
                        isCurrentlySpawning = true;
                        StartCoroutine(SpawnEnemy(rusher, spawnPos));
                        spawnCharger = !spawnCharger;
                    }
                    else if( spawnCharger == true && isInMeleeRange == false)
                    {
                        isCurrentlySpawning = true;
                        StartCoroutine(SpawnEnemy(charger, spawnPos));
                        spawnCharger = !spawnCharger;
                    }
                    else
                    {
                        isCurrentlySpawning = true;
                        StartCoroutine(Wait());
                    }
                }
                if(distance < meleeAttackRange )
                {
                    isInMeleeRange = true;
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                    Quaternion spawnAngle = Quaternion.Euler(0, 0, angle);
                    if(isAttackRunning == false)
                    {
                        StartCoroutine(SpawnAttack(enemyAttackPrefab, spawnPos, spawnAngle));
                    }
                }
                else
                {
                    isInMeleeRange = false;
                }
            }
        }
    }
    private IEnumerator SpawnEnemy(GameObject enemyToSpawn, Vector2 spawnPos)
    {
        Instantiate(enemyToSpawn,spawnPos,Quaternion.identity);
        yield return new WaitForSeconds(spawnCooldown);
        isCurrentlySpawning = false;
        GameObject player = GameObject.FindWithTag("player");
        SpawnManager.Instance.enemyCount++;
    }
    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(spawnCooldown);
        isCurrentlySpawning = false;
    }
}
