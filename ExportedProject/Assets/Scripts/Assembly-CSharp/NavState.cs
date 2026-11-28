public class NavState : Enumeration
{
	public static readonly NavState None = new NavState(0, "None");

	public static readonly NavState Random = new NavState(1, "Random");

	public static readonly NavState LocationEntering = new NavState(2, "LocationEntering");

	public static readonly NavState LocationTraversing = new NavState(3, "LocationTraversing");

	public static readonly NavState LocationExiting = new NavState(4, "LocationExiting");

	public static readonly NavState ShopLooking = new NavState(5, "ShopLooking");

	public static readonly NavState InQueue = new NavState(6, "InQueue");

	private NavState(int id, string name)
		: base(id, name)
	{
	}
}
