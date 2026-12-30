using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class TargetHandlerV4 : MonoBehaviour
{
    GameObject targetPositions;
    public static event Action TargetScored;
    public GameObject wall;

    void OnEnable()
    {
        GameManagerV4.FinishGame += DisableTarget;
    }

    void OnDisable()
    {
        GameManagerV4.FinishGame -= DisableTarget;
    }

    void Start()
    {
        targetPositions = GameObject.Find("TargetPositions");
        RelocateTarget();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void RelocateTarget()
    {
        float targetHalfSize = transform.localScale.x/2;
        Vector3 wallSize = wall.transform.localScale;
        float posZ = Random.Range(-wallSize.z/2+targetHalfSize, wallSize.z/2-targetHalfSize);
        float posY = Random.Range(targetHalfSize, wallSize.y-targetHalfSize);
        Vector3 randomPos = new(transform.position.x, posY, posZ);
        transform.position = randomPos;
    }

    void OnTriggerEnter(Collider other)
    {
        RelocateTarget();
        TargetScored?.Invoke();
        Destroy(other.gameObject);
    }

    void DisableTarget()
    {
        gameObject.SetActive(false);
    }
}
