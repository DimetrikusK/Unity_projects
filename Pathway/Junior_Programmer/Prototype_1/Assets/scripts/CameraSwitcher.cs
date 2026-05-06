using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public GameObject[] cameras;
    private int currentCamera = 0;
    void Start()
    {
        for (int i = 0; i < cameras.Length; i++ )
            cameras[i].SetActive(i==0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            cameras[currentCamera].SetActive(false);
            currentCamera = (currentCamera + 1) % cameras.Length;
            cameras[currentCamera].SetActive(true);
        }
    }
}
