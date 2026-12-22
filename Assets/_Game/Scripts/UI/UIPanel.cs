using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(CanvasGroup))]
public class UIPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [Tooltip("Scaled by the pop animation. Uses this object if empty.")]
    [SerializeField] private RectTransform _content;

    [Header("Settings")]
    [SerializeField] private float _duration = 0.2f;
    [SerializeField] private float _hiddenScale = 0.9f;

    private Tween _tween;

    public bool IsVisible { get; private set; }

    private void Reset()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    private void EnsureReferences()
    {
        if (_canvasGroup == null)
            _canvasGroup = GetComponent<CanvasGroup>();

        if (_content == null)
            _content = transform as RectTransform;
    }

    public void Show(bool instant = false)
    {
        EnsureReferences();
        _tween?.Kill();
        bool wasActive = gameObject.activeSelf;
        IsVisible = true;
        gameObject.SetActive(true);

        _canvasGroup.interactable = true;
        _canvasGroup.blocksRaycasts = true;

        if (instant || _duration <= 0f)
        {
            _canvasGroup.alpha = 1f;
            _content.localScale = Vector3.one;
            return;
        }

        if (!wasActive)
        {
            _canvasGroup.alpha = 0f;
            _content.localScale = Vector3.one * _hiddenScale;
        }

        Sequence sequence = DOTween.Sequence();
        sequence.Append(_canvasGroup.DOFade(1f, _duration));
        sequence.Join(_content.DOScale(1f, _duration).SetEase(Ease.OutBack));
        sequence.SetUpdate(true).SetLink(gameObject);
        _tween = sequence;
    }

    public void Hide(bool instant = false)
    {
        EnsureReferences();
        _tween?.Kill();
        IsVisible = false;

        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;

        if (instant || _duration <= 0f || !gameObject.activeInHierarchy)
        {
            _canvasGroup.alpha = 0f;
            gameObject.SetActive(false);
            return;
        }

        Sequence sequence = DOTween.Sequence();
        sequence.Append(_canvasGroup.DOFade(0f, _duration));
        sequence.Join(_content.DOScale(_hiddenScale, _duration));
        sequence.OnComplete(() => gameObject.SetActive(false));
        sequence.SetUpdate(true).SetLink(gameObject);
        _tween = sequence;
    }
}
