using System.Collections;
using UnityEngine;

public class AttackCore : MonoBehaviour
{
    [SerializeField] GameObject missile;
    public int sightRadius;
    public LayerMask targetLayer;
    private Transform currentTarget;
    private bool isAttacking;
    public float projectileOffset;
    public float attackCooldown;
    private float timeTillNextTargetCheck;
    public float timeBetweenTargetChecks;
    void FixedUpdate()
    {
        if(timeTillNextTargetCheck < Time.time)
        {
            FindTarget();
            timeTillNextTargetCheck = Time.time + timeBetweenTargetChecks;
        }
        if(currentTarget != null && isAttacking == false)
        {
            StartCoroutine(SpawnAttack());
        }
    }
    private IEnumerator SpawnAttack()
    {
        isAttacking = true;
        float distance = Vector2.Distance(transform.position, currentTarget.transform.position);
        Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion spawnAngle = Quaternion.Euler(0, 0, angle);
        Vector3 spawnPos = transform.position + (Vector3)(direction * projectileOffset);
        GameObject currentMissile = Instantiate(missile, spawnPos, spawnAngle);
        MissileAttack currentMissileAttack = currentMissile.gameObject.GetComponent<MissileAttack>();
        if(currentMissileAttack != null )
        {
            currentMissileAttack.target = currentTarget;
        }
        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }
    public void FindTarget()
    {
        currentTarget = null;
        float shorestDistance = Mathf.Infinity;
        Collider2D[] objectsInView = Physics2D.OverlapCircleAll(transform.position, sightRadius, targetLayer);
        foreach (Collider2D obj in objectsInView)
        {
            float distanceFromPlayer = Vector2.Distance(transform.position, obj.transform.position);
            if (distanceFromPlayer < shorestDistance)
            {
                shorestDistance = distanceFromPlayer;
                currentTarget = obj.transform;
            }
        }
    }
}
