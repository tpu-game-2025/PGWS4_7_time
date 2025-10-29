using UnityEngine;

public class RotateText : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        float rotateSpeed = 360f * Time.deltaTime / 10f;
        transform.Rotate(0, rotateSpeed, 0);
    }
}
