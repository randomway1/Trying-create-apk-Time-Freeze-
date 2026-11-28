using System.Collections;
using UnityEngine;
using Zenject;

public class ShopQueueManager : MonoBehaviour
{
	[SerializeField]
	private ShopCashierWaypoint[] _waypoints;

	[SerializeField]
	private Location _shop;

	[SerializeField]
	private float _waitTime;

	private int[] _queue;

	[Inject]
	private GirlProvider _provider;

	[Inject]
	private NavigationManager _navigationManager;

	private void Start()
	{
		_queue = new int[_waypoints.Length];
		for (int i = 0; i < _queue.Length; i++)
		{
			_queue[i] = -1;
		}
		StartCoroutine(ManageQueueCoroutine());
	}

	public Vector3 LastFreePlace()
	{
		return Vector3.down;
	}

	public bool CanEnqueue()
	{
		for (int i = 0; i < _queue.Length; i++)
		{
			if (_queue[i] == -1)
			{
				return true;
			}
		}
		return false;
	}

	public void Enqueue(int i)
	{
		WalkingGirl walkingGirl = (WalkingGirl)_provider.Girls[i];
		walkingGirl.NavStateMachine.ChangeState(NavMachineInput.QueueUp);
		for (int j = 0; j < _queue.Length; j++)
		{
			if (_queue[j] == -1)
			{
				Debug.Log(_waypoints[j]);
				_queue[j] = walkingGirl.Index;
				walkingGirl.Agent.destination = _waypoints[j].transform.position;
				break;
			}
		}
	}

	private IEnumerator ManageQueueCoroutine()
	{
		while (true)
		{
			bool flag = true;
			for (int i = 0; i < _queue.Length; i++)
			{
				if (_queue[i] != -1)
				{
					flag = false;
				}
			}
			if (flag)
			{
				yield return null;
				continue;
			}
			yield return new WaitForSeconds(_waitTime);
			yield return StartCoroutine(DequeueFirst());
		}
	}

	private IEnumerator DequeueFirst()
	{
		int num = _queue[0];
		if (num != -1)
		{
			_navigationManager.ActivateAgent(num);
			_provider.NavStateMachines[num].ChangeState(NavMachineInput.ToLocationExit);
			for (int num2 = _waypoints.Length - 1; num2 >= 0; num2--)
			{
				_provider.NavMeshAgents[_queue[num2]].destination = _waypoints[num2 - 1].transform.position;
			}
			for (int num3 = _waypoints.Length - 1; num3 >= 0; num3--)
			{
				_queue[num3] = _queue[num3 - 1];
			}
			_queue[^1] = -1;
			_provider.NavMeshAgents[num].destination = _shop.Exit.transform.position;
			while (!_navigationManager.Arrived(num))
			{
				yield return null;
			}
			_shop.HandleLocationExit((WalkingGirl)_provider.Girls[num], _navigationManager);
		}
	}
}
