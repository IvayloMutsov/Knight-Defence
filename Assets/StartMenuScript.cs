using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuScript : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("Flat Platformer Template/Scenes/Demo");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
