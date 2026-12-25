using UnityEngine;
using UnityEngine.Rendering;

public class CameraShake : MonoBehaviour
{
    private const float PixelsPerUnit = 32f;

    private static CameraShake _instance;

    private Camera _camera;
    private Vector3 _offset;
    private float _strength;
    private float _duration;
    private float _timeLeft;

    public static void Shake(float strength, float duration)
    {
        if (_instance == null)
        {
            Camera camera = Camera.main;
            if (camera == null)
                return;

            _instance = camera.gameObject.AddComponent<CameraShake>();
        }

        _instance.Begin(strength, duration);
    }

    private void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    private void OnEnable()
    {
        RenderPipelineManager.beginCameraRendering += Apply;
        RenderPipelineManager.endCameraRendering += Restore;
    }

    private void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= Apply;
        RenderPipelineManager.endCameraRendering -= Restore;
    }

    private void Begin(float strength, float duration)
    {
        if (_timeLeft > 0f && strength < _strength)
            return;

        _strength = strength;
        _duration = duration;
        _timeLeft = duration;
    }

    private void Update()
    {
        _timeLeft = Mathf.Max(0f, _timeLeft - Time.deltaTime);
    }

    private void Apply(ScriptableRenderContext context, Camera camera)
    {
        if (camera != _camera || _timeLeft <= 0f || Time.timeScale == 0f)
            return;

        Vector2 random = Random.insideUnitCircle * (_strength * _timeLeft / _duration);
        _offset = new Vector3(Snap(random.x), Snap(random.y), 0f);
        transform.position += _offset;
    }

    private void Restore(ScriptableRenderContext context, Camera camera)
    {
        if (camera != _camera)
            return;

        transform.position -= _offset;
        _offset = Vector3.zero;
    }

    private static float Snap(float value)
    {
        return Mathf.Round(value * PixelsPerUnit) / PixelsPerUnit;
    }
}
