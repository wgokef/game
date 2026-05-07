using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControler : MonoBehaviour
{
    private InputAction moveAction, jumpAction;
    public float playerSpeed = 5f;
    public float jumpPower = 3f;
    private float gravity = -9.81f;
    private bool isGrounded;
    private CharacterController player;
    Vector3 playerVelocity;

    void Start()
    {
        player = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
    }

    void Update() // Changed from FixedUpdate to Update for input responsiveness
    {
        isGrounded = player.isGrounded;
        
        // Handle jumping
        if (isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = -2f; // Small downward force to keep grounded
        }
        
        if (isGrounded && jumpAction.triggered)
        {
            playerVelocity.y = Mathf.Sqrt(jumpPower * -2f * gravity);
        }
        
        // Apply gravity
        playerVelocity.y += gravity * Time.deltaTime; // Fixed: changed to Time.deltaTime
        
        // Get movement input
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);
        
        // Apply movement and gravity using CharacterController.Move()
        Vector3 finalMove = move * playerSpeed * Time.deltaTime;
        finalMove.y = playerVelocity.y * Time.deltaTime;
        
        player.Move(finalMove);
        
        // Optional: Debug movement
        if (moveInput != Vector2.zero)
        {
            Debug.Log($"Moving: {moveInput}");
        }
    }
}