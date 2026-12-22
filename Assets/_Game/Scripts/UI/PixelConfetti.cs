using System;
using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;
using UnityEngine.UI;

public class PixelConfetti : MonoBehaviour
{
    private class Particle
    {
        public RectTransform Rect;
        public Image Image;
        public Sequence Sequence;
        public bool Active;
        public Action Done;
        public DOSetter<float> Spin;
    }

    [Header("Burst")]
    [SerializeField] private bool _playOnEnable = true;
    [SerializeField] private int _burstCount = 40;
    [SerializeField] private float _burstDelay = 0.1f;
    [Tooltip("Burst origin inside the rect, 0..1.")]
    [SerializeField] private Vector2 _origin = new Vector2(0.5f, 0.3f);
    [SerializeField] private float _spreadX = 90f;
    [SerializeField] private Vector2 _peakHeight = new Vector2(25f, 90f);
    [SerializeField] private Vector2 _fallExtra = new Vector2(40f, 110f);
    [SerializeField] private Vector2 _lifetime = new Vector2(1.4f, 2.4f);

    [Header("Drizzle")]
    [Tooltip("Particles per second from the top edge. 0 = off.")]
    [SerializeField] private float _drizzleRate;
    [SerializeField] private Vector2 _drizzleLifetime = new Vector2(2.5f, 4f);

    [Header("Look")]
    [SerializeField] private int _poolSize = 90;
    [SerializeField] private Vector2 _sizePixels = new Vector2(1f, 3f);
    [SerializeField] private float _pixelScale = 8f / 3f;
    [SerializeField] private Color[] _colors =
    {
        new Color32(0xDF, 0x71, 0x26, 0xFF),
        new Color32(0xA0, 0x55, 0x20, 0xFF),
        new Color32(0xFF, 0xF1, 0xD6, 0xFF),
        new Color32(0xE8, 0xE0, 0x30, 0xFF),
        new Color32(0x00, 0x94, 0xB5, 0xFF)
    };

    private RectTransform _rect;
    private Particle[] _particles;
    private Tween _delay;
    private float _drizzleAccumulator;

    private void OnEnable()
    {
        _rect = (RectTransform)transform;
        EnsurePool();
        _drizzleAccumulator = 0f;

        if (_playOnEnable && _burstCount > 0)
            _delay = DOVirtual.DelayedCall(_burstDelay, PlayBurst, true).SetLink(gameObject);
    }

    private void OnDisable()
    {
        _delay?.Kill();
        _delay = null;

        if (_particles == null)
            return;

        for (int i = 0; i < _particles.Length; i++)
        {
            _particles[i].Sequence?.Kill();
            _particles[i].Sequence = null;
            _particles[i].Active = false;
            _particles[i].Image.enabled = false;
        }
    }

    private void Update()
    {
        if (_drizzleRate <= 0f)
            return;

        _drizzleAccumulator += _drizzleRate * Time.unscaledDeltaTime;

        while (_drizzleAccumulator >= 1f)
        {
            _drizzleAccumulator -= 1f;
            SpawnDrizzle();
        }
    }

    private void PlayBurst()
    {
        Burst(_burstCount);
    }

    public void Burst(int count)
    {
        Burst(count, _origin);
    }

    public void Burst(int count, Vector2 normalizedOrigin)
    {
        if (!isActiveAndEnabled || _particles == null)
            return;

        Vector2 size = GetSize();
        Vector2 point = new Vector2((normalizedOrigin.x - 0.5f) * size.x, (normalizedOrigin.y - 0.5f) * size.y);

        for (int i = 0; i < count; i++)
        {
            Particle particle = GetFree();

            if (particle == null)
                return;

            Launch(particle, point);
        }
    }

    private void EnsurePool()
    {
        if (_particles != null)
            return;

        _particles = new Particle[Mathf.Max(0, _poolSize)];

        for (int i = 0; i < _particles.Length; i++)
        {
            GameObject go = new GameObject("Confetti", typeof(RectTransform), typeof(Image));
            go.layer = gameObject.layer;
            go.transform.SetParent(transform, false);

            Particle particle = new Particle();
            particle.Rect = (RectTransform)go.transform;
            particle.Rect.anchorMin = particle.Rect.anchorMax = new Vector2(0.5f, 0.5f);
            particle.Rect.pivot = new Vector2(0.5f, 0.5f);
            particle.Image = go.GetComponent<Image>();
            particle.Image.raycastTarget = false;
            particle.Image.enabled = false;
            particle.Done = () => Release(particle);
            particle.Spin = value => particle.Rect.localEulerAngles = new Vector3(0f, 0f, Mathf.Floor(value) * 90f);
            _particles[i] = particle;
        }
    }

    private Particle GetFree()
    {
        for (int i = 0; i < _particles.Length; i++)
        {
            if (!_particles[i].Active)
                return _particles[i];
        }

        return null;
    }

    private void Release(Particle particle)
    {
        particle.Active = false;
        particle.Image.enabled = false;
    }

    private Vector2 GetSize()
    {
        Rect area = _rect.rect;
        return new Vector2(area.width > 1f ? area.width : 640f, area.height > 1f ? area.height : 360f);
    }

    private void Prepare(Particle particle, Vector2 position)
    {
        float width = Mathf.Max(1, Mathf.RoundToInt(UnityEngine.Random.Range(_sizePixels.x, _sizePixels.y + 0.99f))) * _pixelScale;
        float length = UnityEngine.Random.value < 0.4f ? width * 2f : width;

        Color color = _colors != null && _colors.Length > 0
            ? _colors[UnityEngine.Random.Range(0, _colors.Length)]
            : Color.white;

        particle.Sequence?.Kill();
        particle.Active = true;
        particle.Image.enabled = true;
        particle.Image.color = color;
        particle.Rect.sizeDelta = new Vector2(width, length);
        particle.Rect.anchoredPosition = position;
        particle.Rect.localEulerAngles = Vector3.zero;
    }

    private void Launch(Particle particle, Vector2 origin)
    {
        Prepare(particle, origin);

        float duration = UnityEngine.Random.Range(_lifetime.x, _lifetime.y);
        float upTime = duration * 0.4f;
        float downTime = duration - upTime;
        float peak = UnityEngine.Random.Range(_peakHeight.x, _peakHeight.y) * _pixelScale;
        float fall = peak + UnityEngine.Random.Range(_fallExtra.x, _fallExtra.y) * _pixelScale;
        float dx = UnityEngine.Random.Range(-_spreadX, _spreadX) * _pixelScale;
        float turns = UnityEngine.Random.Range(4f, 10f) * (UnityEngine.Random.value < 0.5f ? -1f : 1f);

        Sequence sequence = DOTween.Sequence();
        sequence.Append(particle.Rect.DOAnchorPosY(origin.y + peak, upTime, true).SetEase(Ease.OutQuad));
        sequence.Append(particle.Rect.DOAnchorPosY(origin.y + peak - fall, downTime, true).SetEase(Ease.InQuad));
        sequence.Insert(0f, particle.Rect.DOAnchorPosX(origin.x + dx, duration, true).SetEase(Ease.OutSine));
        sequence.Insert(0f, DOTween.To(particle.Spin, 0f, turns, duration).SetEase(Ease.Linear));
        sequence.Insert(duration * 0.65f, particle.Image.DOFade(0f, duration * 0.35f));
        sequence.OnComplete(particle.Done.Invoke);
        sequence.SetUpdate(true).SetLink(gameObject);
        particle.Sequence = sequence;
    }

    private void SpawnDrizzle()
    {
        if (_particles == null)
            return;

        Particle particle = GetFree();

        if (particle == null)
            return;

        Vector2 size = GetSize();
        float x = Mathf.Round(UnityEngine.Random.Range(-size.x * 0.5f, size.x * 0.5f));
        float y = size.y * 0.5f + 8f;
        Prepare(particle, new Vector2(x, y));

        float duration = UnityEngine.Random.Range(_drizzleLifetime.x, _drizzleLifetime.y);
        float sway = UnityEngine.Random.Range(-20f, 20f) * _pixelScale;
        float turns = UnityEngine.Random.Range(3f, 7f) * (UnityEngine.Random.value < 0.5f ? -1f : 1f);

        Color color = particle.Image.color;
        color.a = 0.9f;
        particle.Image.color = color;

        Sequence sequence = DOTween.Sequence();
        sequence.Append(particle.Rect.DOAnchorPosY(-size.y * 0.5f - 16f, duration, true).SetEase(Ease.InSine));
        sequence.Insert(0f, particle.Rect.DOAnchorPosX(x + sway, duration, true).SetEase(Ease.InOutSine));
        sequence.Insert(0f, DOTween.To(particle.Spin, 0f, turns, duration).SetEase(Ease.Linear));
        sequence.OnComplete(particle.Done.Invoke);
        sequence.SetUpdate(true).SetLink(gameObject);
        particle.Sequence = sequence;
    }
}
