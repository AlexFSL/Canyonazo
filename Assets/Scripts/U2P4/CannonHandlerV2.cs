using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CannonHandlerV2 : MonoBehaviour, IPointerDownHandler
{
    public GameObject cannonBallPrefab;
    GameObject cannon;
    GameObject cross;
    float force = 40f;
    [SerializeField]
    private InputActionAsset crossMoveset;
    private InputAction moveAction;
    Vector2 moveInput;
    GameObject cannonPivotPointGO;
    Vector3 pivotLocalPosition;
    float cursorSpeed = 10f;

    void Awake()
    {
        moveAction = crossMoveset.FindAction("Move");
    }

    void OnEnable()
    {
        moveAction.performed += OnMove;
        moveAction.canceled += OnMove;
        moveAction.Enable();
    }

    void OnDisable() {
        moveAction.performed -= OnMove;
        moveAction.canceled -= OnMove;
        moveAction.Disable();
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
        
    }

    void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    void MoveCross()
    {
        Vector3 crossPosition = cross.transform.position;
        crossPosition += cursorSpeed * Time.deltaTime * new Vector3(0, moveInput.y, moveInput.x);
        crossPosition.y = Mathf.Clamp(crossPosition.y,1.4f,10.4f);
        crossPosition.z = Mathf.Clamp(crossPosition.z,-17,17);
        cross.transform.position = crossPosition;
    }

    void RotateCannon()
    {
        Vector3 pivotWorldPosition = cannonPivotPointGO.transform.position;
        Vector3 dirToCross = cross.transform.position - pivotWorldPosition;
        if(dirToCross.sqrMagnitude < 0.0001f) return; // Para evitar errores con los quaterniones

        Quaternion crossRotation = Quaternion.LookRotation(dirToCross);
        Quaternion compensationLookUp = crossRotation * Quaternion.Euler(90f,0f,0f);
        cannon.transform.SetPositionAndRotation(pivotWorldPosition - (compensationLookUp * pivotLocalPosition), compensationLookUp);
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        if (name.Equals("ShootButton"))
        {
            GameObject cannonBall;
            Rigidbody cannonBallRb;
            Vector3 shootingVector = (cross.transform.position - cannon.transform.GetChild(0).position).normalized;
            cannonBall = Instantiate(cannonBallPrefab, cannon.transform.GetChild(0).position, Quaternion.identity);
            cannonBallRb = cannonBall.GetComponent<Rigidbody>();
            cannonBallRb.AddForce(shootingVector * force, ForceMode.Impulse);
        }
        
    }

}
