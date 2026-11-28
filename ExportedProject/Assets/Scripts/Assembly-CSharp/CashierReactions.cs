using System.Collections;
using UnityEngine;
using Zenject;

public class CashierReactions : GirlReactions
{
	[Inject]
	private DelayHelper _delayHelper;

	private Girl _girl;

	public override bool CoomedIn { get; set; }

	private void Start()
	{
		_girl = GetComponent<Girl>();
	}

	public override void OnNaked()
	{
		StartCoroutine(OnNakedCoroutine());
	}

	private IEnumerator OnNakedCoroutine()
	{
		_girl.Animator.Play("Embarassed");
		yield return new WaitForEndOfFrame();
		float length = _girl.Animator.GetCurrentAnimatorStateInfo(0).length;
		yield return StartCoroutine(_delayHelper.WaitWithTimeStopped(length));
		_girl.ClothesManager.PutAllOn();
		_girl.StateMachine.ChangeState(GirlStateMachineInput.Calmed);
	}

	public override void OnWrongState()
	{
	}

	public override void OnShopLook()
	{
	}
}
