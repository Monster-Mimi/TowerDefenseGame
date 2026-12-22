using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownTillRespawn;
    private int countdownTime = 10;
    [SerializeField] private GameObject player;
    [SerializeField] private Vector2 spawnPos;
    private bool isDead = false;

    public IEnumerator RespawnPlayer()
    {
        if (isDead) { yield break; }
        isDead = true;
        countdownTillRespawn.gameObject.SetActive(true);
        while (countdownTime > 0)
        {
            yield return new WaitForSeconds(1);
            countdownTime--;
            countdownTillRespawn.text = "Respawning In " + countdownTime;
        }
        GameObject playerObj = Instantiate(player, spawnPos, Quaternion.identity);
        countdownTillRespawn.gameObject.SetActive(false);
        countdownTime = 10;
        GameObject camera = GameObject.FindGameObjectWithTag("MainCamera");
        CameraFollowPlayer followScript = camera.GetComponent<CameraFollowPlayer>();
        followScript.playerTramsform = playerObj.transform;
        isDead = false;
    }
}