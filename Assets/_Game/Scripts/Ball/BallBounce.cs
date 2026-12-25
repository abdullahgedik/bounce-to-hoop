using System;
using UnityEngine;

public class BallBounce : MonoBehaviour
{
    public event Action<Vector2, Vector2, float> OnImpact;

    [Header("Settings")]
    [Tooltip("Impacts slower than this don't bounce.")]
    [SerializeField] private float _minBounceSpeed = 3f;
    [Tooltip("Impacts faster than this bounce with the material's full bounciness.")]
    [SerializeField] private float _fullBounceSpeed = 8f;

    private Rigidbody2D _rb;
    private CircleCollider2D _circleCollider;
    private BallAirThrows _airThrows;
    private Vector2 _lastVelocity;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _circleCollider = GetComponent<CircleCollider2D>();
        _airThrows = GetComponent<BallAirThrows>();
    }

    private void FixedUpdate()
    {
        _lastVelocity = _rb.linearVelocity;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_rb.bodyType != RigidbodyType2D.Dynamic || collision.contactCount == 0)
            return;

        Vector2 point = collision.GetContact(0).point;
        Vector2 normal = (_rb.worldCenterOfMass - point).normalized;
        Vector2 surfaceVelocity = collision.collider.TryGetComponent(out MovingPlatform platform)
            ? platform.Velocity
            : Vector2.zero;
        float impactSpeed = -Vector2.Dot(_lastVelocity - surfaceVelocity, normal);

        if (collision.collider.TryGetComponent(out BouncePad pad) && pad.IsTopContact(normal))
        {
            pad.Launch(_rb);
            _airThrows.Refill();
            OnImpact?.Invoke(point, normal, impactSpeed);
            return;
        }

        if (impactSpeed <= 0f)
            return;

        OnImpact?.Invoke(point, normal, impactSpeed);

        PhysicsMaterial2D material = _circleCollider.sharedMaterial;
        float bounciness = material != null ? material.bounciness : 0f;

        if (collision.collider.TryGetComponent(out BreakableBlock block) && block.TryBreak(impactSpeed))
        {
            if (block.PassThrough)
            {
                _rb.linearVelocity = _lastVelocity * block.SpeedKept;
                return;
            }

            bounciness = block.Rebound;
        }

        float fade = Mathf.InverseLerp(_minBounceSpeed, _fullBounceSpeed, impactSpeed);
        float bounceSpeed = impactSpeed * bounciness * fade;

        Vector2 velocity = _rb.linearVelocity;
        float normalSpeed = Vector2.Dot(velocity, normal);
        float targetSpeed = bounceSpeed + Vector2.Dot(surfaceVelocity, normal);
        _rb.linearVelocity = velocity + normal * (targetSpeed - normalSpeed);
    }
}
