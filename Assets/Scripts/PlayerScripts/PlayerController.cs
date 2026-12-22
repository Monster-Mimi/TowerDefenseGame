using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : PlayerAttack
{
    private Vector2 moveInput;
    private Rigidbody2D playerRb;
    private int playerSpeed = 6;
    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
        CurrentGameData.instance.maxPlayerHealth = 5;

        Collider2D mine = GetComponent<Collider2D>();
        foreach (TowerValues t in FindObjectsByType<TowerValues>(FindObjectsSortMode.None))
        {
            if (t.CompareTag("Tower") || t.CompareTag("Summon"))
                Physics2D.IgnoreCollision(mine, t.GetComponent<Collider2D>());
        }
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    public void OnAttack()
    {
        ChooseAttack(PreGameStartData.instance.currentWeapon);
    }
    void FixedUpdate()
    {
        playerRb.linearVelocity = moveInput * playerSpeed;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("EnemyAttack"))
        {
            CurrentGameData.instance.playerHealth -= 1;
            if(CurrentGameData.instance.playerHealth == 0)
            {
                PlayerSpawnManager playerSpawnManager = FindFirstObjectByType<PlayerSpawnManager>();
                playerSpawnManager.StartCoroutine(playerSpawnManager.RespawnPlayer());
                Destroy(gameObject);
            }
        }
    }
}
