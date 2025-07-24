using UnityEngine;

public class ShotgunAiming : MonoBehaviour
{
    public Transform gunObject;             // Súng
    public Transform hipPosition;           // Vị trí thường
    public Transform aimPosition;           // Vị trí ngắm
    public float aimSpeed = 10f;            // Tốc độ chuyển động

    public Camera playerCamera;
    public float normalFOV = 60f;
    public float aimFOV = 40f;
    public float zoomSpeed = 10f;

    private bool isAiming;

    void Update()
    {
        isAiming = Input.GetButton("Fire2");

        
        Transform targetPos = isAiming ? aimPosition : hipPosition;
gunObject.localPosition = Vector3.Lerp(gunObject.localPosition, targetPos.localPosition, Time.deltaTime * aimSpeed);
gunObject.localRotation = Quaternion.Slerp(gunObject.localRotation, targetPos.localRotation, Time.deltaTime * aimSpeed);

        
        float targetFOV = isAiming ? aimFOV : normalFOV;
        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, Time.deltaTime * zoomSpeed);
    }
}
