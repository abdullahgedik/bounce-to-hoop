using UnityEngine;

public class Portal : MonoBehaviour
{
    [Header("Connect Other Portal")]
    [SerializeField] private Transform _destination;
    [SerializeField] private Color _burstColor = new Color(0f, 0.58f, 0.71f, 1f);

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        if (Vector2.Distance(collision.transform.position, transform.position) > 0.75f)
            Teleport(collision);
    }

    private void Teleport(Collider2D ball)
    {
        PixelBurst.Spawn(ball.transform.position, _burstColor, 10, 4f, Vector2.up, 360f);

        ball.attachedRigidbody.position = _destination.position;
        ball.transform.position = _destination.position;

        if (ball.TryGetComponent(out TrailRenderer trail))
            trail.Clear();

        PixelBurst.Spawn(_destination.position, _burstColor, 10, 4f, Vector2.up, 360f);
        AudioManager.PlaySfx("Portal", 1f, 0.05f);
    }
}
