using System.Collections.Generic;
using Assets.Scripts.Utility;
using UnityEngine;
using Zenject;

public class GirlInteractable : Interactable
{
	[Inject]
	private TimeManager _timeManager;

	[Inject]
	private FocusHandler _focusHandler;

	[SerializeField]
	private Highlightable _outlineHighlightable;

	[SerializeField]
	private GameObject[] _focusedColliders;

	private bool[] _wasActive;

	private void Start()
	{
		EventManager.AddListener<TimePaused>(() =>
		{
			base.Active = true;
		});
		EventManager.AddListener<TimeUnpaused>(() =>
		{
			base.Active = false;
		});
		EventManager.AddListener<StoppedGirlInteraction, Girl>(OnStopInteraction);
		Collider[] componentsInChildren = GetComponentsInChildren<Collider>();
		List<GameObject> list = new List<GameObject>();
		Collider[] array = componentsInChildren;
		foreach (Collider collider in array)
		{
			if (collider.gameObject.layer == 6)
			{
				list.Add(collider.gameObject);
			}
		}
		_focusedColliders = list.ToArray();
		_wasActive = new bool[_focusedColliders.Length];
		for (int num2 = 0; num2 < _focusedColliders.Length; num2++)
		{
			GameObject gameObject = _focusedColliders[num2];
			_wasActive[num2] = gameObject.activeSelf;
			gameObject.SetActive(value: false);
		}
	}

	private void OnStopInteraction(Girl walkingGirl)
	{
		_outlineHighlightable.Active = true;
	}

	public override void Interact()
	{
		Girl component = GetComponent<Girl>();
		_focusHandler.CurrentGirl = component;
		EventManager.Trigger<InteractedWithGirl, Girl>(component);
		_outlineHighlightable.Active = false;
		for (int i = 0; i < _focusedColliders.Length; i++)
		{
			_focusedColliders[i].SetActive(_wasActive[i]);
		}
	}
}
