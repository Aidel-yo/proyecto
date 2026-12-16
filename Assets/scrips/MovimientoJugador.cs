using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    //variable para salto 
    public float salto;
    public float velocidad;
    public bool grounded;
    public Rigidbody2D rb;
    public Animator animator;



    

    // Update is called once per frame
    void Update()
    {
        Move();
        Jump();
        
        }

    



void Move(){

    bool isWalking = false;
    int direccion = +1;// -+1 segun done mire+
    //moverse a la derecha cuando pulsas la d
    if (Input.GetKey("d")){
        isWalking = true;
        transform.position += new Vector3(velocidad * Time.deltaTime, 0 ,0);

        }
        // Moverse a la izquierda cuando pulsas la a
    if (Input.GetKey("a")){
        direccion = -1;
        isWalking = true;
        transform.position += new Vector3(-velocidad * Time.deltaTime , 0 ,0);
        }
    animator.SetBool("isWalking", isWalking);
    
    if (isWalking == true) {
        transform.localScale = new Vector3(direccion, 1, 1);  
    }
        
}



void Jump (){
    //salto usando las fisicas del rigidbody
    if (Input.GetKeyDown(KeyCode.Space)&& grounded){
        rb.AddForce(transform.up * salto);
    }
}
}









// invencibiidad https://www.aleksandrhovhannisyan.com/blog/invulnerability-frames-in-unity/
// recolocar 
// reiniciar escena al morir https://discussions.unity.com/t/resetting-level/800973/2

