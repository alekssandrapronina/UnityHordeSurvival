using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Menu intro: the door opens and the witch walks down the stairs.
public class WitchIntro : MonoBehaviour
{
    [SerializeField] Image _door;
    [SerializeField] Sprite _doorClosed;
    [SerializeField] Sprite _doorOpen;
    [SerializeField] Sprite _doorAjar;
    [SerializeField] Image _light;
    [SerializeField] Image _witch;
    [SerializeField] Image _staff;
    [SerializeField] Sprite[] _walkFrames;
    [SerializeField] Sprite[] _idleFrames;
    [SerializeField] float _stepTime = 0.35f;   // seconds for one stair

    // stair points, relative to the witch's final place
    static readonly Vector2[] Path =
    {
        new Vector2(-424, 384), new Vector2(-368, 384), new Vector2(-296, 320),
        new Vector2(-240, 256), new Vector2(-192, 192), new Vector2(-144, 128),
        new Vector2(-96, 64),   new Vector2(0, 0)
    };

    static bool _alreadyPlayed;   // play the intro only once per launch

    Vector2 _witchHome;
    Vector2 _staffHome;
    bool _walking;

    void Start()
    {
        _witchHome = _witch.rectTransform.anchoredPosition;
        _staffHome = _staff.rectTransform.anchoredPosition;

        if (_alreadyPlayed) return;
        _alreadyPlayed = true;
        StartCoroutine(PlayIntro());
    }

    void Update()
    {
        Sprite[] frames = _walking ? _walkFrames : _idleFrames;
        float framesPerSecond = _walking ? 8f : 3f;
        int index = (int)(Time.unscaledTime * framesPerSecond) % frames.Length;
        _witch.sprite = frames[index];
    }

    IEnumerator PlayIntro()
    {
        // starting state: closed door, no light, no witch
        _door.sprite = _doorClosed;
        SetAlpha(_light, 0f);
        SetAlpha(_witch, 0f);
        SetAlpha(_staff, 0f);
        MoveTo(Path[0]);

        // the door opens in two quick stages
        yield return new WaitForSecondsRealtime(0.5f);
        _door.sprite = _doorAjar;
        yield return new WaitForSecondsRealtime(0.15f);
        _door.sprite = _doorOpen;

        // she starts walking at once and fades in on the way
        _walking = true;
        float appear = 0f;
        for (int i = 1; i < Path.Length; i++)
        {
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / _stepTime)
            {
                appear = Mathf.Clamp01(appear + Time.unscaledDeltaTime / 0.7f);
                SetAlpha(_light, appear);
                SetAlpha(_witch, appear);
                SetAlpha(_staff, appear);

                Vector2 point = Vector2.Lerp(Path[i - 1], Path[i], t);
                point.y += Mathf.Sin(t * Mathf.PI) * 16f;   // small hop on each stair
                MoveTo(point);
                yield return null;
            }
        }
        MoveTo(Vector2.zero);
        _walking = false;
        _door.sprite = _doorAjar;
    }

    void MoveTo(Vector2 offset)
    {
        _witch.rectTransform.anchoredPosition = _witchHome + offset;
        _staff.rectTransform.anchoredPosition = _staffHome + offset;
    }

    void SetAlpha(Image image, float alpha)
    {
        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }
}