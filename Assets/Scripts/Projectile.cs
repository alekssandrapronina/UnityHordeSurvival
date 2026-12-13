using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] float _travelSpeed = 10f;
    [SerializeField] float _damage = 1f;
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] ParticleSystem _hitParticles;
    [SerializeField] AudioClip _enemyHitSound;

    public void InitializeProjectile(Vector2 direction)
    {
        Launch(direction);
    }

    void Launch(Vector2 direction)
    {
        _rb.linearVelocity = direction.normalized * _travelSpeed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // hit an enemy: hurt it, then disappear
        if (collision.gameObject.CompareTag("Enemy"))
        {
            DealDamage(collision.gameObject);
            DestroyProjectile();
        }

        // hit a wall: just disappear
        if (collision.gameObject.CompareTag("Terrain"))
        {
            DestroyProjectile();
        }
    }

    void DealDamage(GameObject target)
    {
        // only objects with health can be damaged
        if (target.TryGetComponent(out EntityHealth entityHealth))
        {
            entityHealth.LoseHealth(_damage);
            AudioManager.Instance.PlayAudio(_enemyHitSound, SoundType.SFX, 1.0f, false);
        }
    }

    void DestroyProjectile()
    {
        if (_hitParticles != null)
        {
            ParticleSystem hitParticles = Instantiate(_hitParticles, transform.position, Quaternion.identity);
            Destroy(hitParticles.gameObject, 1f);
        }

        Destroy(gameObject);
    }
}