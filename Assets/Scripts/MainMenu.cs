using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private const int gameSceneSceneNumber = 2;
    private const int gameSceneUISceneNumber = 3;
    public void SetWeapon(string weapon)
    {
        PreGameStartData.instance.currentWeapon = weapon;
    }
    public void StartButton()
    {
        SceneManager.LoadScene(gameSceneSceneNumber);
        SceneManager.LoadScene(gameSceneUISceneNumber, LoadSceneMode.Additive);
    }
}
