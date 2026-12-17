using UnityEngine;
using UnityEngine.InputSystem;



public class PlayerMotor : MonoBehaviour
{
    public float acceleration = 10.0f;
    public float jumpForce = 10.0f;
    public float stoppingPoint = 0.1f;
    public float stoppingForce = 10;
    public int maxJump = 1;
    public float maxSpeedX = 10;

    private Vector2 _direction;
    private Rigidbody2D _rigidbody2D;
    private PlayerGravity _gravity;
    private int _currentJump;

    private Vector2 Down => _gravity !=null ? _gravity.Down : Vector2.down;

    private Vector2 Along => new Vector2(-Down.y, Down.x);

    void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _gravity = GetComponent<PlayerGravity>();
    }

    private void FixedUpdate()
    {
        MovePlayer();
        LimitMaxSpeed();
    }

    private void LimitMaxSpeed()
    {
        Vector2 along = Along;
        float speed = Vector2.Dot(_rigidbody2D.linearVelocity, along);
        float limited = Mathf.Clamp(speed, -maxSpeedX, maxSpeedX);
        _rigidbody2D.linearVelocity += along * (limited -speed);
    }

    private void MovePlayer()
    {
        Vector2 along = Along;
        float input = Vector2.Dot(_direction, along);
        float speed = Vector2.Dot(_rigidbody2D.linearVelocity, along);

        if (input != 0)
        {
            _rigidbody2D.AddForce(along * input * acceleration);
        }
        else if (speed != 0)
        {
            if (Mathf.Abs(speed) < stoppingPoint)
            {
                _rigidbody2D.linearVelocity -= along * speed;
            }
            else
            {
                _rigidbody2D.AddForce(-along * speed * stoppingForce);
            }
        }
    }


    void OnMove(InputValue value)
    {
        _direction = value.Get<Vector2>();
    }

    void OnJump()
    {
        if(_currentJump < maxJump)
        {
            _rigidbody2D.AddForce(-Down * jumpForce, ForceMode2D.Impulse);
            ++_currentJump;
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        _currentJump = 0;
    }
     





}