using Unity.VisualScripting;
using UnityEngine;

public class TargetHandlerV2 : MonoBehaviour
{
    GameObject targetPositions;
    int previousPosition = -1;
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
        Destroy(other.gameObject);
    }
}
