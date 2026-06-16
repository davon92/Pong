using UnityEngine;

public enum ServeDirection
{
    Left,
    Right
}

public class Ball : MonoBehaviour
{
    [SerializeField] private BallMovement movement;
    [SerializeField] private Vector2 startingDirection = new(1f, 0.25f);
    [SerializeField] private float paddleVelocityInfluence = 0.15f;
    [SerializeField] private float paddlePositionInfluence = 1.25f;
    [SerializeField] private float maxBounceAngle = 0.9f;
    [SerializeField] private float speedIncreasePerPaddleHit = 0.5f;
    [SerializeField] private float maxSpeed = 18f;

    private void Awake()
    {
        if (movement == null)
        {
            movement = GetComponent<BallMovement>();
        }
    }

    public void Launch(ServeDirection serveDirection)
    {
        if (movement == null)
        {
            return;
        }

        movement.Launch(GetServeVector(serveDirection));
    }

    public void ResetBall()
    {
        if (movement == null)
        {
            return;
        }

        movement.ResetBall();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (movement == null || collision.contactCount == 0)
        {
            return;
        }

        Paddle paddle = collision.collider.GetComponentInParent<Paddle>();

        if (paddle != null)
        {
            BounceOffPaddle(paddle);
            return;
        }

        BounceOffSurface(collision.GetContact(0).normal);
    }

    private void BounceOffPaddle(Paddle paddle)
    {
        Vector2 currentVelocity = movement.GetVelocity();

        if (currentVelocity == Vector2.zero)
        {
            return;
        }

        float horizontalDirection = paddle.transform.position.x < transform.position.x ? 1f : -1f;
        Collider2D paddleCollider = paddle.GetComponent<Collider2D>();
        float halfPaddleHeight = paddleCollider != null ? paddleCollider.bounds.extents.y : 1f;
        float normalizedHitPosition = (transform.position.y - paddle.transform.position.y) / halfPaddleHeight;
        float paddleVelocity = paddle.GetVelocity();

        float verticalDirection = currentVelocity.normalized.y;
        verticalDirection += normalizedHitPosition * paddlePositionInfluence;
        verticalDirection += paddleVelocity * paddleVelocityInfluence;
        verticalDirection = Mathf.Clamp(verticalDirection, -maxBounceAngle, maxBounceAngle);

        Vector2 bouncedDirection = new(horizontalDirection, verticalDirection);
        float nextSpeed = Mathf.Min(movement.GetSpeed() + speedIncreasePerPaddleHit, maxSpeed);
        movement.SetVelocity(bouncedDirection.normalized * nextSpeed);
    }

    private void BounceOffSurface(Vector2 surfaceNormal)
    {
        Vector2 currentVelocity = movement.GetVelocity();

        if (currentVelocity == Vector2.zero)
        {
            return;
        }

        Vector2 bouncedVelocity = Vector2.Reflect(currentVelocity, surfaceNormal).normalized * movement.GetSpeed();
        movement.SetVelocity(bouncedVelocity);
    }

    private Vector2 GetServeVector(ServeDirection serveDirection)
    {
        Vector2 serveVector = startingDirection;
        serveVector.x = Mathf.Abs(serveVector.x) * (serveDirection == ServeDirection.Right ? 1f : -1f);
        return serveVector;
    }
}
