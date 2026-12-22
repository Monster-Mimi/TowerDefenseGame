using System.Collections;
using UnityEngine;

public class MeleeSummon : MonoBehaviour
{
    private Transform currentTarget;
    private float summonSightRadius = 45;
    [SerializeField] private LayerMask targetLayer;
    private int speed = 3;
    private Rigidbody2D summonRb;
    private float attackDistance = 1.4f;
    private bool isAttackRunning;
    [SerializeField] private GameObject summonAttack;
    private float summonAttackOffset = 1;
    private int damage = 10;
    private float attackCooldown = 1f;
    private GameObject currentSummonAttack;
    private Collider2D summonCollider;
    void Start()
    {
        summonRb = GetComponent<Rigidbody2D>();
        StartCoroutine(FindTarget());
        summonCollider = GetComponent<Collider2D>();
        GameObject core = GameObject.FindGameObjectWithTag("Core");
        if (core != null)
        {
            Collider2D coreCollider = core.GetComponent<Collider2D>();
            Physics2D.IgnoreCollision(coreCollider, summonCollider, true);
        }
    }
    void FixedUpdate()
    {
        if(currentTarget != null)
        {
            float distance = Vector2.Distance(transform.position, currentTarget.transform.position);
            Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
            if (distance > attackDistance )
            {
                summonRb.linearVelocity = direction * speed;
            }
            else
            {
                summonRb.linearVelocity = Vector2.zero;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Quaternion spawnAngle = Quaternion.Euler(0, 0, angle);
                Vector3 spawnPos = transform.position + (Vector3)(direction * summonAttackOffset);
                if (isAttackRunning == false)
                {
                    StartCoroutine(SpawnAttack(summonAttack,spawnPos,spawnAngle));
                }
            }
        }
        else
        {
            summonRb.linearVelocity = Vector2.zero;
        }
    }
    private IEnumerator SpawnAttack(GameObject attack, Vector2 spawnPos, Quaternion spawnAngle)
    {
        isAttackRunning = true;
        int damageValue = damage;
        if (PreGameStartData.instance.styleMode == PreGameStartData.StyleMode.PlayerMode)
        {
            damageValue = damageValue / 2;
        }
        else if (PreGameStartData.instance.styleMode == PreGameStartData.StyleMode.TowerMode)
        {
            damageValue = damageValue * 2;
        }
        yield return new WaitForSeconds(attackCooldown / 2);
        currentSummonAttack = Instantiate(attack, spawnPos, spawnAngle);
        TowerDealDamage towerDealDamageScript = currentSummonAttack.gameObject.GetComponent<TowerDealDamage>();
        if(towerDealDamageScript != null)
        {
            towerDealDamageScript.DamageToDeal = damageValue;
        }
        yield return new WaitForSeconds(attackCooldown/2);
        Destroy(currentSummonAttack);
        isAttackRunning = false;
    }
    private IEnumerator FindTarget()
    {
        while (true)
        {
            float shorestDistance = Mathf.Infinity;
            Collider2D[] objectsInView = Physics2D.OverlapCircleAll(transform.position, summonSightRadius, targetLayer);
            foreach (Collider2D obj in objectsInView)
            {
                float distanceFromPlayer = Vector2.Distance(transform.position, obj.transform.position);
                if (distanceFromPlayer < shorestDistance)
                {
                    shorestDistance = distanceFromPlayer;
                    currentTarget = obj.transform;
                }
            }
            yield return new WaitForSeconds(0.2f);
        }
    }
    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded) return;
        if (currentSummonAttack != null)
        {
            Destroy(currentSummonAttack);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Tower"))
        {
            Physics2D.IgnoreCollision(summonCollider, collision.collider, true);
        }
    }
}
