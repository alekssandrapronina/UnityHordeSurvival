using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] Image _hpBarFill;
    [SerializeField] EntityHealth _playerHealth;

    void OnEnable()
    {
        _playerHealth.OnHealthChanged += OnHealthChanged; // start listening
    }

    void OnDisable()
    {
        _playerHealth.OnHealthChanged -= OnHealthChanged; // stop listening
    }

    public void OnHealthChanged(float currentHealth, float maxHealth)
    {
        _hpBarFill.fillAmount = currentHealth / maxHealth; // 1 = full, 0 = empty
    }
}