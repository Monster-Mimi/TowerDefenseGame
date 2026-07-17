using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CorruptorEnemy : MonoBehaviour
{
    private Transform currentTarget;
    public float enemySightRadius;
    public LayerMask targetLayer;
    TowerValues currentTargetValues;
    public GameObject beamVisualPrefab;
    public GameObject beamHitBoxPrefab;
    private GameObject c_beamVisual;
    private GameObject c_beamHitBox;
    private LineRenderer beamVisualRenderer;
    private LineRenderer beamHitBoxRenderer;
    public float stopDistance;
    private Rigidbody2D enemyRb;
    public float speed;
    public bool isAttacking;
    public float enemyAttackOffset;
    public float attackInterval;
    private float timeTillNextCheck;
    public float intervalForCheck;
    private Coroutine flashBeamHitBox;
    private EdgeCollider2D beamCollider;
    private EdgeCollider2D beamVisualCollider;
    [SerializeField] private Light2D enemyLight;
    private float attackWindupTime = 0.5f;
    void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
        c_beamVisual = Instantiate(beamVisualPrefab);
        beamVisualRenderer = c_beamVisual.GetComponent<LineRenderer>();
        beamVisualCollider = beamVisualRenderer.GetComponent<EdgeCollider2D>();
        c_beamHitBox = Instantiate(beamHitBoxPrefab);
        beamHitBoxRenderer = c_beamHitBox.GetComponent<LineRenderer>();
        beamCollider = beamHitBoxRenderer.GetComponent<EdgeCollider2D>();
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
                    StartCoroutine(FlashBeamHitBox());
                }
            }
        }
    }
    private IEnumerator FireBeam(Vector2 spawnPos, Quaternion spawnAngle)
    {
        isAttacking = true;
        Transform activeTarget = currentTarget;
        enemyLight.enabled = true;
        yield return new WaitForSeconds(attackWindupTime);
        enemyLight.enabled = false;
        flashBeamHitBox = StartCoroutine(FlashBeamHitBox());
        while (true)
        {
            if (currentTarget == null || currentTarget != activeTarget)
            {
                StopCoroutine(flashBeamHitBox);
                beamHitBoxRenderer.positionCount = 0;
                beamVisualRenderer.positionCount = 0;
                isAttacking = false;
                yield break;
            }
            beamVisualRenderer.positionCount = 2;
            beamHitBoxRenderer.positionCount = 2;
            beamVisualRenderer.SetPosition(0, transform.position);
            beamVisualRenderer.SetPosition(1, activeTarget.transform.position);
            beamHitBoxRenderer.SetPosition(0, transform.position);
            beamHitBoxRenderer.SetPosition(1, activeTarget.transform.position);
            if(beamCollider != null && beamVisualCollider != null)
            {
                Vector2 localStart = beamCollider.transform.InverseTransformPoint(transform.position);
                Vector2 localEnd = beamCollider.transform.InverseTransformPoint(activeTarget.transform.position);
                beamCollider.points = new Vector2[] { localStart, localEnd };
                beamVisualCollider.points = new Vector2[] { localStart, localEnd };
            }
            yield return null;
        }
    }
    private IEnumerator FlashBeamHitBox()
    {
        while (true)
        {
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
            if (obj.gameObject.CompareTag("Player"))
            {
                continue;
            }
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
            GameObject[] core = GameObject.FindGameObjectsWithTag("Core");
            if (core.Length > 0)
            {
                currentTarget = core[0].transform;
            }
        }
    }
    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded) return;
        Destroy(c_beamHitBox);
        Destroy(c_beamVisual);
    }
}
