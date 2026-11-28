using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class ShopCashierWaypoint : Waypoint
{
	public bool Free = true;

	[SerializeField]
	private Girl _cashier;

	[HideInInspector]
	public UnityEvent Finished = new UnityEvent();

	public override void OnArrival(StateMachine stateMachine)
	{
		Debug.Log("start work");
		StartCoroutine(WorkCoroutine(stateMachine));
	}

	private IEnumerator WorkCoroutine(StateMachine stateMachine)
	{
		if (!object.Equals(_cashier.StateMachine.CurrentState, GirlState.Normal))
		{
			yield return null;
		}
		WalkingGirl girl = stateMachine.GetComponent<WalkingGirl>();
		_cashier.Animator.Play("Work");
		girl.Animator.Play("Idle");
		yield return new WaitForEndOfFrame();
		yield return new WaitForSeconds(_cashier.Animator.GetCurrentAnimatorStateInfo(0).length);
		yield return new WaitForSeconds(1f);
		girl.Animator.Play("Walk");
		Free = true;
		((NavStateMachine)stateMachine).ChangeState(NavMachineInput.ToLocationExit);
		Finished.Invoke();
	}
}
