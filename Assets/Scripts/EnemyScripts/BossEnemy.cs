using System.Collections;
using UnityEngine;

public class BossEnemy : BasicMeleeEnemy
{
    [SerializeField] private GameObject projectile;
    [SerializeField] private GameObject[] enemysToSummon;
    private float summonCooldown = 10;
    private bool canSummon = true;
    private float shotWindUp = 0.75f;
    private float shotCooldown = 2.25f;
    private float fireDistince = 10;
    private bool isShooting = false;
    private int projectileSpeed = 8;
    private int enemyProjectileOffset = 3;
    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if(currentTarget != null)
        {
            float distance = Vector2.Distance(transform.position, currentTarget.transform.position);
            Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
            Vector3 spawnPos = transform.position + (Vector3)(direction * enemyProjectileOffset);
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion spawnAngle = Quaternion.Euler(0, 0, angle);
            if (distance < fireDistince && isShooting == false)
            {
                StartCoroutine(FireProjectile(spawnAngle, spawnPos, direction));
            }
            if (canSummon)
            {
                canSummon = false;
                StartCoroutine(SummonEnemy(spawnPos));
            }
        }
    }
    private IEnumerator FireProjectile(Quaternion spawnAngle, Vector3 spawnPos, Vector2 direction)
    {
        isShooting = true;
        enemyLight.enabled = true;
        yield return new WaitForSeconds(shotWindUp);
        GameObject shot = Instantiate(projectile,spawnPos,spawnAngle);
        Rigidbody2D shotRb = shot.GetComponent<Rigidbody2D>();
        enemyLight.enabled = false;
        shotRb.linearVelocity = direction * projectileSpeed;
        yield return new WaitForSeconds(shotCooldown);
        isShooting = false;
    }
    private IEnumerator SummonEnemy(Vector3 spawnPos)
    {
        int randomNumber = Random.Range(0, enemysToSummon.Length);
        Instantiate(enemysToSummon[randomNumber], spawnPos, Quaternion.identity);
        yield return new WaitForSeconds(summonCooldown);
        canSummon = true;
        SpawnManager.Instance.enemyCount++;
    }
}
