using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class TargetHandler : MonoBehaviour
{
    // Variable que contiene el estado actual de la diana
    int state;

    void Start()
    {
        // Se inicializa el estado a 0, como no interactuada
        state = 0;
    }
    void Update()
    {
        // Se va comprobando en qué estado está la diana en cada momento para saber qué comportamiento tiene que tener
        switch (state)
        {
            // Cambia de color una vez, luego aumenta la variable state para que no vuelva a acceder y cambiar de 
            // color de nuevo en el próximo bucle
            case 1:
                gameObject.GetComponent<MeshRenderer>().material.color = Random.ColorHSV();
                state++;
                break;
            // Rota la diana un poco cada frame en el eje Z de ángulos de Euler, dando así un movimiento contínuo y
            // constante
            case 3:
                transform.Rotate(new Vector3(1,0,0));
                break;
            // Destruye la diana y con ello esta instancia del script
            case 4:
                Destroy(gameObject);
                break;
        }
    }
    // Si detecta una colisión (en este caso solo sería de una bala de cañón), aumenta en uno el estado de la diana y
    // destruye la bala
    void OnCollisionEnter(Collision other)
    {
        state++;
        Destroy(other.gameObject);
        GameManager.Decrement();
    }
}
