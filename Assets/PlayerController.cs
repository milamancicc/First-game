using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void FixedUpdate()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        float moveHorizontal = 0f;
        float moveVertical = 0f;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) moveHorizontal -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) moveHorizontal += 1f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) moveVertical += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) moveVertical -= 1f;

        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical).normalized;
        rb.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);

        }
    }
}
