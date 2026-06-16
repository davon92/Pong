using UnityEngine;

public class AIPaddleInput : MonoBehaviour, IPaddleInput
{
    [SerializeField] private Ball targetBall;
    [SerializeField] private float trackingDeadZone = 0.2f;

    private void Awake()
    {
        if (targetBall == null)
        {
            targetBall = FindFirstObjectByType<Ball>();
        }
    }

    public float GetMoveDirection()
    {
        if (targetBall == null)
        {
            return 0f;
        }

        float verticalOffset = targetBall.transform.position.y - transform.position.y;

        if (Mathf.Abs(verticalOffset) <= trackingDeadZone)
        {
            return 0f;
        }

        return Mathf.Sign(verticalOffset);
    }
}
