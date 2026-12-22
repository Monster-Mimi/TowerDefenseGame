using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class BombPrefab : MonoBehaviour
{
    [SerializeField] private GameObject exploadEffect;
    private Rigidbody2D bombRb;
    private int damage = 40;
    private bool hasExploded = false;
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
    void Awake()
    {
        bombRb = GetComponent<Rigidbody2D>();
        StartCoroutine(BlowUpBombWithTimer());
    }
    private IEnumerator BlowUpBomb()
    {
        if (hasExploded)
        {
            yield break;
        }
        hasExploded = true;
        bombRb.simulated = false;
        int damageValue = damage;
        damageValue = (int)(damageValue * CurrentGameData.instance.playerDamageMultiplier);
        GameObject effect = Instantiate(exploadEffect,transform.position,exploadEffect.transform.rotation);
        PlayerDealDamage damageScript = effect.GetComponent<PlayerDealDamage>();
        damageScript.DamageToDeal = damageValue;
        yield return new WaitForSeconds(0.3f);
        Destroy(effect);
        Destroy(gameObject);
    }
    private IEnumerator BlowUpBombWithTimer()
    {
        if (hasExploded)
        {
            yield break;
        }
        hasExploded = true;
        yield return new WaitForSeconds(2f);
        bombRb.simulated = false;
        int damageValue = damage;
        damageValue = (int)(damageValue * CurrentGameData.instance.playerDamageMultiplier);
        GameObject effect = Instantiate(exploadEffect, transform.position, exploadEffect.transform.rotation);
        PlayerDealDamage damageScript = effect.GetComponent<PlayerDealDamage>();
        damageScript.DamageToDeal = damageValue;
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
