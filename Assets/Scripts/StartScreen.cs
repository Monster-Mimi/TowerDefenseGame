using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif
public class StartScreen : MonoBehaviour
{
    private const int mainMenuSceneNumber = 1;
    public void StartButton()
    {
        SceneManager.LoadScene(mainMenuSceneNumber);
    }
    public void QuitButton()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
