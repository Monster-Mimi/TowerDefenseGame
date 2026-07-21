using UnityEngine;
using System.Collections;
public class DestroyProjectilesOnContact : MonoBehaviour
{
    private IEnumerator InstantlyDestroyProjectile()
    {
        yield return null;
        Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        StartCoroutine(InstantlyDestroyProjectile());
    }
}
