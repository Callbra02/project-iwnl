using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    Rigidbody2D _rb;
    [SerializeField] private float _speed = 70.0f;
    [SerializeField] private float _maxLifetime = 2.0f;
    private float _lifeTimer = 0.0f;
    
    void Start()
    {
        _lifeTimer = 0.0f;
        _rb = GetComponent<Rigidbody2D>();
        _rb.AddForce(transform.up * _speed, ForceMode2D.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        _lifeTimer += Time.deltaTime;

        if (_lifeTimer > _maxLifetime)
        {
            Destroy(this.gameObject);
        }
        
        if (_lifeTimer > _maxLifetime)
        {
            Destroy(this.gameObject);
        }

    }
}
