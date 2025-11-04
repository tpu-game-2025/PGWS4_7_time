using UnityEngine;

public class RotateObjectScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float rotateSpeed = 360.0f * Time.deltaTime / 10.0f;
        transform.Rotate(0,rotateSpeed,0);
    }
}
