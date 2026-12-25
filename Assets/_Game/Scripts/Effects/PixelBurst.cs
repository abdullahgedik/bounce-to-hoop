using UnityEngine;

public class PixelBurst : MonoBehaviour
{
    private const float Lifetime = 0.45f;
    private const float Gravity = 14f;
    private const int SortingOrder = 6;

    private static Sprite _sprite;

    private SpriteRenderer[] _pixels;
    private Vector2[] _velocities;
    private Color _color;
    private float _age;

    public static void Spawn(Vector2 position, Color color, int count, float speed, Vector2 direction, float spread)
    {
        if (_sprite == null)
        {
            Texture2D texture = Texture2D.whiteTexture;
            _sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), texture.width * 16f);
        }

        var burst = new GameObject("Burst").AddComponent<PixelBurst>();
        burst.transform.position = position;
        burst.Build(color, count, speed, direction, spread);
    }

    private void Build(Color color, int count, float speed, Vector2 direction, float spread)
    {
        _color = color;
        _pixels = new SpriteRenderer[count];
        _velocities = new Vector2[count];

        for (int i = 0; i < count; i++)
        {
            var pixel = new GameObject("Pixel").AddComponent<SpriteRenderer>();
            pixel.transform.SetParent(transform, false);
            pixel.transform.localScale = Vector3.one * Random.Range(1, 3);
            pixel.sprite = _sprite;
            pixel.color = color;
            pixel.sortingOrder = SortingOrder;

            float angle = Random.Range(-spread * 0.5f, spread * 0.5f);
            _velocities[i] = Quaternion.Euler(0f, 0f, angle) * direction.normalized * (speed * Random.Range(0.4f, 1f));
            _pixels[i] = pixel;
        }
    }

    private void Update()
    {
        _age += Time.deltaTime;

        if (_age >= Lifetime)
        {
            Destroy(gameObject);
            return;
        }

        Color color = _color;
        color.a *= 1f - _age / Lifetime;

        for (int i = 0; i < _pixels.Length; i++)
        {
            _velocities[i] += Vector2.down * (Gravity * Time.deltaTime);
            _pixels[i].transform.position += (Vector3)(_velocities[i] * Time.deltaTime);
            _pixels[i].color = color;
        }
    }
}
