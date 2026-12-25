using System;
using UnityEngine;
using UnityEngine.Rendering;

public class ParallaxBackground : MonoBehaviour
{
    [Serializable]
    public struct Layer
    {
        public Transform Transform;
        [Tooltip("0 = stays with the camera, 1 = moves like the level.")]
        [Range(0f, 1f)] public float Scroll;
    }

    [Header("References")]
    [SerializeField] private Layer[] _layers;

    [Header("Settings")]
    [Tooltip("Width of one background tile in units; layers wrap after this distance.")]
    [SerializeField] private float _tileWidth = 32f;
    [SerializeField] private float _verticalScroll = 0.5f;
    [SerializeField] private float _maxVerticalShift = 1.5f;

    private Camera _camera;
    private float? _startHeight;

    private void Awake()
    {
        _camera = Camera.main;
    }

    private void OnEnable()
    {
        RenderPipelineManager.beginCameraRendering += Follow;
    }

    private void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= Follow;
    }

    private void Follow(ScriptableRenderContext context, Camera camera)
    {
        if (camera != _camera)
            return;

        Vector3 view = camera.transform.position;
        _startHeight ??= view.y;

        foreach (Layer layer in _layers)
        {
            float x = view.x - Mathf.Repeat(view.x * layer.Scroll, _tileWidth);
            float shift = Mathf.Clamp((view.y - _startHeight.Value) * layer.Scroll * _verticalScroll,
                -_maxVerticalShift, _maxVerticalShift);

            layer.Transform.position = new Vector3(x, view.y - shift, 0f);
        }
    }
}
