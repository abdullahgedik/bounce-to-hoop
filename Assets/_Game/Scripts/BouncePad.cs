using DG.Tweening;
using UnityEngine;

public class BouncePad : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _visual;

    [Header("Settings")]
    [SerializeField] private float _launchSpeed = 17f;

    public bool IsTopContact(Vector2 contactNormal)
    {
        return Vector2.Dot(contactNormal, transform.up) > 0.7f;
    }

    public void Launch(Rigidbody2D ball)
    {
        Vector2 up = transform.up;
        Vector2 velocity = ball.linearVelocity;
        ball.linearVelocity = velocity + up * (_launchSpeed - Vector2.Dot(velocity, up));

        _visual.DOKill(true);
        _visual.DOPunchScale(new Vector3(-0.15f, 0.8f, 0f), 0.25f).SetLink(_visual.gameObject);
        AudioManager.PlaySfx("Boing", 1f, 0.05f);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawRay(transform.position, transform.up * 1.5f);
    }
}
