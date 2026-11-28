public class Transition
{
	public Enumeration From { get; }

	public StateMachineInput Input { get; }

	public Enumeration To { get; }

	public Transition(Enumeration from, StateMachineInput input, Enumeration to)
	{
		From = from;
		Input = input;
		To = to;
	}
}
