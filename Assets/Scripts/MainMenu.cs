using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private const int gameSceneSceneNumber = 2;
    private const int gameSceneUISceneNumber = 3;
    private const int startSceneSceneNumber = 0;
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
        if(currentTowerList.Count >= 5)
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
    public void ChooseStyle(int styleModeIndex)
    {
        PreGameStartData.instance.styleMode = (PreGameStartData.StyleMode)styleModeIndex;
    }
    public void ChooseCoreType(int coreTypeIndex)
    {
       PreGameStartData.instance.coreType = (PreGameStartData.CoreType)coreTypeIndex;
    }
    public void ReturnToStartScreen()
    {
        SceneManager.LoadScene(startSceneSceneNumber);
    }
}
