using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class FinalScene : MonoBehaviour
{
    public TextMeshProUGUI texto;



    void Start()
    {
        if (DataPersistente.haGanado){
            texto.text = "Ha ganado";  
        }
        else{
                texto.text ="Game Over";
        }
    }



    public void StartGame()
    {
        Debug.Log("Start Game");
        // Load the next scene in the build index
        DataPersistente.numMonedas = 0;
        SceneManager.LoadScene("SampleScene");  
    }

   
    public void ExitGame()
    {
        Debug.Log("Exit Game");
        Application.Quit();
    }
}
