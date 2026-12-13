using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] float _travelSpeed = 10f;
    [SerializeField] float _damage = 1f;      // used later for enemies
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] ParticleSystem _hitParticles;

    // Called by the staff right after the projectile is created
    public void InitializeProjectile(Vector2 direction)
    {
        Launch(direction);
    }

    // Runs when the trigger collider touches another collider
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Terrain"))
        {
            DestroyProjectile();
        }
    }

    // Velocity is set once, the projectile keeps flying
    void Launch(Vector2 direction)
    {
        _rb.linearVelocity = direction.normalized * _travelSpeed;
    }

    void DestroyProjectile()
    {
        // Explosion effect (we will add the prefab later)
        if (_hitParticles != null)
        {
            ParticleSystem hitParticles = Instantiate(_hitParticles, transform.position, Quaternion.identity);
            Destroy(hitParticles.gameObject, 1f);
        }
        Destroy(gameObject);
    }
}