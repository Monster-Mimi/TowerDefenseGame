using Unity.VisualScripting;
using UnityEngine;

public class DestroyEnemyProjectile : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Tower") || other.gameObject.CompareTag("Core"))
        {
            Destroy(gameObject);
        }
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Tower") || other.gameObject.CompareTag("Core"))
        {
            Destroy(gameObject);
        }
    }
}
