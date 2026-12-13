using UnityEngine;

public class Player : MonoBehaviour
{
    EntityHealth _playerHealth;

    void OnEnable()
    {
        _playerHealth = GetComponent<EntityHealth>();
        _playerHealth.OnDeath += HandleDeath; // listen for death
    }

    void OnDisable()
    {
        _playerHealth.OnDeath -= HandleDeath;
    }

    public void HandleDeath()
    {
        GameManager.Instance.GameOver();
    }
}