using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRotationComponent : MonoBehaviour
{
    [SerializeField]
    InputActionReference Look;

    [SerializeField]
    Camera CameraChild;

    [SerializeField]
    private float cameraSpeed = 5f;

    private float pitch;
    private float yaw;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Vector2 direction = Look.action.ReadValue<Vector2>();

        pitch -= direction.y * cameraSpeed * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -45.0f, 46.0f);

        yaw += direction.x * cameraSpeed * Time.deltaTime;

        transform.rotation = Quaternion.Euler(0, yaw, 0);
        CameraChild.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
    }
}
