using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class ClickableProp : MonoBehaviour
{
    [SerializeField] private string propId = "test_prop";
    [SerializeField] private Color activatedColor = Color.red;

    private SpriteRenderer _spriteRenderer;
    private bool _isActivated;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnMouseDown()
    {
        if (_isActivated)
            return;

        _isActivated = true;
        _spriteRenderer.color = activatedColor;

        WorldEvents.RaisePropActivated(propId);

                Debug.Log($"Prop activated: {propId}");
    }
}