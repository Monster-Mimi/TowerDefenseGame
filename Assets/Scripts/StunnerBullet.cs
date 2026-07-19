using System.Collections;
using UnityEngine;

public class StunnerBullet : MonoBehaviour
{
    private bool hasStunned;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy") && !hasStunned)
        {
            hasStunned = true;
            EnemyValues enemyValuesScript = other.gameObject.GetComponent<EnemyValues>();
            float stunDuration = enemyValuesScript.stunTime;
            StartCoroutine(StunEnemy(other.gameObject, stunDuration));
        }
    }
    private IEnumerator StunEnemy(GameObject enemy, float stunDuration)
    {
        GetComponent<SpriteRenderer>().enabled = false;
        MonoBehaviour[] enemyScripts = enemy.GetComponents<MonoBehaviour>();
        if(enemy == null) { yield break; }
        foreach(MonoBehaviour enemyScript in enemyScripts)
        {
            enemyScript.enabled = false;
        }
        Rigidbody2D enemyRb = enemy.GetComponent<Rigidbody2D>();
        enemyRb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(stunDuration);
        if (enemy == null) { yield break; }
        foreach (MonoBehaviour enemyScript in enemyScripts)
        {
            enemyScript.enabled = true;
        }
        Destroy(gameObject);
    }
}