using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

public class SwordAttack : MonoBehaviour
{
    private float timeToAttack = 0;
    private float attackSpeed = 0.5f;
    private float attackOffset = 1.5f;
    [SerializeField] private GameObject swordAttackPrefab;
    private GameObject hitBox;
    private int damage = 25;
    private float damageMuiltiplayer = 1;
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
        Debug.Log(PreGameStartData.instance.styleMode);
        if (PreGameStartData.instance.styleMode == PreGameStartData.StyleMode.PlayerMode)
        {
            damageValue = damageValue * 2;
        }
        else if (PreGameStartData.instance.styleMode == PreGameStartData.StyleMode.TowerMode)
        {
            damageValue = damageValue / 2;
        }
        damageValue = (int)(damageValue * damageMuiltiplayer);
        hitBox = Instantiate(attackPrefab, spawnPos, spawnAngle);
        PlayerDealDamage damageScript = hitBox.GetComponent<PlayerDealDamage>();
        damageScript.DamageToDeal = damageValue;
        yield return new WaitForSeconds(0.1f);
        Destroy(hitBox);
    }
    void OnDestroy()
    {
        if(hitBox != null)
        {
            Destroy(hitBox);
        }
    }
}
