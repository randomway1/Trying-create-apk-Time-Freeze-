using UnityEngine;
using Zenject;

public class MouseLook : MonoBehaviour
{
	[SerializeField]
	private Transform _target;

	[SerializeField]
	private MouseLookMode _mode;

	[SerializeField]
	private bool _smooth = true;

	[Space]
	[SerializeField]
	private float _sensitivity = 1f;

	[SerializeField]
	private float _smoothing = 3f;

	[Space]
	[SerializeField]
	private float _minX;

	[SerializeField]
	private float _maxX;

	[Space]
	[SerializeField]
	private float _minY;

	[SerializeField]
	private float _maxY;

	[Inject]
	private InputProvider _input;

	private float _absoluteRotationX;

	private float _absoluteRotationY;

	private float _smoothRotationX;

	private float _smoothRotationY;

	private Quaternion _originalRotation;

	private Quaternion _originalParentRotation;

	private InputActions InputActions => _input.InputActions;

	public bool Active { get; set; } = true;

	public Transform Target => _target;

	private void Start()
	{
		UpdateInititalRotation();
		Cursor.lockState = CursorLockMode.Locked;
	}

	private void Update()
	{
		if (Active)
		{
			Vector2 rawDelta = InputActions.Player.Look.ReadValue<Vector2>();
			Rotate(rawDelta);
		}
	}

	public void UpdateInititalRotation()
	{
		_originalParentRotation = base.transform.localRotation;
		_originalRotation = Target.localRotation;
	}

	private void Rotate(Vector2 rawDelta)
	{
		_absoluteRotationX += rawDelta.x * _sensitivity * 0.01f;
		_absoluteRotationY += rawDelta.y * _sensitivity * 0.01f;
		_absoluteRotationX = ClampAngle(_absoluteRotationX, _minX, _maxX);
		_absoluteRotationY = ClampAngle(_absoluteRotationY, _minY, _maxY);
		_smoothRotationX = Mathf.LerpAngle(_smoothRotationX, _absoluteRotationX, _smoothing);
		_smoothRotationY = Mathf.LerpAngle(_smoothRotationY, _absoluteRotationY, _smoothing);
		Quaternion quaternion;
		Quaternion quaternion2;
		if (_smooth)
		{
			quaternion = Quaternion.AngleAxis(_smoothRotationX, Vector3.up);
			quaternion2 = Quaternion.AngleAxis(_smoothRotationY, -Vector3.right);
		}
		else
		{
			quaternion = Quaternion.AngleAxis(_absoluteRotationX, Vector3.up);
			quaternion2 = Quaternion.AngleAxis(_absoluteRotationY, -Vector3.right);
		}
		if (_mode == MouseLookMode.Parent)
		{
			Target.localRotation = _originalRotation * quaternion2;
			base.transform.localRotation = _originalParentRotation * quaternion;
		}
		else
		{
			Target.localRotation = _originalRotation * quaternion * quaternion2;
		}
	}

	public static float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}
}
