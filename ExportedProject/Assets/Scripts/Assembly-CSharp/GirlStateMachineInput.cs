public class GirlStateMachineInput : StateMachineInput
{
	public static readonly GirlStateMachineInput None = new GirlStateMachineInput(0, "None");

	public static readonly GirlStateMachineInput NoClothes = new GirlStateMachineInput(1, "NoClothes");

	public static readonly GirlStateMachineInput RunAway = new GirlStateMachineInput(2, "RunAway");

	public static readonly GirlStateMachineInput SawNaked = new GirlStateMachineInput(3, "SawNaked");

	public static readonly GirlStateMachineInput _wrongGirlState = new GirlStateMachineInput(4, "WrongState");

	public static readonly GirlStateMachineInput Calmed = new GirlStateMachineInput(5, "Calmed");

	private GirlStateMachineInput(int id, string name)
		: base(id, name)
	{
	}
}
