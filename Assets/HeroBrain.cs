using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class HeroBrain : MonoBehaviour
{
    [SerializeField] private string targetPropId = "test_prop";
    [SerializeField] private float reactionDelay = 1f;

    private SpriteRenderer _spriteRenderer;
    private bool _hasReacted;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        WorldEvents.PropActivated += OnPropActivated;
    }

    private void OnDisable()
    {
        WorldEvents.PropActivated -= OnPropActivated;
    }

    private void OnPropActivated(string propId)
    {
        if (_hasReacted)
            return;

        if (propId != targetPropId)
            return;

        _hasReacted = true;
        StartCoroutine(ReactSequence());
    }

    private IEnumerator ReactSequence()
    {
        Debug.Log("Hero noticed world event...");

        yield return new WaitForSeconds(reactionDelay);

        _spriteRenderer.color = Color.green;
        transform.position += Vector3.right * 2f;

        Debug.Log("Hero reacted to world event");
    }
}