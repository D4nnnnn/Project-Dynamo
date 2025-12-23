using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 10f;

    public InputActionAsset inputActions;

    private InputAction moveAction;

    private Vector2 moveAmount;

    private Rigidbody playerRigidBody;

    private Vector3 moveDirection;

    private float movementY;
    private float movementX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        playerRigidBody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        Vector3 moveDirection = new Vector3(movementX, 0, movementY);

        playerRigidBody.AddForce(moveDirection * moveSpeed);
    }


    public void Move(InputAction.CallbackContext context)
    {
        //it gets the input value and converts it into a vector2
        Vector2 moveAmount = context.ReadValue<Vector2>();

        //these store the vector2's x and y into variables for the calculations in fixedupdate
        movementY = moveAmount.y;
        movementX = moveAmount.x;

        Debug.Log(context);
    }
}
