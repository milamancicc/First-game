using UnityEngine;

public class Rotator : MonoBehaviour
{
    public float spinSpeed = 50f;
    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
    }
}
