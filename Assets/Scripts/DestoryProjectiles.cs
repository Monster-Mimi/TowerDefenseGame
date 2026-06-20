using System.Collections;
using UnityEngine;

public class DestoryProjectiles : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(DestoryProjectile());
    }
    private IEnumerator DestoryProjectile()
    {
        yield return new WaitForSeconds(10);
        Destroy(gameObject);
    }
}
