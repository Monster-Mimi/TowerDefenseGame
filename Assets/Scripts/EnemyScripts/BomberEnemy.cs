using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class BomberEnemy : MonoBehaviour
{
    private Rigidbody2D enemyRb;
    private Vector2 direction;
    public float enemySpeed = 5f;
    private Transform currentTarget;
    public float stopDistance = 3f;
    public float enemyAttackOffset = 0;
    [SerializeField] private GameObject enemyAttackPrefab;
    [SerializeField] private LayerMask targetLayer;
    public int enemySightRadius = 10;
    public float intervalForCheck = 0.25f;
    private float timeTillNextCheck = 0;
    private GameObject hitBox;
    TowerValues currentTargetValues;
    private bool isAttackRunning;
    void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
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
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Quaternion spawnAngle = Quaternion.Euler(0, 0, angle);
                Vector3 spawnPos = transform.position + (Vector3)(direction * enemyAttackOffset);
                if(isAttackRunning == false)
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
        Destroy(gameObject);
    }
    private void FindTarget()
    {
        float shorestDistance = Mathf.Infinity;
        bool foundDefense = false;
        Collider2D[] objectsInView = Physics2D.OverlapCircleAll(transform.position, enemySightRadius, targetLayer);
        foreach (Collider2D obj in objectsInView)
        {
            TowerValues objValues = obj.GetComponent<TowerValues>();
            float distanceFromPlayer = Vector2.Distance(transform.position, obj.transform.position);
            if (objValues != null)
            {
                if (objValues.typeOfTower == "Defense")
                {
                    if(distanceFromPlayer < shorestDistance || foundDefense == false)
                    {
                        currentTarget = obj.transform;
                        shorestDistance = distanceFromPlayer;
                        foundDefense = true;
                    }
                }
            }
            if(currentTarget != null)
            {
                currentTargetValues = currentTarget.gameObject.GetComponent<TowerValues>();
            }
            if (distanceFromPlayer < shorestDistance)
            {
                if(currentTargetValues != null)
                {
                    if (currentTargetValues.typeOfTower != "Defense")
                    {
                        shorestDistance = distanceFromPlayer;
                        currentTarget = obj.transform;
                    }
                }
                else
                {
                    shorestDistance = distanceFromPlayer;
                    currentTarget = obj.transform;
                }
            }
        }
        if (currentTarget == null)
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
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Tower") && isAttackRunning == false)
        {
            direction = (currentTarget.transform.position - transform.position).normalized;
            enemyRb.linearVelocity = Vector2.zero;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion spawnAngle = Quaternion.Euler(0, 0, angle);
            Vector3 spawnPos = transform.position + (Vector3)(direction * enemyAttackOffset);
            StartCoroutine(SpawnAttack(enemyAttackPrefab, spawnPos, spawnAngle));
        }
    }
}
