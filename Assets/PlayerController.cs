using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

using System;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public float fallThreshold = -5f;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI winText;
    private Rigidbody rb;
    public int score = 0;
    private int totalPickups = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        totalPickups = GameObject.FindGameObjectsWithTag("PickUp").Length;

        if (winText != null)
        {
            winText.gameObject.SetActive(false);
        }
        UpdateScoreText();
    }
    void FixedUpdate()
    {
        if(transform.position.y < fallThreshold)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }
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
            score++;
            UpdateScoreText();

            if(score >= totalPickups && winText != null)
            {
                winText.gameObject.SetActive(true);
            }
        }
    }

    void UpdateScoreText()
    {
        if(scoreText != null)
        {
            scoreText.text = "Score: " + score + " / " + totalPickups;
        }
    }
}
