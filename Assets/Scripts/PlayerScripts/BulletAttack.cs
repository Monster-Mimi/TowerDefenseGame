using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BulletAttack : MonoBehaviour
{
    private float timeToAttack = 0;
    private float attackSpeed = 0.5f;
    private float attackOffset = 1.5f;
    private int bulletSpeed = 7;
    [SerializeField] private GameObject bulletAttackPrefab;
    private int damage = 20;
    private float damageMuiltiplayer = 1;
    public void PreformGunAttack()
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
                StartCoroutine(SpawnAttack(bulletAttackPrefab, spawnPos, spawnAngle, direction));
            }
        }
    }
    protected IEnumerator SpawnAttack(GameObject attackPrefab, Vector3 spawnPos, Quaternion spawnAngle, Vector2 direction)
    {
        int damageValue = damage;
        if (PreGameStartData.instance.styleMode == PreGameStartData.StyleMode.PlayerMode)
        {
            damageValue = damageValue * 2;
        }
        else if (PreGameStartData.instance.styleMode == PreGameStartData.StyleMode.TowerMode)
        {
            damageValue = damageValue / 2;
        }
        damageValue = (int)(damageValue * damageMuiltiplayer);
        GameObject hitBox = Instantiate(attackPrefab, spawnPos, spawnAngle);
        PlayerDealDamage damageScript = hitBox.GetComponent<PlayerDealDamage>();
        damageScript.DamageToDeal = damageValue;
        Rigidbody2D hitBoxRb = hitBox.GetComponent<Rigidbody2D>();
        hitBoxRb.linearVelocity = direction * bulletSpeed;
        yield return new WaitForSeconds(5f);
        Destroy(hitBox);
    }
}
