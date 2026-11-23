using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Animations;

public class movement_player : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private InputAction moveAction;
    private bool IsMoving;
    private float MoveX;
    private float Movey;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        moveAction = InputSystem.actions.FindAction("Move");
    }

   
    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }


}