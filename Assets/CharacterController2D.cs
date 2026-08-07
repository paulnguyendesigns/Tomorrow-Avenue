using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CharacterController2D : MonoBehaviour
{
    Rigidbody2D _rigidbody2d;
    [SerializeField] private float speed = 2f;
    Vector2 _motionVector;
    Animator _animator;
    void Awake()
    {
        _rigidbody2d = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        _motionVector = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        if (_motionVector.magnitude > 0) 
        {
            _animator.SetFloat("horizontal", Input.GetAxisRaw("Horizontal"));
            _animator.SetFloat("vertical", Input.GetAxisRaw("Vertical"));
        }
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        _rigidbody2d.linearVelocity = _motionVector * speed;
    }
}
