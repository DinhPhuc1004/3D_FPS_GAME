using UnityEngine;

public class FPSCamera : MonoBehaviour
{   public float mouseSensitivity = 100f;
    private float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Khóa con trỏ chuột
    }

    void Update()
    {
        // Lấy input chuột
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Xoay camera lên xuống
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Giới hạn góc nhìn
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Xoay nhân vật trái phải
        transform.parent.Rotate(Vector3.up * mouseX);
    }
}