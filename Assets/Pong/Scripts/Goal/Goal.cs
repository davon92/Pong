using UnityEngine;
using System;

public class Goal : MonoBehaviour
{
    public event Action<GoalSide> BallEntered;

    private GoalSide _goal;

    public void SetGoal(GoalSide side)
    {
        _goal = side;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<Ball>() == null)
        {
            return;
        }

        BallEntered?.Invoke(_goal);
    }
}
