using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementComponent : MonoBehaviour
{
    [SerializeField]
    InputActionReference Move;

    Rigidbody rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        Time.timeScale = 1.0f;
    }
    [SerializeField]
    private float speed = 5f;

    private void FixedUpdate()
    {
        Vector2 direction = Move.action.ReadValue<Vector2>();
        Vector3 moveDir = (transform.right * direction.x + transform.forward * direction.y).normalized;

        rb.linearVelocity = new Vector3(moveDir.x * speed, rb.linearVelocity.y, moveDir.z * speed);
    }
}
