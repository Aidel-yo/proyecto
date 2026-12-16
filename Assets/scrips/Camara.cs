using UnityEngine;

public class Camara : MonoBehaviour

{
    public MovimientoJugador jugador;

    public float zCamara = -10;

    // Unity  Recomienda que si mueves la camara no uses el update si no LateUpdate
    void LateUpdate()
    {
      //cambiar x, y, z
      //transform.position = jugador.transform.position;
      //cambiar x, y pero z no. La de z deberia ser siempre el valor original (-10)
      Vector3 destino = new Vector3(jugador.transform.position.x, jugador.transform.position.y , zCamara);  
      Vector3 origen = transform.position;

      //recorrer un 10% de la distancia entre la posicion original y el destino
      transform.position = Vector3.Lerp(origen, destino, 0.1f);
    }
}
