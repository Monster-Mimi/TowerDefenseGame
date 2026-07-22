using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : PlayerAttack
{
    private Vector2 moveInput;
    private Rigidbody2D playerRb;
    private int playerSpeed = 6;
    [SerializeField] private GameObject playerSpawnManagerObject;
    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
        CurrentGameData.instance.maxPlayerHealth = 5;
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
                PlayerSpawnManager playerSpawnManager = playerSpawnManagerObject.GetComponent<PlayerSpawnManager>();
                playerSpawnManager.StartCoroutine(playerSpawnManager.RespawnPlayer());
                Destroy(gameObject);
            }
        }
    }
}
