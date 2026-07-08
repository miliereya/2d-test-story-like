using UnityEngine;
using UnityEngine.InputSystem;

public sealed class CameraController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float minZoom = 2f;
    [SerializeField] private float maxZoom = 15f;

    private Camera _camera;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        Vector2 direction = Vector2.zero;

        if (keyboard.leftArrowKey.isPressed) direction.x--;
        if (keyboard.rightArrowKey.isPressed) direction.x++;
        if (keyboard.upArrowKey.isPressed) direction.y++;
        if (keyboard.downArrowKey.isPressed) direction.y--;

        transform.position += (Vector3)(direction.normalized * moveSpeed * Time.deltaTime);

        if (keyboard.qKey.isPressed)
            _camera.orthographicSize += zoomSpeed * Time.deltaTime;

        if (keyboard.eKey.isPressed)
            _camera.orthographicSize -= zoomSpeed * Time.deltaTime;

        _camera.orthographicSize = Mathf.Clamp(_camera.orthographicSize, minZoom, maxZoom);
    }
}