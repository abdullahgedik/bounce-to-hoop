using DG.Tweening;
using UnityEngine;

public class StaggerIn : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _startDelay = 0.2f;
    [SerializeField] private float _interval = 0.1f;
    [SerializeField] private float _duration = 0.3f;
    [Tooltip("Start offset in art pixels.")]
    [SerializeField] private Vector2 _slidePixels = new Vector2(0f, -10f);
    [SerializeField] private float _pixelScale = 8f / 3f;

    private RectTransform[] _children;
    private CanvasGroup[] _groups;
    private Vector2[] _rest;
    private Sequence _sequence;

    private void OnEnable()
    {
        int count = transform.childCount;
        _children = new RectTransform[count];
        _groups = new CanvasGroup[count];
        _rest = new Vector2[count];

        Vector2 offset = _slidePixels * _pixelScale;
        _sequence = DOTween.Sequence();

        for (int i = 0; i < count; i++)
        {
            RectTransform child = (RectTransform)transform.GetChild(i);
            CanvasGroup group = child.GetComponent<CanvasGroup>();

            if (group == null)
                group = child.gameObject.AddComponent<CanvasGroup>();

            _children[i] = child;
            _groups[i] = group;
            _rest[i] = child.anchoredPosition;

            group.alpha = 0f;
            child.anchoredPosition = _rest[i] + offset;

            float at = _startDelay + i * _interval;
            _sequence.Insert(at, group.DOFade(1f, _duration));
            _sequence.Insert(at, child.DOAnchorPos(_rest[i], _duration, true).SetEase(Ease.OutCubic));
        }

        _sequence.SetUpdate(true).SetLink(gameObject);
    }

    private void OnDisable()
    {
        _sequence?.Kill();
        _sequence = null;

        if (_children == null)
            return;

        for (int i = 0; i < _children.Length; i++)
        {
            if (_children[i] == null)
                continue;

            _children[i].anchoredPosition = _rest[i];
            _groups[i].alpha = 1f;
        }
    }
}
