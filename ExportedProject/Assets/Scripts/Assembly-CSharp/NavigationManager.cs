using System.Collections.Generic;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.AI;
using Zenject;

public class NavigationManager : MonoBehaviour
{
	[SerializeField]
	private Location[] _availableLocations;

	[SerializeField]
	private Transform _waypointsRoot;

	[SerializeField]
	private Transform[] _waypointsAway;

	[SerializeField]
	private List<Vector3> _waypoints = new List<Vector3>();

	[Inject]
	private GirlProvider _girlProvider;

	[Inject]
	private TimeManager _timeManager;

	[SerializeField]
	private NavMeshAgent[] _agents;

	private GirlStateMachine[] _girlMachines;

	private NavStateMachine[] _navStateMachines;

	private float _walkingSpeed = 0.8f;

	private float _runningSpeed = 5.5f;

	private Vector3[] _previousDestinations;

	private bool[] _previousStopped;

	private void Start()
	{
		_girlProvider.ExecuteAfterInitialization(Init);
	}

	private void Init()
	{
		_agents = _girlProvider.NavMeshAgents;
		_girlMachines = _girlProvider.StateMachines;
		_navStateMachines = _girlProvider.NavStateMachines;
		_previousDestinations = new Vector3[_agents.Length];
		_previousStopped = new bool[_agents.Length];
		for (int i = 0; i < _agents.Length; i++)
		{
			_previousStopped[i] = false;
		}
		foreach (Transform item in _waypointsRoot)
		{
			_waypoints.Add(item.position);
		}
		for (int j = 0; j < _agents.Length; j++)
		{
			if (!(_agents[j] == null))
			{
				NavMeshAgent obj = _agents[j];
				obj.updateRotation = false;
				obj.avoidancePriority = j;
			}
		}
		EventManager.AddListener<TimePaused>(OnTimePause);
		EventManager.AddListener<TimeUnpaused>(OnTimeUnPause);
	}

	private void OnTimePause()
	{
		for (int i = 0; i < _agents.Length; i++)
		{
			StopAgent(i);
		}
	}

	public void StopAgent(int i)
	{
		if (!(_agents[i] == null))
		{
			_previousStopped[i] = _agents[i].isStopped;
			_agents[i].velocity = Vector3.zero;
			_agents[i].isStopped = true;
			_previousDestinations[i] = _agents[i].destination;
		}
	}

	private void OnTimeUnPause()
	{
		for (int i = 0; i < _agents.Length; i++)
		{
			ResumeAgent(i);
		}
	}

	public void ResumeAgent(int i)
	{
		if (!(_agents[i] == null))
		{
			_agents[i].isStopped = _previousStopped[i];
			_agents[i].destination = _previousDestinations[i];
		}
	}

	public void ActivateAgent(int i)
	{
		_agents[i].isStopped = false;
		_agents[i].destination = _previousDestinations[i];
	}

	public void GoAway(int i)
	{
		Vector3 position = _waypointsAway[Random.Range(0, _waypointsAway.Length)].position;
		_agents[i].destination = position;
		_navStateMachines[i].CurrentWaypoint = _waypoints.IndexOf(position);
	}

	public bool Arrived(int i)
	{
		NavMeshAgent navMeshAgent = _agents[i];
		if (!navMeshAgent.enabled)
		{
			return false;
		}
		return navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance;
	}

	public void ToWalk(int i)
	{
		_agents[i].speed = _walkingSpeed;
	}

	public void ToRun(int i)
	{
		_agents[i].speed = _runningSpeed;
	}

	private void LateUpdate()
	{
		if (_timeManager.TimePaused)
		{
			return;
		}
		for (int i = 0; i < _agents.Length; i++)
		{
			if (_agents[i] == null)
			{
				continue;
			}
			Align(_agents[i]);
			if (object.Equals(_girlMachines[i].CurrentState, GirlState.Normal))
			{
				if (object.Equals(_navStateMachines[i].CurrentState, NavState.Random))
				{
					HandleRandom(i);
				}
				else if (object.Equals(_navStateMachines[i].CurrentState, NavState.LocationEntering))
				{
					HandleLocationEnter(i);
				}
				else if (object.Equals(_navStateMachines[i].CurrentState, NavState.LocationTraversing))
				{
					HandleLocationTraverse(i);
				}
				else if (object.Equals(_navStateMachines[i].CurrentState, NavState.LocationExiting))
				{
					HandleLocationExit(i);
				}
			}
		}
	}

	private void HandleLocationEnter(int i)
	{
		if (_girlProvider.Girls[i] is WalkingGirl girl)
		{
			_availableLocations[_navStateMachines[i].CurrentLocation].HandleLocationEnter(girl);
		}
	}

	private void HandleLocationTraverse(int i)
	{
		if (_girlProvider.Girls[i] is WalkingGirl girl)
		{
			_availableLocations[_navStateMachines[i].CurrentLocation].HandleLocationTraverse(girl, this);
		}
	}

	public void ExitCurrentLocation(int i)
	{
		if (_girlProvider.Girls[i] is WalkingGirl girl)
		{
			_availableLocations[_navStateMachines[i].CurrentLocation].HandleLocationExit(girl, this);
		}
	}

	private void HandleLocationExit(int i)
	{
		if (Arrived(_agents[i]))
		{
			_navStateMachines[i].ChangeState(NavMachineInput.ToRandom);
			_navStateMachines[i].TimeOutside = Time.time;
			HandleRandom(i);
		}
	}

	public void HandleRandom(int i)
	{
		NavMeshAgent navMeshAgent = _agents[i];
		if (Arrived(navMeshAgent))
		{
			if (_navStateMachines[i].GoesToShop && Time.time - _navStateMachines[i].TimeOutside >= _navStateMachines[i].MaxTimeOnStreet)
			{
				_navStateMachines[i].CurrentLocation = 0;
				_navStateMachines[i].ChangeState(NavMachineInput.ToLocation);
				navMeshAgent.destination = _availableLocations[_navStateMachines[i].CurrentLocation].Entrance.position;
			}
			else
			{
				int availableWaypoint = GetAvailableWaypoint(_waypoints, out var agentDestination, -1);
				_navStateMachines[i].CurrentWaypoint = availableWaypoint;
				navMeshAgent.destination = agentDestination;
			}
		}
	}

	public int GetAvailableWaypoint(List<Vector3> waypoints, out Vector3 agentDestination, int location)
	{
		List<Vector3> list = new List<Vector3>(waypoints);
		NavStateMachine[] navStateMachines = _navStateMachines;
		foreach (NavStateMachine navStateMachine in navStateMachines)
		{
			if (!(navStateMachine == null) && navStateMachine.CurrentLocation == location && navStateMachine.CurrentWaypoint != -1 && list.Count > navStateMachine.CurrentWaypoint)
			{
				list.RemoveAt(navStateMachine.CurrentWaypoint);
			}
		}
		int num = Random.Range(0, list.Count);
		agentDestination = list[num];
		return num;
	}

	public static bool Arrived(NavMeshAgent agent)
	{
		return agent.remainingDistance <= agent.stoppingDistance;
	}

	private static void Align(NavMeshAgent agent)
	{
		if (agent.velocity != Vector3.zero)
		{
			Quaternion rotation = Quaternion.Euler(0f, Quaternion.LookRotation(agent.velocity).eulerAngles.y, 0f);
			agent.transform.rotation = rotation;
		}
	}
}
