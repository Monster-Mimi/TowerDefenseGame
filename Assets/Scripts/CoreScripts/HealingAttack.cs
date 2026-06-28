using UnityEngine;

public class HealingAttack : MonoBehaviour
{
    public Transform target;
    public int healingAmount = 10;
    public int speed = 5;
    public int rotateSpeed = 3;
    private Rigidbody2D healingRb;
    void Start()
    {
        healingRb = GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        if (target != null)
        {
            Vector2 direction = (target.transform.position - transform.position).normalized * speed;
            healingRb.linearVelocity = direction;
            float rotateAmount = Vector3.Cross(direction, transform.up).z;
            healingRb.angularVelocity = rotateAmount * rotateSpeed;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(target == other.gameObject.transform)
        {
            TowerValues towerValuesScript = other.gameObject.GetComponent<TowerValues>();
            if(towerValuesScript != null )
            {
                towerValuesScript.finalHitPoints += healingAmount;
                if(towerValuesScript.finalHitPoints > towerValuesScript.maxHp)
                {
                    towerValuesScript.finalHitPoints = towerValuesScript.maxHp;
                }
                Destroy(gameObject);
            }
        }
    }
}
