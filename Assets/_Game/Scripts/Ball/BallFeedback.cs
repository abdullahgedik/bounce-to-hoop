using UnityEngine;

public class BallFeedback : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer _visual;

    [Header("Aim")]
    [Tooltip("How far the ball is pulled back at full power.")]
    [SerializeField] private float _aimPull = 0.1f;
    [SerializeField] private float _trembleAmount = 0.03f;
    [SerializeField] private float _trembleSpeed = 55f;

    [Header("Squash")]
    [SerializeField] private float _throwStretch = 0.35f;
    [SerializeField] private float _bounceSquash = 0.35f;
    [SerializeField] private float _springStrength = 500f;
    [SerializeField] private float _springDamping = 20f;

    [Header("Impacts")]
    [Tooltip("Slower impacts are silent and leave no dust.")]
    [SerializeField] private float _minImpactSpeed = 4f;
    [Tooltip("Impacts this fast get the full effect and shake the camera.")]
    [SerializeField] private float _hardImpactSpeed = 20f;

    [Header("Colors")]
    [SerializeField] private Color _spentTint = new Color(0.55f, 0.55f, 0.65f, 1f);
    [SerializeField] private Color _dustColor = new Color(1f, 0.95f, 0.84f, 0.8f);
    [SerializeField] private Color _weakAimColor = Color.white;
    [SerializeField] private Color _strongAimColor = new Color(0.87f, 0.44f, 0.15f, 1f);
    [SerializeField] private Color _ballColor = new Color(0.87f, 0.44f, 0.15f, 1f);

    private BallMovement _ballMovement;
    private BallBounce _ballBounce;
    private BallSticky _ballSticky;
    private BallAirThrows _airThrows;
    private LineRenderer _line;
    private CircleCollider2D _circleCollider;
    private Transform _pivot;

    private Vector2 _axis = Vector2.up;
    private float _squash;
    private float _squashVelocity;
    private float _aimPower;
    private bool _isAiming;

    private float Radius => _circleCollider.radius * transform.lossyScale.y;

    private void Awake()
    {
        _ballMovement = GetComponent<BallMovement>();
        _ballBounce = GetComponent<BallBounce>();
        _ballSticky = GetComponent<BallSticky>();
        _airThrows = GetComponent<BallAirThrows>();
        _line = GetComponent<LineRenderer>();
        _circleCollider = GetComponent<CircleCollider2D>();

        _pivot = new GameObject("SquashPivot").transform;
        _pivot.SetParent(transform, false);
        _visual.transform.SetParent(_pivot, false);
    }

    private void OnEnable()
    {
        _ballMovement.OnAim += HandleAim;
        _ballMovement.OnAimEnd += HandleAimEnd;
        _ballMovement.OnLaunched += HandleLaunch;
        _ballBounce.OnImpact += HandleImpact;
        _ballSticky.OnStuck += HandleStuck;
        BallHealth.OnBallDeath += HandleDeath;
        Hoop.OnHoopScored += HandleScore;
    }

    private void OnDisable()
    {
        _ballMovement.OnAim -= HandleAim;
        _ballMovement.OnAimEnd -= HandleAimEnd;
        _ballMovement.OnLaunched -= HandleLaunch;
        _ballBounce.OnImpact -= HandleImpact;
        _ballSticky.OnStuck -= HandleStuck;
        BallHealth.OnBallDeath -= HandleDeath;
        Hoop.OnHoopScored -= HandleScore;
    }

    private void LateUpdate()
    {
        _visual.color = _airThrows.CanThrow ? Color.white : _spentTint;
        UpdateSquash();
        UpdatePull();
    }

    private void UpdatePull()
    {
        Vector2 offset = Vector2.zero;

        if (_isAiming)
        {
            offset = -_axis * (_aimPull * _aimPower);

            if (_aimPower >= 1f)
                offset += Vector2.Perpendicular(_axis) * (Mathf.Sin(Time.time * _trembleSpeed) * _trembleAmount);
        }

        _pivot.position = transform.position + (Vector3)offset;
    }

    private void UpdateSquash()
    {
        float deltaTime = Mathf.Min(Time.deltaTime, 1f / 30f);
        _squashVelocity -= _squash * _springStrength * deltaTime;
        _squashVelocity *= Mathf.Exp(-_springDamping * deltaTime);
        _squash += _squashVelocity * deltaTime;

        float angle = Mathf.Atan2(_axis.y, _axis.x) * Mathf.Rad2Deg;
        _pivot.rotation = Quaternion.Euler(0f, 0f, angle);
        _pivot.localScale = new Vector3(1f + _squash, 1f - _squash * 0.75f, 1f);
        _visual.transform.localRotation = Quaternion.Euler(0f, 0f, transform.eulerAngles.z - angle);
    }

    private void Kick(Vector2 axis, float amount)
    {
        _axis = axis;
        _squash = amount;
        _squashVelocity = 0f;
    }

    private void HandleAim(Vector2 impulse)
    {
        _isAiming = true;
        _squash = 0f;
        _squashVelocity = 0f;
        _aimPower = Mathf.Clamp01(impulse.magnitude / _ballMovement.MaxImpulse);

        if (impulse.sqrMagnitude > 0.01f)
            _axis = impulse.normalized;

        Color color = Color.Lerp(_weakAimColor, _strongAimColor, _aimPower);
        _line.startColor = color;
        color.a = 0.1f;
        _line.endColor = color;
    }

    private void HandleAimEnd()
    {
        _isAiming = false;
    }

    private void HandleLaunch(Vector2 impulse)
    {
        float power = Mathf.Clamp01(impulse.magnitude / _ballMovement.MaxImpulse);
        Vector2 direction = impulse.normalized;

        Kick(direction, _throwStretch * power);
        PixelBurst.Spawn((Vector2)transform.position - direction * Radius, _dustColor,
            Mathf.RoundToInt(Mathf.Lerp(4f, 12f, power)), 4f, -direction, 90f);
        AudioManager.PlaySfx("Sling", Mathf.Lerp(0.5f, 1f, power), 0.08f);
    }

    private void HandleImpact(Vector2 point, Vector2 normal, float speed)
    {
        if (speed < _minImpactSpeed)
            return;

        float strength = Mathf.InverseLerp(_minImpactSpeed, _hardImpactSpeed, speed);

        Kick(normal, -_bounceSquash * Mathf.Lerp(0.3f, 1f, strength));
        PixelBurst.Spawn(point, _dustColor, Mathf.RoundToInt(Mathf.Lerp(3f, 10f, strength)), 3f, normal, 160f);
        AudioManager.PlaySfx("Contact", Mathf.Lerp(0.2f, 1f, strength), 0.1f);

        if (strength >= 1f)
            CameraShake.Shake(0.1f, 0.15f);
    }

    private void HandleStuck(Vector2 normal)
    {
        Kick(normal, -_bounceSquash);
        AudioManager.PlaySfx("Stick", 1f, 0.08f);
    }

    private void HandleDeath()
    {
        PixelBurst.Spawn(transform.position, _ballColor, 28, 9f, Vector2.up, 360f);
        PixelBurst.Spawn(transform.position, _dustColor, 10, 6f, Vector2.up, 360f);
        CameraShake.Shake(0.3f, 0.3f);
        AudioManager.PlaySfx("Dead");
    }

    private void HandleScore()
    {
        PixelBurst.Spawn(transform.position, _ballColor, 14, 7f, Vector2.up, 120f);
        PixelBurst.Spawn(transform.position, _dustColor, 14, 8f, Vector2.up, 120f);
        AudioManager.PlaySfx("Score");
    }
}
