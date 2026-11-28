using UnityEngine;
using UnityEngine.Events;

public abstract class StateMachine : MonoBehaviour
{
	private Girl _walkingGirl;

	public UnityEvent<Girl, Enumeration, Enumeration> StateChanged;

	private protected Transition[] _transitions;

	public Enumeration CurrentState { get; protected set; }

	private void Start()
	{
		Init();
	}

	public virtual void Init()
	{
		_walkingGirl = GetComponent<Girl>();
	}

	public void ChangeState(StateMachineInput input)
	{
		Transition[] transitions = _transitions;
		foreach (Transition transition in transitions)
		{
			if ((object.Equals(transition.From, Any.AnyState) || object.Equals(transition.From, CurrentState)) && object.Equals(transition.Input, input))
			{
				SetState(transition.To);
			}
		}
	}

	private void SetState(Enumeration state)
	{
		StateChanged.Invoke(_walkingGirl, CurrentState, state);
		CurrentState = state;
	}
}
