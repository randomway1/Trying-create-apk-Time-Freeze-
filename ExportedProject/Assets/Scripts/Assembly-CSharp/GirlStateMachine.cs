public class GirlStateMachine : StateMachine
{
	public override void Init()
	{
		base.Init();
		base.CurrentState = GirlState.Normal;
		_transitions = new Transition[6]
		{
			new Transition(GirlState.Normal, GirlStateMachineInput.NoClothes, GirlState.NoClothes),
			new Transition(GirlState.NoClothes, GirlStateMachineInput.RunAway, GirlState.RunningAway),
			new Transition(GirlState.RunningAway, GirlStateMachineInput.Calmed, GirlState.Normal),
			new Transition(GirlState.NoClothes, GirlStateMachineInput.Calmed, GirlState.Normal),
			new Transition(GirlState.Normal, GirlStateMachineInput._wrongGirlState, GirlState.WrongState),
			new Transition(GirlState.WrongState, GirlStateMachineInput.Calmed, GirlState.Normal)
		};
	}
}
