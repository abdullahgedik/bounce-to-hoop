using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoopNet : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer _renderer;

    [Header("Frames")]
    [SerializeField] private Sprite[] _scoreFrames;
    [Tooltip("Right and left are the sides of the sprite, so they follow a mirrored hoop.")]
    [SerializeField] private Sprite[] _pushRightFrames;
    [SerializeField] private Sprite[] _pushLeftFrames;
    [SerializeField] private Sprite[] _pushDownFrames;
    [SerializeField] private Sprite[] _pushUpFrames;

    [Header("Settings")]
    [SerializeField] private float _frameTime = 0.07f;
    [Tooltip("The net moves when the ball enters this area around it.")]
    [SerializeField] private Vector2 _touchOffset = new(-0.125f, -0.47f);
    [SerializeField] private Vector2 _touchSize = new(0.85f, 0.55f);
    [Tooltip("A slower ball doesn't move the net.")]
    [SerializeField] private float _minTouchSpeed = 1f;

    private readonly List<Collider2D> _overlaps = new();
    private Sprite _restSprite;
    private bool _isTouched;
    private bool _isScoreSwing;

    private Vector2 TouchCenter => transform.TransformPoint(_touchOffset);

    private void Awake()
    {
        _restSprite = _renderer.sprite;
    }

    private void FixedUpdate()
    {
        Rigidbody2D ball = FindBall();
        bool wasTouched = _isTouched;
        _isTouched = ball != null;

        if (!_isTouched || wasTouched || _isScoreSwing)
            return;

        Vector2 velocity = ball.linearVelocity;
        if (velocity.magnitude >= _minTouchSpeed)
            Play(GetPushFrames(velocity));
    }

    public void Swing()
    {
        _isScoreSwing = true;
        Play(_scoreFrames);
    }

    private Rigidbody2D FindBall()
    {
        Physics2D.OverlapBox(TouchCenter, _touchSize, 0f, ContactFilter2D.noFilter, _overlaps);

        foreach (Collider2D overlap in _overlaps)
        {
            if (overlap.CompareTag("Player"))
                return overlap.attachedRigidbody;
        }

        return null;
    }

    private Sprite[] GetPushFrames(Vector2 velocity)
    {
        if (Mathf.Abs(velocity.x) > Mathf.Abs(velocity.y))
            return velocity.x * transform.lossyScale.x > 0f ? _pushRightFrames : _pushLeftFrames;

        return velocity.y < 0f ? _pushDownFrames : _pushUpFrames;
    }

    private void Play(Sprite[] frames)
    {
        StopAllCoroutines();
        StartCoroutine(PlayFrames(frames));
    }

    private IEnumerator PlayFrames(Sprite[] frames)
    {
        var wait = new WaitForSeconds(_frameTime);

        foreach (Sprite frame in frames)
        {
            _renderer.sprite = frame;
            yield return wait;
        }

        _renderer.sprite = _restSprite;
        _isScoreSwing = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(TouchCenter, _touchSize);
    }
}
