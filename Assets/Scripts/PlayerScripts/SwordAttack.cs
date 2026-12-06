using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

public class SwordAttack : MonoBehaviour
{
    private float timeToAttack = 0;
    public float attackSpeed = 0.5f;
    private float attackOffset = 1.5f;
    [SerializeField] private GameObject swordAttackPrefab;
    private GameObject hitBox;
    public int damage = 67;
    public void Start()
    {
        if (PreGameStartData.instance.styleMode == PreGameStartData.StyleMode.PlayerMode)
        {
            damage *= 2;
        }
        else if (PreGameStartData.instance.styleMode == PreGameStartData.StyleMode.TowerMode)
        {
            damage = (int)(damage / 2);
        }
    }
    public void PreformSwordAttack()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 mousePosWithDepth = new Vector3(mousePos.x, mousePos.y, -Camera.main.transform.position.z);
        Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(mousePosWithDepth);
        Vector2 travel = (worldMousePos - transform.position);
        if (travel.sqrMagnitude > 0.01f)
        {
            Vector2 direction = travel.normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Vector3 spawnPos = transform.position + (Vector3)(direction * attackOffset);
            Quaternion spawnAngle = Quaternion.Euler(0, 0, angle);
            if (timeToAttack < Time.time)
            {
                timeToAttack = Time.time + attackSpeed;
                StartCoroutine(SpawnAttack(swordAttackPrefab, spawnPos, spawnAngle));
            }
        }
    }
    protected virtual IEnumerator SpawnAttack(GameObject attackPrefab, Vector3 spawnPos, Quaternion spawnAngle)
    {
        int damageValue = damage;
        damageValue = (int)(damageValue * CurrentGameData.instance.playerDamageMultiplier);
        hitBox = Instantiate(attackPrefab, spawnPos, spawnAngle);
        PlayerDealDamage damageScript = hitBox.GetComponent<PlayerDealDamage>();
        damageScript.DamageToDeal = damageValue;
        yield return new WaitForSeconds(0.1f);
        Destroy(hitBox);
    }
    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded) return;
        if (hitBox != null)
        {
            Destroy(hitBox);
        }
    }
}
