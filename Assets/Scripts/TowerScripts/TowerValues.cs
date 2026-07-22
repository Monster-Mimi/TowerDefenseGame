using UnityEngine;

public class TowerValues : MonoBehaviour
{
    [SerializeField] private int hitPoints;
    [SerializeField] private GameObject coreManagerObj;
    public int finalHitPoints;
    public int maxHp;
    public int placementCost;
    public int energyUse;
    public string typeOfTower;
    public float damageMuiltiplayerFromCore = 1;
    public bool isPreview = false;
    void Start()
    {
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
        if (!gameObject.scene.isLoaded) return;
        if (isPreview == false)
        {
            CurrentGameData.instance.energyInUse -= energyUse;
        }
        if(gameObject.tag == "Core")
        {
            CoreManager coreManager = coreManagerObj.GetComponent<CoreManager>();
            coreManager.LoadLossScreen();
        }
    }
}
