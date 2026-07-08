using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(HeroAnimation))]
public sealed class HeroAnimationTester : MonoBehaviour
{
    private HeroAnimation _animation;

    private void Awake()
    {
        _animation = GetComponent<HeroAnimation>();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.digit1Key.wasPressedThisFrame)
            _animation.PlayBase();

        if (keyboard.digit2Key.wasPressedThisFrame)
            _animation.PlayBlink();

        if (keyboard.digit3Key.wasPressedThisFrame)
            _animation.PlayWow();

        if (keyboard.digit4Key.wasPressedThisFrame)
            _animation.PlayAfk();
    }
}