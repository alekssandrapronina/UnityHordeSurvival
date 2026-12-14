using UnityEngine;
using UnityEngine.UI;

public class CandleFlicker : MonoBehaviour
{
    [SerializeField] private Sprite[] _frames;        // flame animation frames
    [SerializeField] private float _frameTime = 0.15f;

    private Image _image;
    private float _timer;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void Update()
    {
        _timer -= Time.unscaledDeltaTime; // works even when the game is paused

        if (_timer <= 0f && _frames.Length > 0)
        {
            _image.sprite = _frames[Random.Range(0, _frames.Length)];
            _timer = _frameTime * Random.Range(0.7f, 1.3f); // uneven rhythm, like real fire
        }
    }
}