using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    TMP_Text _timerText;

    void Awake()
    {
        _timerText = GetComponent<TMP_Text>(); // the text on this object
    }

    void Update()
    {
        float time = Time.timeSinceLevelLoad;     // seconds since the level started
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        _timerText.text = $"{minutes:00}:{seconds:00}";
    }
}