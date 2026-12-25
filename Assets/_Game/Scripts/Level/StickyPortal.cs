using System;
using UnityEngine;

public class StickyPortal : MonoBehaviour
{
    public enum Mode
    {
        Enable,
        Disable,
        Toggle
    }

    public event Action<bool> OnPortalTriggered;

    [Header("Settings")]
    [SerializeField] private Mode _mode = Mode.Enable;

    private Collider2D _triggerCollider;
    private Collider2D _ballCollider;
    private BallSticky _ballSticky;
    private bool _isBallInside;

    private void Awake()
    {
        _triggerCollider = GetComponent<Collider2D>();
    }

    private void FixedUpdate()
    {
        if (!_isBallInside)
            return;

        if (_ballCollider == null || !_ballCollider.gameObject.activeInHierarchy || _ballSticky == null)
        {
            ResetBall();
            return;
        }

        if (_ballSticky.IsStuck)
            return;

        if (!_triggerCollider.IsTouching(_ballCollider) && !_triggerCollider.Distance(_ballCollider).isOverlapped)
            ResetBall();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") || _isBallInside)
            return;

        if (!collision.TryGetComponent(out BallSticky ballSticky))
            return;

        _isBallInside = true;
        _ballCollider = collision;
        _ballSticky = ballSticky;

        bool isSticky = _mode switch
        {
            Mode.Enable => true,
            Mode.Disable => false,
            Mode.Toggle => !ballSticky.IsSticky,
            _ => ballSticky.IsSticky
        };

        ballSticky.SetSticky(isSticky);
        AudioManager.PlaySfx("Portal", 1f, 0.05f);
        OnPortalTriggered?.Invoke(isSticky);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        if (_ballSticky != null && _ballSticky.IsStuck)
            return;

        if (collision.TryGetComponent(out BallSticky ballSticky) && ballSticky.IsStuck)
            return;

        ResetBall();
    }

    private void ResetBall()
    {
        _isBallInside = false;
        _ballCollider = null;
        _ballSticky = null;
    }
}
