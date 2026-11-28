public class GirlState : Enumeration
{
	public static readonly GirlState None = new GirlState(0, "None");

	public static readonly GirlState Normal = new GirlState(1, "Normal");

	public static readonly GirlState NoClothes = new GirlState(2, "NoClothes");

	public static readonly GirlState RunningAway = new GirlState(3, "RunningAway");

	public static readonly GirlState WrongState = new GirlState(4, "WrongState");

	public static readonly GirlState SawNaked = new GirlState(5, "SawNaked");

	private GirlState(int id, string name)
		: base(id, name)
	{
	}
}
