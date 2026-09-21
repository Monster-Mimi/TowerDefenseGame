using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class MissileAttack : MonoBehaviour
{
    public Transform target;
    [SerializeField] private GameObject exploadEffect;
    private Rigidbody2D missileRb;
    private float speed = 5;
    private int damage = 50;
    private float damageMuiltiplayer = 1;
    private GameObject effect;
    private bool isAttackRunning;
    private float rotateSpeed = 40f;
    void Start()
    {
        missileRb = GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        if(target != null)
        {
            Vector2 direction = (target.transform.position - transform.position).normalized * speed;
            missileRb.linearVelocity = direction;
            float rotateAmount = Vector3.Cross(direction, -transform.right).z;
            missileRb.angularVelocity = rotateAmount * rotateSpeed;
        }
        else
        {
            if(isAttackRunning == false)
            {
                isAttackRunning = true;
                StartCoroutine(SpawnAttack());
            }
        }
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy") && isAttackRunning == false)
        {
            isAttackRunning = true;
            StartCoroutine(SpawnAttack());
        }
    }
    private IEnumerator SpawnAttack()
    {
        missileRb.linearVelocity = Vector2.zero;
        float damageValue = damage;
        if (PreGameStartData.instance.styleMode == PreGameStartData.StyleMode.PlayerMode)
        {
            damageValue = damageValue / 2;
        }
        else if (PreGameStartData.instance.styleMode == PreGameStartData.StyleMode.TowerMode)
        {
            damageValue = damageValue * 1.5f;
        }
        damageValue = (int)(damageValue * damageMuiltiplayer);
         effect = Instantiate(exploadEffect, transform.position, exploadEffect.transform.rotation);
        TowerDealDamage effectDamage = effect.gameObject.GetComponent<TowerDealDamage>();
        effectDamage.DamageToDeal = (int)damageValue;
        yield return new WaitForSeconds(0.3f);
        Destroy(effect);
        Destroy(gameObject);
    }
    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded) return;
        if (effect != null)
        {
            Destroy(effect);
        }
    }
}
