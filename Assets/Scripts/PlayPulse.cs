using UnityEngine;
using UnityEngine.EventSystems;

// The Play button gently "breathes" to draw attention.
public class PlayPulse : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] float _amount = 0.05f;   // how much bigger (0.05 = 5%)
    [SerializeField] float _speed = 3f;       // how fast it breathes

    Vector3 _originalScale;
    bool _hovered;

    void Awake()
    {
        _originalScale = transform.localScale;
    }

    void Update()
    {
        if (_hovered) return;   // let HoverEffect do its job

        float wave = (Mathf.Sin(Time.unscaledTime * _speed) + 1f) / 2f;   // 0..1
        transform.localScale = _originalScale * (1f + wave * _amount);
    }

    public void OnPointerEnter(PointerEventData eventData) { _hovered = true; }
    public void OnPointerExit(PointerEventData eventData)  { _hovered = false; }
}