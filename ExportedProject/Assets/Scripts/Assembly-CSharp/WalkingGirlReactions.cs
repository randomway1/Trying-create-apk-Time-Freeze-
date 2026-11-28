using System.Collections;
using UnityEngine;
using Zenject;

public class WalkingGirlReactions : GirlReactions
{
	private WalkingGirl _walkingGirl;

	[Inject]
	private NavigationManager _navigationManager;

	private IEnumerator _current;

	private IEnumerator _currentSub;

	public override bool CoomedIn { get; set; }

	private void Start()
	{
		_walkingGirl = GetComponent<WalkingGirl>();
	}

	private void StopCurrent()
	{
		if (_current != null)
		{
			StopCoroutine(_current);
			_current = null;
		}
	}

	public override void OnShopLook()
	{
		StopCurrent();
		StartSingleCoroutine(ShopLookCoroutine());
	}

	private IEnumerator ShopLookCoroutine()
	{
		_navigationManager.StopAgent(_walkingGirl.Index);
		_walkingGirl.Animator.Play("ShopLook");
		int r = Random.Range(3, 5);
		yield return new WaitForEndOfFrame();
		float seconds = _walkingGirl.Animator.GetCurrentAnimatorStateInfo(0).length * (float)r;
		float t = 0f;
		while (t < 1f)
		{
			if (!TimeManager.TimePaused)
			{
				t += Time.deltaTime / seconds;
			}
			yield return null;
		}
		_walkingGirl.NavStateMachine.ChangeState(NavMachineInput.ToLocationTraverse);
		_navigationManager.ActivateAgent(_walkingGirl.Index);
		_walkingGirl.Animator.Play("Walk");
	}

	public override void OnNaked()
	{
		StopCurrent();
		StartSingleCoroutine(NakedCoroutine());
	}

	private void StartSingleCoroutine(IEnumerator coroutine)
	{
		_current = coroutine;
		StartCoroutine(_current);
	}

	private IEnumerator NakedCoroutine()
	{
		float seconds = Random.Range(0.4f, 0.8f);
		yield return new WaitForSeconds(seconds);
		yield return new WaitUntil(() => !TimeManager.TimePaused);
		_navigationManager.StopAgent(_walkingGirl.Index);
		_walkingGirl.Animator.Play("Embarassed");
		yield return new WaitForEndOfFrame();
		yield return new WaitForSeconds(_walkingGirl.Animator.GetCurrentAnimatorStateInfo(0).length);
		yield return new WaitUntil(() => !TimeManager.TimePaused);
		_walkingGirl.StateMachine.ChangeState(GirlStateMachineInput.RunAway);
		_walkingGirl.Animator.Play("Run");
		_navigationManager.ActivateAgent(_walkingGirl.Index);
		_navigationManager.ToRun(_walkingGirl.Index);
		_navigationManager.GoAway(_walkingGirl.Index);
		yield return new WaitForSeconds(0.1f);
		while (!_navigationManager.Arrived(_walkingGirl.Index))
		{
			yield return null;
		}
		Debug.Log(_walkingGirl.Agent.transform.position);
		_walkingGirl.Animator.Play("Walk");
		_navigationManager.ToWalk(_walkingGirl.Index);
		_walkingGirl.ClothesManager.PutAllOn();
		_walkingGirl.StateMachine.ChangeState(GirlStateMachineInput.Calmed);
		CoomedIn = false;
	}

	public override void OnWrongState()
	{
		StopCurrent();
		StartSingleCoroutine(WrongStateCoroutine());
	}

	private IEnumerator WrongStateCoroutine()
	{
		float seconds = Random.Range(0.5f, 1f);
		yield return new WaitForSeconds(seconds);
		yield return new WaitUntil(() => !TimeManager.TimePaused);
		_navigationManager.StopAgent(_walkingGirl.Index);
		_walkingGirl.Animator.SetTrigger("Embarassed");
		yield return new WaitForSeconds(_walkingGirl.Animator.GetCurrentAnimatorStateInfo(0).length - 0.3f);
		yield return new WaitUntil(() => !TimeManager.TimePaused);
		_walkingGirl.ClothesManager.PutAllOn();
		yield return new WaitForSeconds(0.3f);
		yield return new WaitUntil(() => !TimeManager.TimePaused);
		_walkingGirl.Animator.Play("Walk");
		_navigationManager.ActivateAgent(_walkingGirl.Index);
		_walkingGirl.StateMachine.ChangeState(GirlStateMachineInput.Calmed);
	}
}
