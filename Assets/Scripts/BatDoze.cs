using UnityEngine;
using UnityEngine.UI;

// A bat sleeps on the title and flaps its wings from time to time.
public class BatDoze : MonoBehaviour
{
    [SerializeField] Sprite _restFrame;
    [SerializeField] Sprite _flapFrameA;
    [SerializeField] Sprite _flapFrameB;
    [SerializeField] float _period = 5f;      // seconds between flaps
    [SerializeField] float _flapTime = 0.6f;  // how long the flapping lasts
    [SerializeField] float _delay;            // shift, so bats do not flap together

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
        bool flapping = Mathf.Repeat(time, _period) < _flapTime;

        if (flapping)
            _image.sprite = Mathf.Repeat(time, 0.2f) < 0.1f ? _flapFrameA : _flapFrameB;
        else
            _image.sprite = _restFrame;

        // slow "breathing" up and down
        float bob = Mathf.Sin(time * 3f) * 4f;
        _rect.anchoredPosition = _startPosition + Vector2.up * bob;
    }
}