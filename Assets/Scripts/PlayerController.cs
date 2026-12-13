using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _characterBody;
   private Rigidbody2D _rb;
   private InputAction _moveAction;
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
}
}
