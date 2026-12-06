using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LogicManager : MonoBehaviour
{
    public GameObject gameOver;
    public GameObject apple;
    public Text life;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1;
       gameOver.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (apple == null || int.Parse(life.text) <= 0)
        {
            gameOver.SetActive(true);
            Time.timeScale = 0;
        }
    }

    public void restartGame()
    {
        SceneManager.LoadScene("Demo");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
