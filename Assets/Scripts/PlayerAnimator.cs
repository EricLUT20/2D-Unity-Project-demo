using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimator : MonoBehaviour
{
    private Animator animator;
    private PlayerMove playerMove;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        animator = GetComponent<Animator>();
        playerMove = GetComponent<PlayerMove>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Check if player is moving
        bool isMoving = playerMove.moveInput.magnitude > 0;
        animator.SetBool("Move", isMoving);

        // Flip sprite based on horizontal movement
        if (playerMove.moveInput.x < 0) {
            spriteRenderer.flipX = true;
        } else if (playerMove.moveInput.x > 0) {
            spriteRenderer.flipX = false;
        }
    }
}
