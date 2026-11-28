using System.Collections;
using System.Linq;
using UnityEngine;
using Zenject;

public class Shop : Location
{
	[SerializeField]
	private ShopCashierWaypoint _cashier;

	[Inject]
	private TimeManager _timeManager;

	private int _currentGirl = -1;

	public override void HandleLocationEnter(WalkingGirl girl)
	{
		if (NavigationManager.Arrived(girl.Agent))
		{
			girl.NavStateMachine.ChangeState(NavMachineInput.ToLocationTraverse);
			girl.NavStateMachine.TimeEntered = Time.time;
			girl.Agent.destination = Points[Random.Range(0, Points.Length)].position;
		}
	}

	public override void HandleLocationTraverse(WalkingGirl girl, NavigationManager navigationManager)
	{
		if (!NavigationManager.Arrived(girl.Agent))
		{
			return;
		}
		if (Time.time - girl.NavStateMachine.TimeEntered <= girl.NavStateMachine.MaxTimeInShop)
		{
			Traverse(girl, navigationManager);
		}
		else if (_cashier.Free)
		{
			_cashier.Free = false;
			girl.Agent.destination = _cashier.transform.position;
			girl.NavStateMachine.CurrentWaypoint = -1;
			_currentGirl = girl.Index;
			_cashier.Finished.AddListener(() =>
			{
				OnFinished(girl, navigationManager);
			});
		}
		else if (girl.Index == _currentGirl)
		{
			_cashier.OnArrival(girl.NavStateMachine);
			girl.NavStateMachine.ChangeState(NavMachineInput.QueueUp);
			_currentGirl = -1;
		}
		else
		{
			Traverse(girl, navigationManager);
		}
	}

	private void OnFinished(WalkingGirl girl, NavigationManager navigationManager)
	{
		StartCoroutine(OnFinishedCoroutine(girl, navigationManager));
	}

	private IEnumerator OnFinishedCoroutine(WalkingGirl girl, NavigationManager navigationManager)
	{
		while (_timeManager.TimePaused)
		{
			yield return null;
		}
		girl.NavStateMachine.ChangeState(NavMachineInput.ToLocationExit);
		girl.Agent.destination = Exit.transform.position;
		_cashier.Finished.RemoveAllListeners();
		HandleLocationExit(girl, navigationManager);
	}

	private void Traverse(WalkingGirl girl, NavigationManager navigationManager)
	{
		if (girl.NavStateMachine.CurrentWaypoint == -1 || !Points[girl.NavStateMachine.CurrentWaypoint].TryGetComponent<Waypoint>(out var component))
		{
			component = null;
		}
		if (component != null)
		{
			component.OnArrival(girl.NavStateMachine);
		}
		Transform[] points = Points;
		int availableWaypoint = navigationManager.GetAvailableWaypoint(points.Select((Transform p) => p.position).ToList(), out var agentDestination, 0);
		girl.NavStateMachine.CurrentWaypoint = availableWaypoint;
		girl.Agent.destination = agentDestination;
	}

	public override void HandleLocationExit(WalkingGirl girl, NavigationManager navigationManager)
	{
		if (NavigationManager.Arrived(girl.Agent))
		{
			girl.NavStateMachine.ChangeState(NavMachineInput.ToRandom);
			girl.NavStateMachine.TimeOutside = Time.time;
			navigationManager.HandleRandom(girl.Index);
		}
	}
}
