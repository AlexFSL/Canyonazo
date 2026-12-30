using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class TargetHandlerV3 : MonoBehaviour
{
    GameObject targetPositions;
    int previousPosition = -1;
    public static event Action TargetScored;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
        int nextPosition;
        do{
            nextPosition = Random.Range(0, targetPositions.transform.childCount);
        }while(nextPosition == previousPosition);
        
        Transform childPosition = targetPositions.transform.GetChild(nextPosition);
        transform.position = childPosition.position;
        previousPosition = nextPosition;
    }

    void OnTriggerEnter(Collider other)
    {
        RelocateTarget();
        TargetScored?.Invoke();
        Destroy(other.gameObject);
    }
}
