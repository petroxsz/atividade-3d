using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody rb;
    private Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        moveInput = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) moveInput.y += 1f;
            if (Keyboard.current.sKey.isPressed) moveInput.y -= 1f;
            if (Keyboard.current.aKey.isPressed) moveInput.x -= 1f;
            if (Keyboard.current.dKey.isPressed) moveInput.x += 1f;

            // fallback para setas
            if (Keyboard.current.upArrowKey.isPressed) moveInput.y += 1f;
            if (Keyboard.current.downArrowKey.isPressed) moveInput.y -= 1f;
            if (Keyboard.current.leftArrowKey.isPressed) moveInput.x -= 1f;
            if (Keyboard.current.rightArrowKey.isPressed) moveInput.x += 1f;
        }

        
        if (moveInput.sqrMagnitude > 1f) moveInput.Normalize();

    }

    void FixedUpdate()
    {
        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = transform.right;
        right.y = 0f;
        right.Normalize();

        Vector3 move = (right * moveInput.x + forward * moveInput.y) * speed;

        rb.MovePosition(rb.position + move * Time.fixedDeltaTime);
    }
}
