using DG.Tweening;
using UnityEngine;

public class TitleBounceIn : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _startDelay;
    [SerializeField] private float _dropHeight = 300f;
    [SerializeField] private float _dropDuration = 0.45f;
    [Range(0f, 0.6f)]
    [SerializeField] private float _squash = 0.3f;
    [SerializeField] private float _squashDuration = 0.08f;
    [SerializeField] private float _hopPixels = 6f;
    [SerializeField] private float _hopDuration = 0.13f;
    [SerializeField] private float _recoverDuration = 0.2f;

    [Header("Idle")]
    [SerializeField] private bool _idleBob;
    [SerializeField] private float _bobPixels = 3f;
    [SerializeField] private float _bobDuration = 1.4f;

    [Header("Pixels")]
    [SerializeField] private float _pixelScale = 8f / 3f;

    private RectTransform _rect;
    private Vector2 _restPosition;
    private bool _cached;
    private Sequence _sequence;
    private Tween _bob;

    private void OnEnable()
    {
        if (_rect == null)
            _rect = (RectTransform)transform;

        if (!_cached)
        {
            _restPosition = _rect.anchoredPosition;
            _cached = true;
        }

        float rest = _restPosition.y;
        float hop = _hopPixels * _pixelScale;

        _rect.anchoredPosition = new Vector2(_restPosition.x, rest + _dropHeight);
        _rect.localScale = Vector3.one;

        Vector3 stretched = new Vector3(1f - _squash * 0.5f, 1f + _squash, 1f);
        Vector3 squashed = new Vector3(1f + _squash, 1f - _squash, 1f);
        Vector3 hopStretch = new Vector3(1f - _squash * 0.2f, 1f + _squash * 0.3f, 1f);
        Vector3 smallSquash = new Vector3(1f + _squash * 0.4f, 1f - _squash * 0.4f, 1f);

        _sequence = DOTween.Sequence();
        _sequence.AppendInterval(_startDelay);
        _sequence.Append(_rect.DOAnchorPosY(rest, _dropDuration, true).SetEase(Ease.InQuad));
        _sequence.Join(_rect.DOScale(stretched, _dropDuration).SetEase(Ease.InQuad));
        _sequence.Append(_rect.DOScale(squashed, _squashDuration).SetEase(Ease.OutQuad));
        _sequence.Append(_rect.DOAnchorPosY(rest + hop, _hopDuration, true).SetEase(Ease.OutQuad));
        _sequence.Join(_rect.DOScale(hopStretch, _hopDuration).SetEase(Ease.OutQuad));
        _sequence.Append(_rect.DOAnchorPosY(rest, _hopDuration, true).SetEase(Ease.InQuad));
        _sequence.Append(_rect.DOScale(smallSquash, _squashDuration).SetEase(Ease.OutQuad));
        _sequence.Append(_rect.DOScale(1f, _recoverDuration).SetEase(Ease.OutBack));
        _sequence.OnComplete(StartBob);
        _sequence.SetUpdate(true).SetLink(gameObject);
    }

    private void OnDisable()
    {
        _sequence?.Kill();
        _bob?.Kill();
        _sequence = null;
        _bob = null;

        if (_cached)
        {
            _rect.anchoredPosition = _restPosition;
            _rect.localScale = Vector3.one;
        }
    }

    private void StartBob()
    {
        if (!_idleBob)
            return;

        float target = _restPosition.y + _bobPixels * _pixelScale;
        _bob = _rect.DOAnchorPosY(target, _bobDuration * 0.5f, true)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(gameObject);
    }
}
