using UnityEngine;
using UnityEngine.SceneManagement; // needed for scene loading

public class SceneLoader : MonoBehaviour
{
    // Load scene by name
    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // Load scene by index
    public void LoadSceneByIndex(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    // Quit the game (works in build)
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game Quit!"); // for testing in editor
    }
}
