using UnityEngine;

public class TowerValues : MonoBehaviour
{
    [SerializeField] private int hitPoints;
    public int finalHitPoints;
    public int maxHp;
    public int placementCost;
    public int energyUse;
    public string typeOfTower;
    public float damageMuiltiplayerFromCore = 1;
    public bool isPreview = false;
    void Start()
    {
        Debug.Log("running");
        finalHitPoints = hitPoints;
        maxHp = finalHitPoints;
        CurrentGameData.instance.energyInUse += energyUse;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if(player != null && (gameObject.CompareTag("Tower") || gameObject.CompareTag("Summon")))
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
        if(isPreview == false)
        {
            CurrentGameData.instance.energyInUse -= energyUse;
        }
    }
}
