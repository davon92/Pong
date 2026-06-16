using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPaddleInput : MonoBehaviour, IPaddleInput
{
    private float _moveDirection;
    
    public void Move(InputAction.CallbackContext context)
    {
        _moveDirection = context.ReadValue<Vector2>().y;
    }

    public float GetMoveDirection()
    {
        return _moveDirection;
    }
}
