using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("References")]
    [SerializeField] private Button _button;

    [Header("Settings")]
    [SerializeField] private Vector2 _hoverScale = new Vector2(1.06f, 1.06f);
    [SerializeField] private Vector2 _pressScale = new Vector2(1.05f, 0.9f);
    [SerializeField] private float _duration = 0.12f;

    private RectTransform _rect;
    private Tween _tween;
    private bool _hovered;

    private void Reset()
    {
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        if (_button == null)
            _button = GetComponent<Button>();

        _rect = (RectTransform)transform;
        _rect.localScale = Vector3.one;
        _hovered = false;
    }

    private void OnDisable()
    {
        _tween?.Kill();
        _tween = null;

        if (_rect != null)
            _rect.localScale = Vector3.one;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _hovered = true;

        if (CanReact)
            ScaleTo(ToScale(_hoverScale), Ease.OutBack);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _hovered = false;
        ScaleTo(Vector3.one, Ease.OutQuad);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!CanReact)
            return;

        ScaleTo(ToScale(_pressScale), Ease.OutQuad);
        AudioManager.PlaySfx("Click");
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!CanReact)
            return;

        ScaleTo(_hovered ? ToScale(_hoverScale) : Vector3.one, Ease.OutBack);
    }

    private bool CanReact => _button == null || _button.interactable;

    private static Vector3 ToScale(Vector2 scale)
    {
        return new Vector3(scale.x, scale.y, 1f);
    }

    private void ScaleTo(Vector3 target, Ease ease)
    {
        if (_rect == null)
            return;

        _tween?.Kill();
        _tween = _rect.DOScale(target, _duration).SetEase(ease).SetUpdate(true).SetLink(gameObject);
    }
}
