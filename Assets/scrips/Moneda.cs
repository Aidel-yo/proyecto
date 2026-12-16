using UnityEngine;
using System.Collections;
using TMPro;
public class Moneda : MonoBehaviour
{
  public TextMeshProUGUI texto;
    
    public ParticleSystem particles;
    public SpriteRenderer sprite;

    static int cuenta = 0;



    void Start(){
        cuenta = 0;
        particles.Stop();
   }
    void CogerMoneda(){
        particles.Play();
        sprite.enabled = false;

        cuenta += 1;
        // cuando ganes monedas 
        texto.text = cuenta.ToString();
        //gameObject.SetActive(false);

        Destroy(gameObject, 4); //dentro de 4 segundos destruimos el objeto
        Invoke("Actualizar texto", 1);
        StartCoroutine("ActualizarTextoCoroutine");
    }

    void OnTriggerEnter2D(Collider2D other){
        if (other.gameObject.tag == "Player"){
            CogerMoneda();
        }
    }

    void ActualizarTexto(){
        texto.text = "1";
    }

   IEnumerator ActualizarTextoCoroutine() {
        yield return new WaitForSeconds(1.5f);
        texto.text = "1";
   }

    void OnTriggerExit2D(Collider2D other){
        
    }
    void OnTriggerStay2D(Collider2D other){
       
    }
}
