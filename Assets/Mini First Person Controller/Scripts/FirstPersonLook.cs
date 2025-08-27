using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonLook : MonoBehaviour
{
    public float mouseSens = 100f;
    public Transform playerBody;

    private float _xRotate = 0f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        if (Mouse.current == null)
        {
            return;
        }

        float mouseX = Mouse.current.delta.x.value * mouseSens * Time.deltaTime;
        float mouseY = Mouse.current.delta.y.value * mouseSens * Time.deltaTime;

        playerBody.Rotate(Vector3.up * mouseX);
        _xRotate -= mouseY;

        _xRotate = Mathf.Clamp(_xRotate, -90f, 90f);

        transform.localRotation = Quaternion.Euler(_xRotate, -90, 0);
    }
}
