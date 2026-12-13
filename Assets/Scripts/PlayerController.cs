using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _characterBody;
    [SerializeField] private AudioClip _footstep; // NEW: footstep sound

    private Rigidbody2D _rb;
    private InputAction _moveAction;
    private float _nextFootstepAudio; // NEW: earliest time for the next step
    public float movementSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _moveAction = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {
        HandlePlayerMovement();
    }

    private void HandlePlayerMovement()
    {
        Vector2 movement = _moveAction.ReadValue<Vector2>();
        bool characterIsWalking = movement.magnitude > 0;
        _animator.SetBool("isWalking", characterIsWalking);
        _rb.linearVelocity = movement * movementSpeed;
        if (movement.x != 0)
        {
            _characterBody.flipX = movement.x < 0;
        }

        // NEW: play footsteps while walking
        if (characterIsWalking)
        {
            HandleWalkingSounds();
        }
    }

    // NEW: two steps per walking animation loop
    private void HandleWalkingSounds()
    {
        if (Time.time < _nextFootstepAudio) return;

        AudioManager.Instance.PlayAudio(_footstep, SoundType.SFX, 0.5f, false);

        float animationLength = _animator.GetCurrentAnimatorStateInfo(0).length;
        _nextFootstepAudio = Time.time + animationLength / 2f;
    }
}