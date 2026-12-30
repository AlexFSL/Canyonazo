using UnityEngine;

public class Bullet : MonoBehaviour
{
    float time = 0;
    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        if(time >= 6) Destroy(gameObject);
    }
}
