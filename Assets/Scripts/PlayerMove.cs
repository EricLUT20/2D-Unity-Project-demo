using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    Rigidbody2D rb;
    public Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float moveX = 0f;
        float moveY = 0f;

        if (Keyboard.current.wKey.isPressed) {
            moveY = 1f;
        }
        if (Keyboard.current.sKey.isPressed) {
            moveY = -1f;
        }
        if (Keyboard.current.aKey.isPressed) {
            moveX = -1f;
        }
        if (Keyboard.current.dKey.isPressed) {
            moveX = 1f;
        }

        moveInput = new Vector2(moveX, moveY);
        Vector2 move = moveInput.normalized;
        rb.linearVelocity = move * speed;
    }
}
