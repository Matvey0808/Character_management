using UnityEngine;
using UnityEngine.InputSystem;

public class jump : MonoBehaviour
{
    public float jumpForce = 5f;
    private Rigidbody _rb;
    private isGround _isGrounds;
    private Animator _anim;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _isGrounds = GetComponent<isGround>();
        _anim = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && _isGrounds.Grounds)
        {
            _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            _anim.SetTrigger("jump");
        }
    }
}
