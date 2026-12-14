using UnityEngine;
using UnityEngine.UI;

// A rat wiggles between two frames and hops from time to time.
public class RatHop : MonoBehaviour
{
    [SerializeField] Sprite _frameA;
    [SerializeField] Sprite _frameB;
    [SerializeField] float _period = 7f;       // seconds between hops
    [SerializeField] float _delay;             // shift, so rats do not hop together
    [SerializeField] float _hopHeight = 24f;
    [SerializeField] float _hopTime = 0.4f;

    Image _image;
    RectTransform _rect;
    Vector2 _startPosition;

    void Awake()
    {
        _image = GetComponent<Image>();
        _rect = GetComponent<RectTransform>();
        _startPosition = _rect.anchoredPosition;
    }

    void Update()
    {
        float time = Time.unscaledTime + _delay;

        // change the picture four times per second
        _image.sprite = Mathf.Repeat(time, 0.5f) < 0.25f ? _frameA : _frameB;

        // hop only during the first part of each period
        float t = Mathf.Repeat(time, _period) / _hopTime;
        float height = t < 1f ? Mathf.Sin(t * Mathf.PI) * _hopHeight : 0f;
        _rect.anchoredPosition = _startPosition + Vector2.up * height;
    }
}