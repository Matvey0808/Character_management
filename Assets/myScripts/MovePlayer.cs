using UnityEngine;
using UnityEngine.InputSystem;

public class MovePlayer : MonoBehaviour
{
    public float speed = 5f;
    public Rigidbody rb;
    private Vector2 _moveInput;
    public Transform playerBody;
    private Animator _anim;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        _anim = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        _moveInput = new Vector2(
            (Keyboard.current.wKey.isPressed ? -1 : 0) + (Keyboard.current.sKey.isPressed ? 1 : 0),
            (Keyboard.current.aKey.isPressed ? -1 : 0) + (Keyboard.current.dKey.isPressed ? 1 : 0)
        ).normalized;
    }

    private void FixedUpdate()
    {
        Vector3 move = playerBody.transform.forward * _moveInput.y + playerBody.transform.right * _moveInput.x;
        rb.linearVelocity = new Vector3(move.x * speed, rb.linearVelocity.y, move.z * speed);

        _anim.SetFloat("speed", _moveInput.magnitude);
    }
}