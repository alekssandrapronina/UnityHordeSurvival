using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] AudioClip _deathSound;
    EntityHealth _entityHealth;

    void Awake()
    {
        _entityHealth = GetComponent<EntityHealth>(); // find health on the same object
    }

    void Start()
    {
        _entityHealth.OnDeath += DestroyEnemy; // start listening for death
    }

    void OnDisable()
    {
        _entityHealth.OnDeath -= DestroyEnemy; // stop listening
    }

    public void DestroyEnemy()
    {
        AudioManager.Instance.PlayAudio(_deathSound, SoundType.SFX, 1.0f, false);
        Destroy(gameObject);
    }
}