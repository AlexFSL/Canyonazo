using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    static GameObject ballCounterTextGO;
    // Este is importante para que no se líen y se pisen los scripts. Es una lista de
    // las balas de cañón instanciadas
    public static GameObject[] cannonBalls;
    static int ballNumber;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballCounterTextGO = GameObject.Find("BallCounter");
        ballNumber = 0;
    }

    // Update is called once per frame
    void Update()
    {
        ballCounterTextGO.GetComponent<TextMeshProUGUI>().text = ballNumber + "";
    }


    public static void Increment()
    {
        cannonBalls = GameObject.FindGameObjectsWithTag("CannonBall");
        ballNumber++;
    }

    public static void Decrement()
    {
        cannonBalls = GameObject.FindGameObjectsWithTag("CannonBall");
        ballNumber--;
    }

    public static void Reset()
    {
        cannonBalls = GameObject.FindGameObjectsWithTag("CannonBall");
        ballNumber = 0;
    }
}
