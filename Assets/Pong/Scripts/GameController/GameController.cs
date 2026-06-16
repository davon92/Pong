using UnityEngine;
using UnityEngine.InputSystem;

public enum GoalSide
{
    Left,
    Right
}
public enum PlayerType
{
    Player,
    CPU
}

public enum GameMode
{
    PlayerVsPlayer,
    PlayerVsCPU,
    CPUVsCPU
}

public class GameController : MonoBehaviour
{
    public ScoreKeeper ScoreKeeper;
    public Goal LeftGoal;
    public Goal RightGoal;
    public Paddle LeftPaddle;
    public Paddle RightPaddle;
    public Ball Ball;
    public GameObject PlayerPaddleActiveInput;
    public GameObject AIPaddleActiveInput;

    private void OnEnable()
    {
        SubscribeToGoals();
    }

    private void OnDisable()
    {
        UnsubscribeFromGoals();
    }

    public void Start()
    {
        SetGoalSides();
        Setup(GameMode.PlayerVsCPU);
        BeginRound(ServeDirection.Right);
    }
    
    public void Setup(GameMode selectedGameMode)
    {
        switch (selectedGameMode)
        {
            case GameMode.PlayerVsPlayer:
                ConfigureAsPlayer(LeftPaddle);
                ConfigureAsPlayer(RightPaddle);
                break;
            case GameMode.PlayerVsCPU:
                ConfigureAsPlayer(LeftPaddle);
                ConfigureAsCPU(RightPaddle);
                break; 
            case GameMode.CPUVsCPU:
                ConfigureAsCPU(LeftPaddle);
                ConfigureAsCPU(RightPaddle);
                break;
        }
    }
    
    private void ConfigureAsPlayer(Paddle paddle, string controlScheme = null)
    {
        IPaddleInput input = CreateInputProvider(paddle, PlayerPaddleActiveInput, typeof(PlayerPaddleInput));

        if (input is Component inputComponent)
        {
            PlayerInput playerInput = inputComponent.GetComponent<PlayerInput>();
            if (playerInput != null && !string.IsNullOrEmpty(controlScheme))
            {
                playerInput.defaultControlScheme = controlScheme;
            }
        }

        paddle.SetInput(input);
    }

    private void ConfigureAsCPU(Paddle paddle)
    {
        IPaddleInput input = CreateInputProvider(paddle, AIPaddleActiveInput, typeof(AIPaddleInput));
        paddle.SetInput(input);
    }

    private IPaddleInput CreateInputProvider(Paddle paddle, GameObject inputPrefab, System.Type expectedType)
    {
        ClearExistingInput(paddle);

        GameObject inputObject = Instantiate(inputPrefab, paddle.transform);
        Component inputComponent = inputObject.GetComponent(expectedType);

        return inputComponent as IPaddleInput;
    }

    private void ClearExistingInput(Paddle paddle)
    {
        foreach (Transform child in paddle.transform)
        {
            if (child.GetComponent<IPaddleInput>() != null)
            {
                Destroy(child.gameObject);
            }
        }
    }

    public void BeginRound(ServeDirection serveDirection)
    {
        if (Ball == null)
        {
            return;
        }

        Ball.ResetBall();
        Ball.Launch(serveDirection);
    }

    private void SubscribeToGoals()
    {
        if (LeftGoal != null)
        {
            LeftGoal.BallEntered += OnBallEnteredGoal;
        }

        if (RightGoal != null)
        {
            RightGoal.BallEntered += OnBallEnteredGoal;
        }
    }

    private void UnsubscribeFromGoals()
    {
        if (LeftGoal != null)
        {
            LeftGoal.BallEntered -= OnBallEnteredGoal;
        }

        if (RightGoal != null)
        {
            RightGoal.BallEntered -= OnBallEnteredGoal;
        }
    }

    private void SetGoalSides()
    {
        if (LeftGoal != null)
        {
            LeftGoal.SetGoal(GoalSide.Left);
        }

        if (RightGoal != null)
        {
            RightGoal.SetGoal(GoalSide.Right);
        }
    }

    private void OnBallEnteredGoal(GoalSide goalSide)
    {
        if (ScoreKeeper != null)
        {
            ScoreKeeper.ScoreGoal(goalSide);
        }

        ServeDirection nextServeDirection = goalSide == GoalSide.Left ? ServeDirection.Left : ServeDirection.Right;
        BeginRound(nextServeDirection);
    }
}
