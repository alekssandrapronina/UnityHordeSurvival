using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] AudioClip _deathSound;
    EntityHealth _entityHealth;
    NavMeshAgent _agent;  // the "navigator"
    GameObject _target;   // who to chase
    SpriteRenderer _sprite; // the enemy picture

    void Awake()
    {
        _entityHealth = GetComponent<EntityHealth>(); // find health on the same object
        _sprite = GetComponentInChildren<SpriteRenderer>();

        _agent = GetComponent<NavMeshAgent>();
        _agent.updateRotation = false; // 2D game: the agent must not rotate the rat
    }

    void Start()
    {
        _target = GameObject.FindGameObjectWithTag("Player");
        _entityHealth.OnDeath += DestroyEnemy; // start listening for death
    }

    void Update()
    {
        _agent.SetDestination(_target.transform.position); // run to the player

        // look left when the player is on the left
        _sprite.flipX = _target.transform.position.x < transform.position.x;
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