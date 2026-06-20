using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class BombPrefab : MonoBehaviour
{
    [SerializeField] private GameObject exploadEffect;
    private Rigidbody2D bombRb;
    void Awake()
    {
        bombRb = GetComponent<Rigidbody2D>();
        StartCoroutine(BlowUpBombWithTimer());
    }
    private IEnumerator BlowUpBomb()
    {
        bombRb.simulated = false;
        GameObject effect = Instantiate(exploadEffect,transform.position,exploadEffect.transform.rotation);
        yield return new WaitForSeconds(0.3f);
        Destroy(effect);
        Destroy(gameObject);
    }
    private IEnumerator BlowUpBombWithTimer()
    {
        yield return new WaitForSeconds(2f);
        bombRb.simulated = false;
        GameObject effect = Instantiate(exploadEffect, transform.position, exploadEffect.transform.rotation);
        yield return new WaitForSeconds(0.3f);
        Destroy(effect);
        Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy") || other.gameObject.CompareTag("Core"))
        {
            StartCoroutine(BlowUpBomb());
        }
    }
}
