using UnityEngine;

public abstract class Waypoint : MonoBehaviour
{
	public abstract void OnArrival(StateMachine stateMachine);
}
