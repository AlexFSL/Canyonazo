using System.Linq;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using Random = UnityEngine.Random;

public class CannonHandler : MonoBehaviour, IPointerDownHandler
{
    // Variable pública del prefab de la bala que el cañón instanciará
    public GameObject cannonBallPrefab;

    /**
        Este grupo de variables es estático para asegurarnos que no se repiten estas
        variables ya que este script será usado por los tres botones del ejercicio
    **/
    // Referencia al cañón
    static GameObject cannon;
    // Intensidad de la fuerza
    static float force = 20f;
    // 5 Colores básicos preparados
    static Color[] basicColors = { Color.cyan, Color.magenta, Color.white, Color.yellow, Color.black };
    // Referencia al MeshRenderer del cañón. Solo está para no ponerlo más abajo, pero 
    // se podría.
    static MeshRenderer cannonMeshRenderer;
    // Color inicial del cañón
    static Color cannonBaseColor;
    // Distancia mínima de entre todas las balas con el cañón para implementar la lógica
    // del cambio de color.
    static float minDistance;
    
    // Se comienza inicializando las variables que hagan referencia a objetos o componentes 
    // de objetos ya presentes en la escena
    void Start()
    {
        cannon = GameObject.Find("Cannon");
        cannonMeshRenderer = cannon.GetComponent<MeshRenderer>();
        cannonBaseColor = cannonMeshRenderer.material.color;
    }

    void Update()
    {
        // En cada frame se calcula la distancia de cada bala con el cañón y nos quedamos 
        // con la mínima distancia encontrada
        minDistance = 0;
        // Este if es para evitar problemas cuando el array no esté inicializado o esté vacío
        if(GameManager.cannonBalls is not null)
        {
            foreach (GameObject ball in GameManager.cannonBalls)
            {
                // Similar al if del array, aquí se comprueba, por si acaso, si la bola 
                // almacenada en el array todavía existe, ya que podría haberse borrado
                if(ball != null)
                {
                    float distance = Vector3.Distance(ball.transform.position, cannon.transform.position);
                    // Coger la bola a menor distancia
                    if (minDistance == 0 || math.abs(minDistance) > math.abs(distance)) minDistance = distance;
                }
            }
            // Si la distancia mínima al cañón es menor a un valor arbitrario, cambia a un tono rojizo 
            // el color del cañón de forma gradual mientras más cercana esté la bola al cañón. Este 
            // efecto se atenua hasta desaparecer por completo en el momento la distancia equivale o 
            // supera al valor arbitrario (En este caso 7. Podría haberlo hecho variable la verdad).
            if (minDistance < 7)
            {
                //Dependiendo de la bola a menor distancia, cambiar el color del cañon
                cannonMeshRenderer.material.color = cannonBaseColor + new Color(1-(minDistance/7),0,0);
            }else cannonMeshRenderer.material.color = cannonBaseColor;            
        }

    }

    // Dependiendo del botón pulsado, hace la lógica correspondiente que se pide en el ejercicio
    public void OnPointerDown(PointerEventData eventData)
    {
        // Variables auxiliares en caso de pulsarse el 1er o 3er botón
        GameObject cannonBall;
        Rigidbody cannonBallRb;
        // Para saber el botón que llama al evento
        switch (name)
        {
            // Instancia y dispara el prefab en la dirección del eje Y del cañón, que está torcido de la misma manera. 
            case "ShootButton":
                cannonBall = Instantiate(cannonBallPrefab, cannon.transform.GetChild(0).position, Quaternion.identity);
                cannonBallRb = cannonBall.GetComponent<Rigidbody>();
                cannonBallRb.AddForce(cannon.transform.up * force, ForceMode.Impulse);
                GameManager.Increment();
                break;
            // Oblitera las balas una a una
            case "DeleteBallsButton":
                foreach(GameObject ball in GameManager.cannonBalls)
                {
                    Destroy(ball);
                }
                GameManager.Reset();
                break;
            // Similar al 1er botón, pero con variaciones de color, fuerza, tamaño y dirección (esto último es cosa mía)
            case "RandomShotButton":
                cannonBall = Instantiate(cannonBallPrefab, cannon.transform.GetChild(0).position, Quaternion.identity);
                cannonBall.transform.localScale *= Random.Range(0.5f, 2);
                cannonBall.GetComponent<MeshRenderer>().material.color = basicColors[Random.Range(0, basicColors.Length)];
                cannonBallRb = cannonBall.GetComponent<Rigidbody>();
                cannonBallRb.AddForce(Quaternion.AngleAxis(Random.Range(-30f, 30f), cannon.transform.right) * cannon.transform.up * Random.Range(force * 0.5f, force * 2), ForceMode.Impulse);
                GameManager.Increment();
                break;
        }
        
    }
}
