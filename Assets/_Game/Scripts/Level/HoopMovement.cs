using UnityEngine;

public class HoopMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D _rb;

    [Header("Settings")]
    [Tooltip("Negative starts towards the left.")]
    [SerializeField] private float _speed = 2f;
    [Tooltip("Seconds from one end to the other.")]
    [SerializeField, Min(0.01f)] private float _patrolDuration = 2f;

    private Vector2 _start;
    private float _time;

    private void Reset()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        _start = _rb.position;
    }

    private void FixedUpdate()
    {
        _time += Time.fixedDeltaTime;

        float distance = Mathf.PingPong(_time, _patrolDuration) * _speed;
        Vector2 target = _start + Vector2.right * distance;
        _rb.linearVelocity = (target - _rb.position) / Time.fixedDeltaTime;
    }

    private void OnDrawGizmos()
    {
        Vector2 start = Application.isPlaying ? _start : (Vector2)transform.position;
        Gizmos.DrawLine(start, start + Vector2.right * (_speed * _patrolDuration));
    }
}
