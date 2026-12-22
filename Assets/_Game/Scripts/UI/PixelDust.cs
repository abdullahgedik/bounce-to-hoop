using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PixelDust : MonoBehaviour
{
    private class Particle
    {
        public RectTransform Rect;
        public Image Image;
        public Sequence Sequence;
        public Action Respawn;
    }

    [Header("Settings")]
    [SerializeField] private int _count = 28;
    [SerializeField] private Vector2 _sizePixels = new Vector2(1f, 2f);
    [SerializeField] private Vector2 _riseDistance = new Vector2(60f, 140f);
    [SerializeField] private Vector2 _lifetime = new Vector2(7f, 13f);
    [SerializeField] private float _swayPixels = 6f;
    [Range(0f, 1f)]
    [SerializeField] private float _maxAlpha = 0.3f;
    [SerializeField] private float _pixelScale = 8f / 3f;

    [Header("Colors")]
    [SerializeField] private Color[] _colors =
    {
        new Color32(0xFF, 0xF1, 0xD6, 0xFF),
        new Color32(0xE8, 0xE0, 0x30, 0xFF),
        new Color32(0xDF, 0x71, 0x26, 0xFF),
        new Color32(0x00, 0x94, 0xB5, 0xFF)
    };

    private RectTransform _rect;
    private Particle[] _particles;

    private void OnEnable()
    {
        _rect = (RectTransform)transform;
        EnsurePool();

        for (int i = 0; i < _particles.Length; i++)
            Spawn(_particles[i], true);
    }

    private void OnDisable()
    {
        if (_particles == null)
            return;

        for (int i = 0; i < _particles.Length; i++)
        {
            _particles[i].Sequence?.Kill();
            _particles[i].Sequence = null;
            _particles[i].Image.enabled = false;
        }
    }

    private void EnsurePool()
    {
        if (_particles != null)
            return;

        _particles = new Particle[Mathf.Max(0, _count)];

        for (int i = 0; i < _particles.Length; i++)
        {
            GameObject go = new GameObject("Dust", typeof(RectTransform), typeof(Image));
            go.layer = gameObject.layer;
            go.transform.SetParent(transform, false);

            Particle particle = new Particle();
            particle.Rect = (RectTransform)go.transform;
            particle.Rect.anchorMin = particle.Rect.anchorMax = new Vector2(0.5f, 0.5f);
            particle.Rect.pivot = new Vector2(0.5f, 0.5f);
            particle.Image = go.GetComponent<Image>();
            particle.Image.raycastTarget = false;
            particle.Image.enabled = false;
            particle.Respawn = () => Spawn(particle, false);
            _particles[i] = particle;
        }
    }

    private void Spawn(Particle particle, bool scatter)
    {
        if (!isActiveAndEnabled)
            return;

        Rect area = _rect.rect;
        float width = area.width > 1f ? area.width : 640f;
        float height = area.height > 1f ? area.height : 360f;

        float x = Mathf.Round(UnityEngine.Random.Range(-width * 0.5f, width * 0.5f));
        float y = Mathf.Round(scatter
            ? UnityEngine.Random.Range(-height * 0.5f, height * 0.5f)
            : -height * 0.5f - 8f);

        float size = Mathf.Max(1, Mathf.RoundToInt(UnityEngine.Random.Range(_sizePixels.x, _sizePixels.y + 0.99f))) * _pixelScale;
        float rise = UnityEngine.Random.Range(_riseDistance.x, _riseDistance.y) * _pixelScale;
        float duration = UnityEngine.Random.Range(_lifetime.x, _lifetime.y);
        float sway = UnityEngine.Random.Range(-_swayPixels, _swayPixels) * _pixelScale;

        Color color = _colors != null && _colors.Length > 0
            ? _colors[UnityEngine.Random.Range(0, _colors.Length)]
            : Color.white;
        color.a = 0f;

        particle.Sequence?.Kill();
        particle.Image.enabled = true;
        particle.Image.color = color;
        particle.Rect.sizeDelta = new Vector2(size, size);
        particle.Rect.anchoredPosition = new Vector2(x, y);

        Sequence sequence = DOTween.Sequence();
        sequence.Append(particle.Image.DOFade(_maxAlpha, duration * 0.25f));
        sequence.AppendInterval(duration * 0.4f);
        sequence.Append(particle.Image.DOFade(0f, duration * 0.35f));
        sequence.Insert(0f, particle.Rect.DOAnchorPosY(y + rise, duration, true).SetEase(Ease.Linear));
        sequence.Insert(0f, particle.Rect.DOAnchorPosX(x + sway, duration * 0.5f, true)
            .SetEase(Ease.InOutSine).SetLoops(2, LoopType.Yoyo));
        sequence.OnComplete(particle.Respawn.Invoke);
        sequence.SetUpdate(true).SetLink(gameObject);
        particle.Sequence = sequence;
    }
}
