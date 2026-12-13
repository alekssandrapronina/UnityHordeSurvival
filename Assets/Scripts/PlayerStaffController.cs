using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStaffController : MonoBehaviour
{
    InputAction _attack;

    [SerializeField] Projectile _projectile;  // projectile prefab
    [SerializeField] AudioClip _shootSound;
    [SerializeField] Transform _tip;          // where projectiles appear
    [SerializeField] float _fireRate = 4f;    // shots per second
    [SerializeField] float _spreadFireRate = 1f; // second attack is slower
    [SerializeField] float _spreadAngle = 15f;   // degrees between projectiles
    float _nextFireTime;
    float _nextSpreadTime;
    Vector2 _lookDirection;

    void Awake()
    {
        _attack = InputSystem.actions.FindAction("Attack");
    }

    void Update()
    {
        // Do nothing while the game is paused
        if (Time.timeScale == 0f)
            return;

        SetLookDirection();
        RotateStaff();

        // Left button: single shot
        if (_attack.IsPressed() && Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + 1f / _fireRate;
            Shoot();
        }

        // Right button: spread shot (Assignment 4)
        if (Mouse.current.rightButton.isPressed && Time.time >= _nextSpreadTime)
        {
            _nextSpreadTime = Time.time + 1f / _spreadFireRate;
            ShootSpread();
        }
    }

    // Direction from the staff to the mouse cursor
    void SetLookDirection()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        _lookDirection = (mousePosition - (Vector2)transform.position).normalized;
    }

    void RotateStaff()
    {
        float angle = Mathf.Atan2(_lookDirection.y, _lookDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    void Shoot()
    {
        PlayShootSound();
        SpawnProjectile(_lookDirection);
    }

    // Three projectiles: left, middle and right
    void ShootSpread()
    {
        PlayShootSound();
        SpawnProjectile(Quaternion.Euler(0f, 0f, _spreadAngle) * _lookDirection);
        SpawnProjectile(_lookDirection);
        SpawnProjectile(Quaternion.Euler(0f, 0f, -_spreadAngle) * _lookDirection);
    }

    void SpawnProjectile(Vector2 direction)
    {
        Projectile newProjectile = Instantiate(_projectile, _tip.position, Quaternion.identity);
        newProjectile.InitializeProjectile(direction);
    }

    void PlayShootSound()
    {
        AudioManager.Instance.PlayAudio(_shootSound, SoundType.SFX, 0.4f, false);
    }
}