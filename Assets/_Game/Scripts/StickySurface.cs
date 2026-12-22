using UnityEngine;

public class StickySurface : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryStick(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryStick(collision);
    }

    private void TryStick(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        if (collision.gameObject.TryGetComponent(out BallSticky ballSticky))
            ballSticky.TryStick(collision);
    }
}
