using UnityEngine;

public class propeller : MonoBehaviour
{
    private float rotation = 900f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Rotation propeller
        transform.Rotate(Vector3.back * rotation * Time.deltaTime);
    }
}
