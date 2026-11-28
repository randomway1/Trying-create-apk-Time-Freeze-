using System.Collections;
using Assets.Scripts.Utility;
using UnityEngine;
using Zenject;

public class GirlAiManager : MonoBehaviour
{
	[Inject]
	private GirlProvider _provider;

	[SerializeField]
	private BasketPool _basketPool;

	private GirlStateMachine[] _girlMachines;

	private NavStateMachine[] _navStateMachines;

	private void Start()
	{
		_provider.ExecuteAfterInitialization(Init);
	}

	private void Init()
	{
		_girlMachines = _provider.StateMachines;
		_navStateMachines = _provider.NavStateMachines;
		for (int i = 0; i < _girlMachines.Length; i++)
		{
			GirlStateMachine obj = _girlMachines[i];
			obj.Init();
			obj.StateChanged.AddListener(OnGirlStateChanged);
			if (_navStateMachines[i] != null)
			{
				_navStateMachines[i].Init();
				_navStateMachines[i].StateChanged.AddListener(OnNavStateChanged);
				if (_navStateMachines[i].CurrentLocation == 0)
				{
					_basketPool.AddBasket(_provider.Girls[i]);
				}
			}
		}
		EventManager.AddListener<TimeUnpaused>(OnUnpaused);
	}

	private void OnNavStateChanged(Girl girl, Enumeration from, Enumeration to)
	{
		if (girl is WalkingGirl walkingGirl)
		{
			if (object.Equals(to, NavState.LocationEntering) && walkingGirl.NavStateMachine.CurrentLocation == 0)
			{
				_basketPool.AddBasket(walkingGirl);
			}
			if (object.Equals(to, NavState.LocationExiting))
			{
				_basketPool.RemoveBasket(walkingGirl);
			}
			if (object.Equals(to, NavState.ShopLooking))
			{
				girl.GirlReactions.OnShopLook();
			}
		}
	}

	private void OnGirlStateChanged(Girl walkingGirl, Enumeration from, Enumeration to)
	{
		if (object.Equals(to, GirlState.NoClothes))
		{
			walkingGirl.GirlReactions.OnNaked();
			_basketPool.RemoveBasket(walkingGirl);
		}
		else if (object.Equals(to, GirlState.WrongState))
		{
			walkingGirl.GirlReactions.OnWrongState();
		}
	}

	private void OnUnpaused()
	{
		StartCoroutine(OnUnpausedCoroutine());
	}

	private IEnumerator OnUnpausedCoroutine()
	{
		yield return new WaitForEndOfFrame();
		Girl[] girls = _provider.Girls;
		foreach (Girl girl in girls)
		{
			switch (girl.ClothesManager.Embarrased())
			{
			case EmbarassmentLevel.MajorClothing:
				_girlMachines[girl.Index].ChangeState(GirlStateMachineInput.NoClothes);
				break;
			case EmbarassmentLevel.WrongState:
				_girlMachines[girl.Index].ChangeState(GirlStateMachineInput._wrongGirlState);
				break;
			}
		}
	}
}
