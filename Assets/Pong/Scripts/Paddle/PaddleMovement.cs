using UnityEngine;

public class PaddleMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private Rigidbody2D paddleRigidbody;
    [SerializeField] private Collider2D paddleCollider;
    [SerializeField] private float minY = -4.5f;
    [SerializeField] private float maxY = 4.5f;

    private float _moveDirection;
    private Vector3 _moveVelocity;
    private Vector3 _startingPosition;

    private void Awake()
    {
        _startingPosition = transform.position;

        if (paddleRigidbody == null)
        {
            paddleRigidbody = GetComponent<Rigidbody2D>();
        }

        if (paddleCollider == null)
        {
            paddleCollider = GetComponent<Collider2D>();
        }

        if (paddleRigidbody != null)
        {
            paddleRigidbody.bodyType = RigidbodyType2D.Kinematic;
            paddleRigidbody.linearVelocity = Vector2.zero;
            paddleRigidbody.angularVelocity = 0f;
        }
    }

    private void FixedUpdate()
    {
        Vector2 currentPosition = paddleRigidbody != null ? paddleRigidbody.position : transform.position;
        float halfHeight = paddleCollider != null ? paddleCollider.bounds.extents.y : 0f;
        float moveDelta = _moveDirection * speed * Time.fixedDeltaTime;
        float targetY = Mathf.Clamp(currentPosition.y + moveDelta, minY + halfHeight, maxY - halfHeight);
        Vector2 targetPosition = new(currentPosition.x, targetY);

        if (paddleRigidbody != null)
        {
            paddleRigidbody.MovePosition(targetPosition);
        }
        else
        {
            transform.position = targetPosition;
        }

        _moveVelocity.y = (targetY - currentPosition.y) / Time.fixedDeltaTime;
    }
    
    public void Move(float direction)
    {
        _moveDirection = direction;
    }

    public float GetVelocity()
    {
        return _moveVelocity.y;
    }

    public void ResetPaddle()
    {
        _moveDirection = 0f;
        _moveVelocity = Vector3.zero;

        if (paddleRigidbody != null)
        {
            paddleRigidbody.position = _startingPosition;
            paddleRigidbody.linearVelocity = Vector2.zero;
            paddleRigidbody.angularVelocity = 0f;
            return;
        }

        transform.position = _startingPosition;
    }
}
