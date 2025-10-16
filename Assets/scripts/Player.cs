using UniRx;
using Zenject;

public class Player
{
    public IntReactiveProperty MaxScore;
    public IntReactiveProperty CurrentScore;
    [Inject]
    private GameplayStateMachine stateMachine;
    private State state;

   public void NextCube()
    {
        stateMachine.SetState(State.CubeAim);
    }
}
