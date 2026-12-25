using UnityEngine;

public class BreakableBlock : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Impacts at least this fast break the block.")]
    [SerializeField] private float _breakSpeed = 12f;
    [Tooltip("Share of its speed the ball keeps after breaking through.")]
    [SerializeField, Range(0f, 1f)] private float _speedKept = 0.6f;
    [SerializeField] private Color _debrisColor = new Color(0.63f, 0.33f, 0.13f, 1f);

    public float SpeedKept => _speedKept;

    public bool WouldBreak(float impactSpeed)
    {
        return impactSpeed >= _breakSpeed;
    }

    public bool TryBreak(float impactSpeed)
    {
        if (!WouldBreak(impactSpeed))
            return false;

        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
            PixelBurst.Spawn(transform.position, _debrisColor, 18, 7f, Vector2.up, 360f);
            CameraShake.Shake(0.15f, 0.2f);
            AudioManager.PlaySfx("Break", 1f, 0.08f);
        }

        return true;
    }
}
