using UnityEngine;
using UnityEngine.UI;

// Fades a pair of eyes in and out. Each pair gets its own offset.
public class EyesFade : MonoBehaviour
{
    [SerializeField] float _period = 7f;              // seconds for one full cycle
    [SerializeField, Range(0f, 1f)] float _offset;    // shift between pairs

    Image _image;

    void Awake()
    {
        _image = GetComponent<Image>();
    }

    void Update()
    {
        // unscaledTime keeps running while the menu pauses the game
        float phase = Mathf.Repeat(Time.unscaledTime / _period + _offset, 1f);
        float alpha = Mathf.Clamp01(Mathf.Sin(phase * 2f * Mathf.PI) * 1.3f + 0.45f);

        Color color = _image.color;
        color.a = Mathf.SmoothStep(0f, 1f, alpha);
        _image.color = color;
    }
}