using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    private float topBound =  40f;
    private float lowerBound = -10;
    void Start()
    {
        
    }
    void Update()
    {
        if (transform.position.z > topBound)
        {
            Destroy(gameObject);
        }
        else if (transform.position.z < lowerBound)
        {
            Destroy(gameObject);
        }
    }
}
