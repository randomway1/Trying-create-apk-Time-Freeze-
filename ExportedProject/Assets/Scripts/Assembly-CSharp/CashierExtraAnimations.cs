using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Utility;
using UnityEngine;
using Zenject;

public class CashierExtraAnimations : MonoBehaviour
{
	[Inject]
	private SexAnimationVisualizer _sexAnimationVisualizer;

	[Inject]
	private PlayerInfo _playerInfo;

	[SerializeField]
	private GameObject[] _veggiesOnCashier;

	[SerializeField]
	private string[] _extraAnimations;

	[SerializeField]
	private GameObject _fluids;

	private bool _bigActive;

	private void Start()
	{
		EventManager.AddListener<ChangedHeldItem, Dildo>(OnNewItem);
		EventManager.AddListener<SelectedAnimation, Pose>(OnAnimationSelect);
	}

	private void OnAnimationSelect(Pose animation)
	{
		Debug.Log(animation.Name);
		GameObject[] veggiesOnCashier = _veggiesOnCashier;
		for (int i = 0; i < veggiesOnCashier.Length; i++)
		{
			veggiesOnCashier[i].SetActive(value: false);
		}
		_fluids.SetActive(value: false);
		if (_extraAnimations.Contains(animation.Name))
		{
			_veggiesOnCashier[(int)_playerInfo.HeldItem].SetActive(value: true);
			_fluids.SetActive(value: true);
		}
	}

	private void OnNewItem(Dildo item)
	{
		switch (item)
		{
		case Dildo.None:
			_sexAnimationVisualizer._enabledExtra = new List<int>();
			break;
		case Dildo.Carrot:
		case Dildo.Cucumber:
			_sexAnimationVisualizer._enabledExtra = new List<int> { 0, 1 };
			break;
		default:
			_sexAnimationVisualizer._enabledExtra = new List<int> { 2, 3 };
			break;
		}
	}
}
