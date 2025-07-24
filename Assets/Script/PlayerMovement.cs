using UnityEngine;

public class FPSMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    private Rigidbody rb;
    private Vector3 moveDirection;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;  // Ngăn Rigidbody bị quay lung tung khi va chạm
    }

    void Update()
    {
        MoveInput();
        JumpInput();
    }

    private void MoveInput()
    {
        float horizontal = Input.GetAxis("Horizontal");  // A/D hoặc Left/Right
        float vertical = Input.GetAxis("Vertical");      // W/S hoặc Up/Down

        // Tính hướng di chuyển dựa trên hướng nhân vật đang quay
        Vector3 direction = transform.right * horizontal + transform.forward * vertical;
        moveDirection = direction.normalized * moveSpeed;
    }

    private void JumpInput()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        // Di chuyển nhân vật bằng Rigidbody
        Vector3 velocity = new Vector3(moveDirection.x, rb.linearVelocity.y, moveDirection.z);
        rb.linearVelocity = velocity;
    }

    private void OnCollisionStay(Collision collision)
    {
        // Kiểm tra nếu đang đứng trên mặt đất
        isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}
