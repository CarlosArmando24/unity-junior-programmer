using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Movement tunning (editable in inspector)
    public float speed = 25f;
    public float turnSpeed = 75f;

    // Input system action exposed in inspector for binding  (WASD/Arrow Keys)
    public InputAction moveAction;

    // Current input value  (x = left/right, y = forward/back), kept private for internal use
    private Vector2 moveInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Enable the moveAction so it starts reading input
        moveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        // Read the 2D vector from moveAction (x: horizontal, y: vertical)
        moveInput = moveAction.ReadValue<Vector2>();
        // Move forward/back along local Z using the y component
        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y); // speed meters per second
        // Rotate around local Y (yaw) using the x component
        transform.Rotate(Vector3.up * Time.deltaTime * turnSpeed * moveInput.x); // The vehicle will be able to ratate
        //transform.Translate(Vector3.right * Time.deltaTime * turnSpeed * moveInput.x);
    }
}
