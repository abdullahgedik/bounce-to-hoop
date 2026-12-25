using UnityEngine;

public class BallAirThrows : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int _maxAirThrows = 1;
    [Tooltip("Contacts whose normal points at least this much upward count as ground.")]
    [SerializeField, Range(0f, 1f)] private float _minGroundNormalY = 0.7f;
    [Tooltip("Ground contacts are ignored this long after a throw.")]
    [SerializeField] private float _takeoffTime = 0.1f;

    private readonly ContactPoint2D[] _contacts = new ContactPoint2D[8];
    private Rigidbody2D _rb;
    private BallSticky _ballSticky;
    private int _airThrowsLeft;
    private float _lastThrowTime = float.NegativeInfinity;

    public bool CanThrow => IsSupported() || _airThrowsLeft > 0;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _ballSticky = GetComponent<BallSticky>();
        _airThrowsLeft = _maxAirThrows;
    }

    private void FixedUpdate()
    {
        if (IsSupported())
            Refill();
    }

    public void Use()
    {
        if (!IsSupported())
            _airThrowsLeft--;

        _lastThrowTime = Time.time;
    }

    public void Refill()
    {
        _airThrowsLeft = _maxAirThrows;
    }

    private bool IsSupported()
    {
        if (Time.time - _lastThrowTime < _takeoffTime)
            return false;

        if (_ballSticky.IsStuck || _rb.IsSleeping())
            return true;

        int count = _rb.GetContacts(_contacts);
        for (int i = 0; i < count; i++)
        {
            Vector2 normal = (_rb.worldCenterOfMass - _contacts[i].point).normalized;

            if (normal.y >= _minGroundNormalY)
                return true;
        }

        return false;
    }
}
