using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CoreManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI lossText;
    [SerializeField] private Button returnToMenuButton;
    [SerializeField] private GameObject currentGameData;
    private int mainMenuScene = 1;
    
    public void LoadLossScreen()
    {
        MonoBehaviour[] allScripts = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        foreach ( MonoBehaviour script in allScripts)
        {
            string scriptNamespace = script.GetType().Namespace ?? "";
            bool isUIComponent = scriptNamespace.StartsWith("UnityEngine.UI") ||
                                   scriptNamespace.StartsWith("UnityEngine.EventSystems") ||
                                   scriptNamespace.StartsWith("UnityEngine.InputSystem") ||
                                   scriptNamespace.StartsWith("TMPro");
            //bool isUIComponent = script is Selectable || script is EventSystem || script is GraphicRaycaster;
            if (!isUIComponent)
            {
                script.enabled = false;
            }
        }
        lossText.gameObject.SetActive(true);
        returnToMenuButton.gameObject.SetActive(true);
    }
    public void ReturnToMenu()
    {
        Destroy(currentGameData);
        SceneManager.LoadScene(mainMenuScene);
    }
}
