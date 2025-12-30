using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScene : MonoBehaviour
{
   public void OnTryAgainClick()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }
    public void OnExitClick()
    {
        Application.Quit();
    }
}
