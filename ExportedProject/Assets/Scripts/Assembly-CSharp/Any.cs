public class Any : Enumeration
{
	public static Any AnyState = new Any(0, "Any");

	public Any(int id, string name)
		: base(id, name)
	{
	}
}
