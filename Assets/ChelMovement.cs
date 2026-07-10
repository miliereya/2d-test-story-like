using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public sealed class ChelMovement : MonoBehaviour
{
    private static readonly int BaseHash = Animator.StringToHash("base");
    private static readonly int WalkHash = Animator.StringToHash("walk7");

    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float fadeDuration = 0.08f;

    private Animator _animator;
    private bool _isWalking;
    private float _initialScaleX;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _initialScaleX = Mathf.Abs(transform.localScale.x);
    }

    private void Start()
    {
        _animator.Play(BaseHash);
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            SetWalking(false);
            return;
        }

        var input = Vector2.zero;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.x -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.x += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.y -= 1f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.y += 1f;

        var direction = input.normalized;
        transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);

        if (!Mathf.Approximately(direction.x, 0f))
        {
            var scale = transform.localScale;
            scale.x = _initialScaleX * Mathf.Sign(direction.x);
            transform.localScale = scale;
        }

        SetWalking(direction.sqrMagnitude > 0f);
    }

    private void SetWalking(bool isWalking)
    {
        if (_isWalking == isWalking) return;

        _isWalking = isWalking;
        _animator.CrossFade(isWalking ? WalkHash : BaseHash, fadeDuration);
    }
}
