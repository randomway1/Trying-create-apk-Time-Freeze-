using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Routine", fileName = "Routine", order = 0)]
public class Routine : ScriptableObject
{
	[Serializable]
	public class RoutineElement
	{
		public float Seconds;

		public float Range;

		public Activity Activity;
	}

	public RoutineElement[] Elements;
}
