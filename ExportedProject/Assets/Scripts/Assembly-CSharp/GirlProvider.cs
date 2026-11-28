using UnityEngine;
using UnityEngine.AI;

public class GirlProvider : ExtendedMonoInitializable
{
	private Girl[] _girls;

	private NavMeshAgent[] _navMeshAgents;

	private Animator[] _animators;

	private GirlStateMachine[] _stateMachines;

	private NavStateMachine[] _navStateMachines;

	private Collider[] _colliders;

	public NavMeshAgent[] NavMeshAgents => _navMeshAgents;

	public Animator[] Animators => _animators;

	public GirlStateMachine[] StateMachines => _stateMachines;

	public Girl[] Girls => _girls;

	public Collider[] Colliders => _colliders;

	public NavStateMachine[] NavStateMachines => _navStateMachines;

	private void Start()
	{
		_girls = Object.FindObjectsOfType<Girl>();
		_navMeshAgents = new NavMeshAgent[Girls.Length];
		_animators = new Animator[Girls.Length];
		_stateMachines = new GirlStateMachine[Girls.Length];
		_navStateMachines = new NavStateMachine[Girls.Length];
		_colliders = new Collider[Girls.Length];
		for (int i = 0; i < Girls.Length; i++)
		{
			Girls[i].Index = i;
			StateMachines[i] = Girls[i].GetComponent<GirlStateMachine>();
			NavStateMachines[i] = Girls[i].GetComponent<NavStateMachine>();
			Animators[i] = Girls[i].GetComponentInChildren<Animator>();
			NavMeshAgents[i] = Girls[i].GetComponent<NavMeshAgent>();
			_colliders[i] = _girls[i].MainCollider;
		}
		SetInitialized();
	}
}
