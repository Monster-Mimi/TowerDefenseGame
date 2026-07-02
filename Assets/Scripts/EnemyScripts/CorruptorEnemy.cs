using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CorruptorEnemy : MonoBehaviour
{
    private Transform currentTarget;
    public float enemySightRadius;
    public LayerMask targetLayer;
    TowerValues currentTargetValues;
    public GameObject beamVisual;
    public GameObject beamHitBox;
    private GameObject c_beamVisual;
    private GameObject c_beamHitBox;
    public float stopDistance;
    private Rigidbody2D enemyRb;
    public float speed;
    public bool isAttacking;
    public float enemyAttackOffset;
    public float attackInterval;
    private float timeTillNextCheck;
    public float intervalForCheck;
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
            float distance = Vector2.Distance( currentTarget.transform.position, transform.position);
            Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
            if(distance > stopDistance)
            {
                enemyRb.linearVelocity = direction * speed;
            }
            else
            {
                enemyRb.linearVelocity = Vector2.zero;
                if(isAttacking == false)
                {
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                    Quaternion spawnAngle = Quaternion.Euler(0, 0, angle);
                    Vector3 spawnPos = transform.position + (Vector3)(direction * enemyAttackOffset);
                    StartCoroutine(FireBeam(spawnPos, spawnAngle));
                }
            }
        }
    }
    private IEnumerator FireBeam(Vector2 spawnPos, Quaternion spawnAngle)
    {
        isAttacking = true;
        Transform activeTarget = currentTarget;
        c_beamVisual = Instantiate(beamVisual, spawnPos,spawnAngle);
        c_beamHitBox = Instantiate(beamHitBox, spawnPos, spawnAngle);
        while (true)
        {
            if (currentTarget == null || currentTarget != activeTarget)
            {
                Destroy(c_beamVisual);
                Destroy(c_beamHitBox);
                isAttacking = false;
                yield break;
            }
            c_beamHitBox.gameObject.SetActive(true);
            yield return new WaitForSeconds(attackInterval / 2);
            c_beamHitBox.gameObject.SetActive(false);
            yield return new WaitForSeconds(attackInterval / 2);
        }
    }
    private void FindTarget()
    {
        float shorestDistance = Mathf.Infinity;
        bool foundEnergy = false;
        Collider2D[] objectsInView = Physics2D.OverlapCircleAll(transform.position, enemySightRadius, targetLayer);
        foreach (Collider2D obj in objectsInView)
        {
            TowerValues objValues = obj.GetComponent<TowerValues>();
            float distanceFromPlayer = Vector2.Distance(transform.position, obj.transform.position);
            if (objValues != null)
            {
                if (objValues.typeOfTower == "Power")
                {
                    if (distanceFromPlayer < shorestDistance || foundEnergy == false)
                    {
                        currentTarget = obj.transform;
                        shorestDistance = distanceFromPlayer;
                        foundEnergy = true;
                    }
                }
                else
                {
                    if (distanceFromPlayer < shorestDistance && foundEnergy == false)
                    {
                        shorestDistance = distanceFromPlayer;
                        currentTarget = obj.transform;
                    }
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
        Destroy(c_beamHitBox);
        Destroy(c_beamVisual);
    }
}
