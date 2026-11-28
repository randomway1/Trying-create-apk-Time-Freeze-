public class NavMachineInput : StateMachineInput
{
	public static readonly NavMachineInput None = new NavMachineInput(0, "None");

	public static readonly NavMachineInput ToRandom = new NavMachineInput(1, "ToRandom");

	public static readonly NavMachineInput ToLocation = new NavMachineInput(2, "ToLocation");

	public static readonly NavMachineInput ToLocationTraverse = new NavMachineInput(3, "Traverse");

	public static readonly NavMachineInput ToLocationExit = new NavMachineInput(4, "ToLocationExit");

	public static readonly NavMachineInput LookShop = new NavMachineInput(5, "LookShop");

	public static readonly NavMachineInput QueueUp = new NavMachineInput(6, "QueueUp");

	private NavMachineInput(int id, string name)
		: base(id, name)
	{
	}
}
