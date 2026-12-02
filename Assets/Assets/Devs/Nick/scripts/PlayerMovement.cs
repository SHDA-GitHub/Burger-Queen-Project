using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;



public class PlayerMovement : MonoBehaviour
{
    [Header("components")]
    private ThirdPersonMovement PlayerActions;
    private InputAction move;
    [SerializeField] private Rigidbody rb;
    [Header("Movements stats")]
    [SerializeField] private float MovementSpeed;
    private Vector3 Movement;
    [SerializeField] float RotateSpeed;



    void Start()
    {
        PlayerActions = new ThirdPersonMovement();
        PlayerActions.Player.Enable();
        PlayerActions.Player.Move.performed += OnMovement;
        PlayerActions.Player.Move.canceled += StopMovement;
    }

    private void StopMovement(InputAction.CallbackContext context)
    {
        Movement = Vector3.zero;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(Movement.x * -MovementSpeed, rb.linearVelocity.y , Movement.z * -MovementSpeed);
        Vector3 MoveDir = new Vector3(Movement.x * -MovementSpeed, rb.linearVelocity.y, Movement.z * -MovementSpeed);
        if(Movement != Vector3.zero)
        {
            transform.forward = Vector3.Lerp(transform.forward, MoveDir.normalized, RotateSpeed);
        }



    }

    public void OnMovement(InputAction.CallbackContext context)
    {
       
        Movement.x = context.ReadValue<Vector2>().x;
        Movement.z = context.ReadValue<Vector2>().y;
    }



}
