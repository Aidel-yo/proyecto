using UnityEngine;

public class PisoDaño : MonoBehaviour
{
    public VidaJugador Vida;
    public int daño = 1;


    void OnTriggerStay2D(Collider2D other){
        Debug.Log("dan");
        Vida.LoseHealth(daño);

    }


}