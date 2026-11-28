using Assets.Scripts.Services;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class FocusedMovement : MonoBehaviour
{
	[SerializeField]
	private float _minDistance = 0.3f;

	[SerializeField]
	private float _maxDistance = 5f;

	[SerializeField]
	private float _minAngle = 0.3f;

	[SerializeField]
	private float _maxAngle = 5f;

	[SerializeField]
	private float _speed;

	[SerializeField]
	private MouseLook _mouseLook;

	[SerializeField]
	private Camera _camera;

	[Inject]
	private InputProvider _input;

	public bool Active { get; set; }

	private void Start()
	{
		_mouseLook.Active = false;
	}

	public void Align(Quaternion rotation)
	{
		_mouseLook.Target.rotation = rotation;
		Vector3 localEulerAngles = _mouseLook.Target.localEulerAngles;
		localEulerAngles.x = 0f;
		_mouseLook.Target.localEulerAngles = localEulerAngles;
		_mouseLook.UpdateInititalRotation();
	}

	public void OnRMB(InputAction.CallbackContext ctx)
	{
		if (Active)
		{
			if (ctx.started)
			{
				EnableMouseLook();
			}
			else if (ctx.canceled)
			{
				DisableMouseLook();
			}
		}
	}

	private void Update()
	{
		if (Active)
		{
			float scroll = _input.InputActions.Focused.Scroll.ReadValue<float>();
			MagnifyByMoving(scroll);
		}
	}

	private void MagnifyByAngle(float scroll)
	{
		float num = _camera.fieldOfView;
		if (scroll > 0f)
		{
			num -= _speed * Time.deltaTime;
		}
		if (scroll < 0f)
		{
			num += _speed * Time.deltaTime;
		}
		num = Mathf.Clamp(num, _minAngle, _maxAngle);
		_camera.fieldOfView = num;
	}

	private void MagnifyByMoving(float scroll)
	{
		float num = Vector3.Distance(_camera.transform.position, _mouseLook.Target.transform.position);
		if (scroll > 0f && num > _minDistance - _speed * Time.deltaTime)
		{
			_camera.transform.localPosition += Vector3.forward * _speed * Time.deltaTime;
		}
		if (scroll < 0f && num < _maxDistance + _speed * Time.deltaTime)
		{
			_camera.transform.localPosition -= Vector3.forward * _speed * Time.deltaTime;
		}
	}

	private void EnableMouseLook()
	{
		if (Active)
		{
			CursorManager.LockCursor();
			_mouseLook.Active = true;
		}
	}

	private void DisableMouseLook()
	{
		if (Active)
		{
			CursorManager.FreeCursor();
			_mouseLook.Active = false;
		}
	}
}
