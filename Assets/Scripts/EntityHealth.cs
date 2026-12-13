using System;
using UnityEngine;

public class EntityHealth : MonoBehaviour
{
    [SerializeField] float _maxHealth;
    [SerializeField] float _currentHealth;
    [SerializeField] float _healthRegen; // part of max health restored per second

    public Action OnDeath;                        // "I died" signal
    public Action<float, float> OnHealthChanged;  // sends current and max health (for UI later)

    void Awake()
    {
        _currentHealth = _maxHealth; // start with full health
    }

    void Start()
    {
        // call HandleHealthRegen every second
        InvokeRepeating(nameof(HandleHealthRegen), 1f, 1f);
    }

    public void LoseHealth(float healthLost)
    {
        _currentHealth -= healthLost;
        OnHealthChanged?.Invoke(Mathf.Clamp(_currentHealth, 0, _maxHealth), _maxHealth);

        if (_currentHealth <= 0)
        {
            Death();
        }
    }

    public void Death()
    {
        OnDeath?.Invoke(); // tell everyone who is listening
    }

    void HandleHealthRegen()
    {
        _currentHealth = Mathf.Clamp(_currentHealth + _maxHealth * _healthRegen, 0, _maxHealth);
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }
}