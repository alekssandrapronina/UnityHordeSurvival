using UnityEngine;
using UnityEngine.EventSystems;

public class HoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    [SerializeField] private float _hoverScaleIncrease = 1.1f;
    [SerializeField] private float _clickScaleIncrease = 1.3f;
    [SerializeField] private float _tweenEffectDuration = 0.1f;
    [SerializeField] private AudioClip _hoverSound;
    [SerializeField] private AudioClip _clickSound;

    private Vector3 _originalScale;

    private void Awake()
    {
        _originalScale = transform.localScale; // remember the normal size
    }

    // Mouse is over the button
    public void OnPointerEnter(PointerEventData eventData)
    {
        TweenTo(_originalScale * _hoverScaleIncrease);
        PlaySound(_hoverSound);
    }

    // Mouse left the button
    public void OnPointerExit(PointerEventData eventData)
    {
        TweenTo(_originalScale);
    }

    // Button is pressed
    public void OnPointerDown(PointerEventData eventData)
    {
        TweenTo(_originalScale * _clickScaleIncrease);
        PlaySound(_clickSound);
    }

    private void TweenTo(Vector3 targetScale)
    {
        LeanTween.cancel(gameObject); // stop the previous animation
        LeanTween.scale(gameObject, targetScale, _tweenEffectDuration)
                 .setIgnoreTimeScale(true); // works even when the game is paused
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            AudioManager.Instance.PlayAudio(clip, SoundType.SFX, 1f, false); // uses the SFX volume slider
        }
    }
}