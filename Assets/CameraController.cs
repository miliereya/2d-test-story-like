using UnityEngine;
using UnityEngine.InputSystem;

public sealed class CameraController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float zoomLerpSpeed = 12f;
    [SerializeField] private float zoomInMultiplier = 0.5f;

    private Camera _camera;
    private float _defaultOrthographicSize;
    private float _targetOrthographicSize;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        _defaultOrthographicSize = _camera.orthographicSize;
        _targetOrthographicSize = _defaultOrthographicSize;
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

        if (keyboard.qKey.wasPressedThisFrame)
            _targetOrthographicSize = _defaultOrthographicSize * zoomInMultiplier;

        if (keyboard.eKey.wasPressedThisFrame)
            _targetOrthographicSize = _defaultOrthographicSize;

        _camera.orthographicSize = Mathf.Lerp(
            _camera.orthographicSize,
            _targetOrthographicSize,
            1f - Mathf.Exp(-zoomLerpSpeed * Time.deltaTime));
    }
}
