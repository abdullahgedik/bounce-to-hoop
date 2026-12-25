using UnityEngine;

// Runs before the ball scripts so that they read this step's velocity
[DefaultExecutionOrder(-10)]
public class MovingPlatform : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Travels from the start position to start + offset and back.")]
    [SerializeField] private Vector2 _moveOffset = new Vector2(4f, 0f);
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _waitTime = 0.5f;

    private Rigidbody2D _rb;
    private Vector2 _start;
    private bool _isReturning;
    private float _waitLeft;

    public Vector2 Velocity { get; private set; }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _start = _rb.position;
    }

    private void FixedUpdate()
    {
        if (_waitLeft > 0f)
        {
            _waitLeft -= Time.fixedDeltaTime;
            Velocity = Vector2.zero;
            _rb.linearVelocity = Velocity;
            return;
        }

        Vector2 target = _isReturning ? _start : _start + _moveOffset;
        Vector2 next = Vector2.MoveTowards(_rb.position, target, _speed * Time.fixedDeltaTime);
        Velocity = (next - _rb.position) / Time.fixedDeltaTime;
        _rb.linearVelocity = Velocity;

        if ((next - target).sqrMagnitude < 0.0001f)
        {
            _isReturning = !_isReturning;
            _waitLeft = _waitTime;
        }
    }

    private void OnDrawGizmos()
    {
        Vector2 start = Application.isPlaying ? _start : (Vector2)transform.position;
        Gizmos.DrawLine(start, start + _moveOffset);
    }
}
