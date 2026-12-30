using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CannonHandlerV4 : MonoBehaviour
{
    public GameObject cannonBallPrefab;
    public Slider powerSlider;
    GameObject cannon;
    GameObject cross;
    float force = 100f;
    float power;
    bool isCharging = false;
    [SerializeField]
    private InputActionAsset crossMoveset;
    private InputAction moveAction;
    Vector2 moveInput;
    GameObject cannonPivotPointGO;
    Vector3 pivotLocalPosition;
    float cursorSpeed = 10f;
    public static event Action NewBullet;
    private Color powerColor = Color.green;

    void Awake()
    {
        moveAction = crossMoveset.FindAction("Move");
    }

    void OnEnable()
    {
        moveAction.performed += OnMove;
        moveAction.canceled += OnMove;
        moveAction.Enable();

        GameManagerV4.FinishGame += DisableCross;
    }

    void OnDisable()
    {
        moveAction.performed -= OnMove;
        moveAction.canceled -= OnMove;
        moveAction.Disable();

        GameManagerV4.FinishGame -= DisableCross;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cannon = GameObject.Find("Cannon");
        cross = GameObject.Find("Cross");
        cannonPivotPointGO = GameObject.Find("CannonPivotPoint");
        pivotLocalPosition = cannonPivotPointGO.transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        MoveCross();
        RotateCannon();
        if(isCharging) IncreaseAndUpdatePower();
    }

    void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    void MoveCross()
    {
        Vector3 crossPosition = cross.transform.position;
        crossPosition += cursorSpeed * Time.deltaTime * new Vector3(0, moveInput.y, moveInput.x);
        crossPosition.y = Mathf.Clamp(crossPosition.y, 1.4f, 10.4f);
        crossPosition.z = Mathf.Clamp(crossPosition.z, -17, 17);
        cross.transform.position = crossPosition;
    }

    void RotateCannon()
    {
        Vector3 pivotWorldPosition = cannonPivotPointGO.transform.position;
        Vector3 dirToCross = cross.transform.position - pivotWorldPosition;
        if (dirToCross.sqrMagnitude < 0.0001f) return; // Para evitar errores con los quaterniones

        Quaternion crossRotation = Quaternion.LookRotation(dirToCross);
        Quaternion compensationLookUp = crossRotation * Quaternion.Euler(90f, 0f, 0f);
        cannon.transform.SetPositionAndRotation(pivotWorldPosition - (compensationLookUp * pivotLocalPosition), compensationLookUp);
    }

    public void ChargeShot()
    {
        isCharging = true;
    }

    private void IncreaseAndUpdatePower()
    {
        float increment = 1f * Time.deltaTime;
        powerSlider.value = Math.Clamp(powerSlider.value+ increment,0.1f,1f);
        powerColor.r = Math.Clamp(powerColor.r + increment, 0f, 1f);
        powerColor.g = Math.Clamp(powerColor.g - increment,0f, 1f);
        powerSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = powerColor;
        power = force * powerSlider.value;
        //CAMBIAMOS A GAMEMANAGER V4
        GameManagerV4.UpdatePowerUI(power);
    }

    public void Shoot()
    {
        GameObject cannonBall;
        Rigidbody cannonBallRb;
        Vector3 shootingVector = (cross.transform.position - cannon.transform.GetChild(0).position).normalized;
        cannonBall = Instantiate(cannonBallPrefab, cannon.transform.GetChild(0).position, Quaternion.identity);
        cannonBallRb = cannonBall.GetComponent<Rigidbody>();
        cannonBallRb.AddForce(shootingVector * power, ForceMode.Impulse);
        NewBullet?.Invoke();
        powerColor = Color.green;
        powerSlider.value = 0.1f;
        isCharging = false;
        power = force * powerSlider.value;
        //CAMBIAMOS A GAMEMANAGER V4
        GameManagerV4.UpdatePowerUI(power);
    }
    
    void DisableCross()
    {
        cross.SetActive(false);
    }

}
