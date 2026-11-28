using Assets.Scripts.Services;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class FocusHandler : MonoBehaviour
{
	[SerializeField]
	private GameObject _root;

	[SerializeField]
	private GameObject _mainCamera;

	[SerializeField]
	private FocusedMovement _focusedMovement;

	[SerializeField]
	private PlayerInput _input;

	[SerializeField]
	private FocusedRaycaster _raycaster;

	[SerializeField]
	private Watch _watch;

	[SerializeField]
	private GameObject _itemRoot;

	[Inject]
	private PlayerSystems _playerSystems;

	private Girl _currentGirl;

	public bool Active { get; private set; }

	public bool Focused { get; private set; }

	public Girl CurrentGirl
	{
		get
		{
			return _currentGirl;
		}
		set
		{
			_currentGirl = value;
		}
	}

	private void Start()
	{
		EventManager.AddListener<InteractedWithGirl, Girl>(OnGirlInteraction);
		Active = false;
		_focusedMovement.Active = false;
	}

	private void OnGirlInteraction(Girl walkingGirl)
	{
		FocusAlign(walkingGirl.transform);
	}

	private void FocusAlign(Transform girlTransform)
	{
		Focus(girlTransform);
		_focusedMovement.Align(_mainCamera.transform.rotation);
	}

	public void Focus(Transform girlTransform)
	{
		_raycaster.Active = true;
		_playerSystems.WorldInput.SwitchCurrentActionMap("Focused");
		_mainCamera.SetActive(value: false);
		_root.transform.position = girlTransform.position;
		_root.transform.rotation = Quaternion.LookRotation(girlTransform.forward);
		_root.SetActive(value: true);
		CursorManager.FreeCursor();
		Active = true;
		_watch.gameObject.SetActive(value: false);
		_itemRoot.gameObject.SetActive(value: false);
		if (CurrentGirl is WalkingGirl walkingGirl)
		{
			walkingGirl.Agent.enabled = false;
		}
		_focusedMovement.Active = true;
		Focused = true;
	}

	public void Unfocus()
	{
		EventManager.Trigger<StoppedGirlInteraction, Girl>(CurrentGirl);
		_raycaster.Active = false;
		_playerSystems.WorldInput.SwitchCurrentActionMap("Player");
		_mainCamera.SetActive(value: true);
		_root.SetActive(value: false);
		CursorManager.LockCursor();
		_focusedMovement.Active = false;
		_watch.gameObject.SetActive(value: true);
		_itemRoot.gameObject.SetActive(value: true);
		if (CurrentGirl is WalkingGirl walkingGirl)
		{
			walkingGirl.Agent.enabled = true;
		}
		Focused = false;
	}
}
