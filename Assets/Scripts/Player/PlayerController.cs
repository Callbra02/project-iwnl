using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D _rb;
    [SerializeField] private InputActionReference _moveAction;

    [SerializeField] private float moveSpeed = 100;


    private Vector3 _movement;
    private Vector2 _input;
    
    void Start()
    {
        _rb  = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        _input = _moveAction.action.ReadValue<Vector2>().normalized;
    }

    void FixedUpdate()
    {
        _movement = _input * moveSpeed;
        _rb.linearVelocity = _movement * Time.fixedDeltaTime;
    }
}
