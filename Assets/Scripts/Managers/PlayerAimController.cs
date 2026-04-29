using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAimController : MonoBehaviour
{
    public Camera cam;
    public GameObject testObject;

    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private GameObject projectilePrefab;

    private bool _isAttacking = false;
    private float _attackTimer = 0.0f;
    private float _attackTimerMax = 0.75f;

    private Vector3 _mousePosition;

    private void Update()
    {
        HandleInput();
        UpdateDirectionIndicator();
        HandleAttack();


    }

    private Vector3 GetMouseDirection()
    {
        return _mousePosition - transform.position;
    }

    private void UpdateDirectionIndicator()
    {
        Vector3 dir = GetMouseDirection();
        //float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        //testObject.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        testObject.transform.up = dir;
        //testObject.transform.position = _mousePosition;

    }
    
    private void HandleInput()
    {
        _mousePosition = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        _mousePosition.z = testObject.transform.position.z;
        
        if (attackAction.action.WasPressedThisFrame() && !_isAttacking)
        {
            Attack();
            _isAttacking = true;
        }
    }

    private void HandleAttack()
    {
        if (!_isAttacking)
            return;

        if (_attackTimer < _attackTimerMax)
        {
            _attackTimer += Time.deltaTime;
        }
        else
        {
            _attackTimer = 0.0f;
            _isAttacking = false;
        }
    }

    private void Attack()
    {
        GameObject projectile = Instantiate(projectilePrefab, transform.position, transform.rotation);
        projectile.transform.up = GetMouseDirection();
        
    }
}
