using System;

public abstract class Enumeration : IComparable
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	protected Enumeration(int id, string name)
	{
		Id = id;
		Name = name;
	}

	public override string ToString()
	{
		return Name;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is Enumeration enumeration))
		{
			return false;
		}
		bool num = GetType().Equals(obj.GetType());
		bool flag = Id.Equals(enumeration.Id);
		return num & flag;
	}

	public int CompareTo(object other)
	{
		return Id.CompareTo(((Enumeration)other).Id);
	}
}
