using UnityEngine;

public class ShopLookWaypoint : Waypoint
{
	public override void OnArrival(StateMachine stateMachine)
	{
		if (Random.value < 0.4f)
		{
			stateMachine.ChangeState(NavMachineInput.LookShop);
		}
	}
}
