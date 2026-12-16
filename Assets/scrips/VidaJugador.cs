using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
public class VidaJugador : MonoBehaviour
{
    public TextMeshProUGUI texto;
    
    
    public bool isInvincible = false;
    public int vidaMaxima = 10;
    private int vidaActual;
    
    
    //[SerializeField]
    //private float invincibilityDeltaTime;
    //[SerializeField]
    //private float invincibilityDurationSeconds;
    void Start()
    {
        vidaActual = vidaMaxima;
    }
 
 
 
 
 public void LoseHealth(int cantidad)
{
    if (isInvincible) return;
    
    vidaActual -= cantidad;

    // The player died
    if (vidaActual <= 0)
    {
        vidaActual = 0;
        SceneManager.LoadScene("FinalScene");
        return;
    }
}}/*StartCoroutine(BecomeTemporarilyInvincible());

}


public IEnumerator BecomeTemporarilyInvincible()
{
    Debug.Log("Player turned invincible!");
    isInvincible = true;

    for (float i = 0; i < invincibilityDurationSeconds; i += invincibilityDeltaTime)
    {
        // TODO: add any logic we want here
        yield return new WaitForSeconds(invincibilityDeltaTime);
    }

    Debug.Log("Player is no longer invincible!");
    isInvincible = false;
}




}*/