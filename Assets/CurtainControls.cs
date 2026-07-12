using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class CurtainControls : MonoBehaviour
{
    [SerializeField] private bool startOpened = true;
    [SerializeField] private float framesPerSecond = 12f;
    [SerializeField] private Sprite[] frames = new Sprite[0];

    private SpriteRenderer _spriteRenderer;
    private float _framePosition;
    private int _direction;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();

        var animator = GetComponent<Animator>();
        if (animator != null)
            animator.enabled = false;
    }

    private void Start()
    {
        if (frames.Length == 0) return;

        _framePosition = startOpened ? frames.Length - 1 : 0;
        ApplyFrame();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.digit1Key.wasPressedThisFrame)
            _direction = -1;

        if (keyboard.digit2Key.wasPressedThisFrame)
            _direction = 1;

        if (_direction == 0 || frames.Length == 0) return;

        _framePosition += _direction * framesPerSecond * Time.deltaTime;
        if (_framePosition <= 0f)
        {
            _framePosition = 0f;
            _direction = 0;
        }
        else if (_framePosition >= frames.Length - 1)
        {
            _framePosition = frames.Length - 1;
            _direction = 0;
        }

        ApplyFrame();
    }

    private void ApplyFrame()
    {
        _spriteRenderer.sprite = frames[Mathf.RoundToInt(_framePosition)];
    }
}
