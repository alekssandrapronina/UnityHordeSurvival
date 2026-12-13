using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStaffController : MonoBehaviour
{
    InputAction _attack;

    [SerializeField] float _fireRate = 4f; // shots per second
    float _nextFireTime;                   // earliest time for the next shot

    void Awake()
    {
        _attack = InputSystem.actions.FindAction("Attack");
    }

    void Update()
    {
        // Do nothing while the game is paused
        if (Time.timeScale == 0f)
            return;

        RotateStaff();

        // Cooldown timer: shoot only when enough time has passed
        if (_attack.IsPressed() && Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + 1f / _fireRate;
            Shoot();
        }
    }

    // Turns the staff towards the mouse cursor
    void RotateStaff()
    {
        // Screen position of the mouse -> position in the game world
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        // Direction from the staff to the cursor
        Vector2 lookDirection = (mousePosition - (Vector2)transform.position).normalized;

        // Direction -> angle in degrees
        float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    void Shoot()
    {
        Debug.Log("BANG!"); // real projectiles come in Part 2
    }
}