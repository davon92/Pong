using UnityEngine;

public class Paddle : MonoBehaviour
{
    [SerializeField] private PaddleMovement movementComponent;
    private IPaddleInput _input;
    
    private void Update()
    {
        if (_input == null || movementComponent == null)
        {
            return;
        }

        movementComponent.Move(_input.GetMoveDirection());
    }

    public void SetInput(IPaddleInput input)
    {
        _input = input;
    }

    public bool ResetPaddle()
    {
        movementComponent.ResetPaddle();
        return true;
    }

    public float GetVelocity()
    {
        return movementComponent != null ? movementComponent.GetVelocity() : 0f;
    }
}
