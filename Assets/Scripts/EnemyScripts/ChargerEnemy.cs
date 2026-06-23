using System.Collections;
using UnityEngine;

public class ChargerEnemy : MonoBehaviour
{
    private Rigidbody2D enemyRb;
    private Vector2 direction;
    private float enemySpeed = 2.5f;
    private Transform currentTarget;
    private float stopDistance = 2f;
    private float enemyAttackOffset = 1.25f;
    [SerializeField] private GameObject enemyAttackPrefab;
    private bool isAttackRunning = false;
    [SerializeField] private LayerMask targetLayer;
    private const int enemySightRadius = 10;
    private float intervalForCheck = 0.25f;
    private float timeTillNextCheck = 0;
    private GameObject hitBox;
    void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        if(timeTillNextCheck < Time.time)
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
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Quaternion spawnAngle = Quaternion.Euler(0, 0, angle);
                Vector3 spawnPos = transform.position + (Vector3)(direction * enemyAttackOffset);
                if (isAttackRunning == false)
                {
                    StartCoroutine(SpawnAttack(enemyAttackPrefab, spawnPos, spawnAngle));
                }
            }
        }
    }
    private IEnumerator SpawnAttack(GameObject attackPrefab, Vector3 spawnPos, Quaternion spawnAngle)
    {
        isAttackRunning = true;
        hitBox = Instantiate(attackPrefab, spawnPos, spawnAngle);
        yield return new WaitForSeconds(0.2f);
        Destroy(hitBox);
        yield return new WaitForSeconds(0.8f);
        isAttackRunning = false;
    }
    private void FindTarget()
    {
        float shorestDistance = Mathf.Infinity;
        Collider2D[] objectsInView = Physics2D.OverlapCircleAll(transform.position, enemySightRadius, targetLayer);
        foreach (Collider2D obj in objectsInView)
        {
            float distanceFromPlayer = Vector2.Distance(transform.position, obj.transform.position);
            if (distanceFromPlayer < shorestDistance)
            {
                shorestDistance = distanceFromPlayer;
                currentTarget = obj.transform;
            }
        }
        if(currentTarget == null)
        {
            GameObject[] player = GameObject.FindGameObjectsWithTag("Player");
            if (player.Length > 0)
            {
                currentTarget = player[0].transform;
            }
        }
    }
    void OnDestroy()
    {
        if(hitBox != null)
        {
            Destroy(hitBox);
        }
    }
}
