using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMPScript : NetworkBehaviour
{
    private Rigidbody2D _rb;

    [SerializeField] private InputActionReference moveAction;

    [SerializeField] private float moveSpeed = 4;

    private Vector2 movement;
    
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        _rb.linearVelocity = movement * moveSpeed;
    }

    void Update()
    {
        if (!IsOwner) return;
        Move();
    }

    void Move()
    {
        movement = moveAction.action.ReadValue<Vector2>().normalized * moveSpeed;
        
        
    }


}
