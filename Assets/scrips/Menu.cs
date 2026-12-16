using UnityEngine;
using UnityEngine.SceneManagement;
public class Menu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   public void StartGame()
    {
        Debug.Log("Start Game");
        // Load the next scene in the build index
        SceneManager.LoadScene("SampleScene");  
    }

    // Update is called once per frame
   public void ExitGame()
    {
        Debug.Log("Exit Game");
        Application.Quit();
    }
}
