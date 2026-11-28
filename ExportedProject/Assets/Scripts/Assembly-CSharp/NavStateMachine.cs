using UnityEngine;

public class NavStateMachine : StateMachine
{
	public bool GoesToShop;

	public int CurrentLocation = -1;

	[HideInInspector]
	public float MaxTimeOnStreet;

	[HideInInspector]
	public float MaxTimeInShop;

	[HideInInspector]
	public float TimeOutside;

	[HideInInspector]
	public float TimeEntered;

	[HideInInspector]
	public int CurrentWaypoint = -1;

	public override void Init()
	{
		base.Init();
		if (GoesToShop)
		{
			base.CurrentState = NavState.LocationTraversing;
			CurrentLocation = 0;
		}
		else
		{
			base.CurrentState = NavState.Random;
		}
		MaxTimeOnStreet = 5f;
		MaxTimeInShop = 3f;
		_transitions = new Transition[9]
		{
			new Transition(NavState.Random, NavMachineInput.ToLocation, NavState.LocationEntering),
			new Transition(NavState.LocationEntering, NavMachineInput.ToLocationTraverse, NavState.LocationTraversing),
			new Transition(NavState.LocationTraversing, NavMachineInput.ToLocationExit, NavState.LocationExiting),
			new Transition(NavState.LocationExiting, NavMachineInput.ToRandom, NavState.Random),
			new Transition(NavState.LocationTraversing, NavMachineInput.LookShop, NavState.ShopLooking),
			new Transition(NavState.ShopLooking, NavMachineInput.ToLocationTraverse, NavState.LocationTraversing),
			new Transition(NavState.LocationTraversing, NavMachineInput.QueueUp, NavState.InQueue),
			new Transition(NavState.InQueue, NavMachineInput.ToLocationExit, NavState.LocationExiting),
			new Transition(Any.AnyState, NavMachineInput.ToRandom, NavState.Random)
		};
	}
}
