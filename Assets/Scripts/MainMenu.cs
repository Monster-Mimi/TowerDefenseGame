using System.Collections.Generic;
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
    public void AddTower(GameObject selectedTower)
    {
        List<GameObject> currentTowerList = PreGameStartData.instance.currentSelectedTowers;
        if(currentTowerList.Count >= 4)
        {
            currentTowerList.RemoveAt(0);
            currentTowerList.Add(selectedTower);
        }
        else
        {
            currentTowerList.Add(selectedTower);
        }
        PreGameStartData.instance.currentSelectedTowers = currentTowerList;
    }
    public void ChooseStyle(string style)
    {
        switch (style)
        {
            case "Player":
                PreGameStartData.instance.playerAttackMode = true;
                PreGameStartData.instance.playerTowerMode = false;
                break;
            case "Tower":
                PreGameStartData.instance.playerAttackMode = false;
                PreGameStartData.instance.playerTowerMode = true;
                break;
            case "Balanced":
                PreGameStartData.instance.playerAttackMode = false;
                PreGameStartData.instance.playerTowerMode = false;
                break;
        }
    }
}
