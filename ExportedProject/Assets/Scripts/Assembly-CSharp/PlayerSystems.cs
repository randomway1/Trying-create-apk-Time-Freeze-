using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSystems : MonoBehaviour
{
	private struct MovementStateInfo
	{
		public bool Movement;

		public bool FocusedMovement;

		public bool MouseLook;

		public bool Jump;

		public bool RayCaster;

		public bool FocusedRayCaster;
	}

	[SerializeField]
	private Movement _movement;

	[SerializeField]
	private Gravity _gravityHandler;

	[SerializeField]
	private JumpHandler _jumpHandler;

	[SerializeField]
	private MouseLook _mouseLook;

	[SerializeField]
	private FocusedMovement _focusedMovement;

	[SerializeField]
	private PlayerInput _worldInput;

	[SerializeField]
	private Raycaster _worldRaycaster;

	[SerializeField]
	private PlayerInput _focusedInput;

	[SerializeField]
	private FocusedRaycaster _focusedRaycaster;

	private MovementStateInfo _beforePause;

	public PlayerInput WorldInput => _worldInput;

	private void Start()
	{
		EventManager.AddListener<ActuallyPaused>(OnPause);
		EventManager.AddListener<ActuallyUnpaused>(OnUnpause);
	}

	private void OnPause()
	{
		_beforePause = new MovementStateInfo
		{
			Movement = _movement.Active,
			FocusedMovement = _focusedMovement.Active,
			MouseLook = _mouseLook.Active,
			Jump = _jumpHandler.Active,
			RayCaster = _worldRaycaster.Active,
			FocusedRayCaster = _focusedRaycaster.Active
		};
		DisableNormalMovement();
		DisableWorldInteractions();
		DisableFocusedInteractions();
		_focusedRaycaster.Active = false;
		_focusedMovement.Active = false;
	}

	private void OnUnpause()
	{
		_movement.Active = _beforePause.Movement;
		_focusedMovement.Active = _beforePause.FocusedMovement;
		_mouseLook.Active = _beforePause.MouseLook;
		_jumpHandler.Active = _beforePause.Jump;
		if (_beforePause.RayCaster)
		{
			_worldRaycaster.Enable();
		}
		else
		{
			_worldRaycaster.Disable();
		}
		_focusedRaycaster.Active = _beforePause.FocusedRayCaster;
	}

	public void DisableWorldInput()
	{
		WorldInput.DeactivateInput();
		DisableNormalMovement();
		DisableWorldInteractions();
	}

	public void EnableWorldInput()
	{
		WorldInput.ActivateInput();
		EnableNormalMovement();
		EnableWorldInteractions();
	}

	public void DisableNormalMovement()
	{
		_movement.Active = false;
		_mouseLook.Active = false;
		_jumpHandler.Active = false;
	}

	public void EnableNormalMovement()
	{
		_movement.Active = true;
		_mouseLook.Active = true;
		_jumpHandler.Active = true;
	}

	public void DisableWorldInteractions()
	{
		_worldRaycaster.Disable();
	}

	public void EnableWorldInteractions()
	{
		_worldRaycaster.Enable();
	}

	public void DisableFocusedInteractions()
	{
		_focusedRaycaster.Active = false;
	}

	public void EnableFocusedInteractions()
	{
		_focusedRaycaster.Active = true;
	}
}
