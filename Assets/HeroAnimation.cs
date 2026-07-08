using UnityEngine;

[RequireComponent(typeof(Animator))]
public sealed class HeroAnimation : MonoBehaviour
{
    private static readonly int BaseHash = Animator.StringToHash("base");
    private static readonly int BlinkHash = Animator.StringToHash("blink");
    private static readonly int WowHash = Animator.StringToHash("wow");
    private static readonly int AfkHash = Animator.StringToHash("New Animation");

    [SerializeField] private float fadeDuration = 0.1f;

    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void PlayBase()
    {
        _animator.CrossFade(BaseHash, fadeDuration);
    }

    public void PlayBlink()
    {
        _animator.CrossFade(BlinkHash, fadeDuration);
    }

    public void PlayWow()
    {
        _animator.CrossFade(WowHash, fadeDuration);
    }

    public void PlayAfk()
    {
        _animator.CrossFade(AfkHash, fadeDuration);
    }
}