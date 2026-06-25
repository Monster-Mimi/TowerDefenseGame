using UnityEngine;

public class TowerValues : MonoBehaviour
{
    [SerializeField] private int hitPoints;
    public int finalHitPoints;
    public int placementCost;
    public int placementCooldown;
    public int energyUse;
    public string typeOfTower;
    void Start()
    {
        finalHitPoints = hitPoints;
        CurrentGameData.instance.energyInUse += energyUse;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if(player != null && gameObject.CompareTag("Tower"))
        {
            Collider2D towerCollider = GetComponent<Collider2D>();
            Collider2D playerCollider = player.GetComponent<Collider2D>();
            if(playerCollider != null && towerCollider != null)
            {
                Physics2D.IgnoreCollision(towerCollider, playerCollider);
            }
        }
    }
    void OnDestroy()
    {
        CurrentGameData.instance.energyInUse -= energyUse;
    }
}
