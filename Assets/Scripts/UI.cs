using UnityEngine;
using UnityEngine.SceneManagement;

public class UI : MonoBehaviour
{
    public static UI instance;
    [SerializeField] private GameObject TryAgain;
    [SerializeField] private GameObject EndScreen;
    [SerializeField] private GameObject PauseScreen;

    private void Awake()
    {
        instance = this;
    }
  public void OpenEndScreen()
    {
        Time.timeScale = 0.5f;
         EndScreen.SetActive(true);
    }
    public void OpenPauseScreen()
    {
        Time.timeScale = 0;
        PauseScreen.SetActive(true);

    }
    public void Restart()
    {
        EndScreen.SetActive(false);
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }

    public void QuitScreen()
    {
        Application.Quit();
    }
    
    public void ResumeScreen()
    {
        PauseScreen.SetActive(false);
        Time.timeScale = 1f;
    }
    public void EndGameScreen()
    {
        SceneManager.LoadScene(2);
    }
}
