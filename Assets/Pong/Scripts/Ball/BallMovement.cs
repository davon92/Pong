using UnityEngine;

public class BallMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D ballRigidbody;
    [SerializeField] private float startingSpeed = 8f;

    private Vector2 _direction = Vector2.right;
    private float _currentSpeed;
    private Vector3 _startingPosition;
    private bool _isMoving;

    private void Awake()
    {
        _startingPosition = transform.position;
        _currentSpeed = startingSpeed;

        if (ballRigidbody == null)
        {
            ballRigidbody = GetComponent<Rigidbody2D>();
        }
    }

    public void Launch(Vector2 direction)
    {
        SetDirection(direction);
    }

    private void FixedUpdate()
    {
        if (!_isMoving || ballRigidbody == null)
        {
            return;
        }

        ballRigidbody.linearVelocity = _direction * _currentSpeed;
    }

    public void SetDirection(Vector2 direction)
    {
        if (direction == Vector2.zero)
        {
            Stop();
            return;
        }

        _direction = direction.normalized;
        _isMoving = true;
        ApplyVelocity();
    }

    public void SetSpeed(float speed)
    {
        _currentSpeed = speed;
        _isMoving = speed > 0f;
        ApplyVelocity();
    }

    public void SetVelocity(Vector2 velocity)
    {
        if (velocity == Vector2.zero)
        {
            Stop();
            return;
        }

        _direction = velocity.normalized;
        _currentSpeed = velocity.magnitude;
        _isMoving = true;
        ApplyVelocity();
    }

    public Vector2 GetVelocity()
    {
        return _isMoving ? _direction * _currentSpeed : Vector2.zero;
    }

    public Vector2 GetDirection()
    {
        return _direction;
    }

    public float GetSpeed()
    {
        return _currentSpeed;
    }

    public void Stop()
    {
        _isMoving = false;

        if (ballRigidbody != null)
        {
            ballRigidbody.linearVelocity = Vector2.zero;
        }
    }

    public void ResetBall()
    {
        transform.position = _startingPosition;
        _currentSpeed = startingSpeed;
        Stop();
    }

    private void ApplyVelocity()
    {
        if (ballRigidbody == null)
        {
            return;
        }

        ballRigidbody.linearVelocity = _direction * _currentSpeed;
    }
}
