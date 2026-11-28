using UnityEngine;
using Zenject;

public class Movement : MonoBehaviour
{
	[Header("Ground")]
	[SerializeField]
	private float _friction;

	[SerializeField]
	private float _acceleration;

	[SerializeField]
	private float _maxVelocity;

	[Header("Air")]
	[SerializeField]
	private float _airFriction;

	[SerializeField]
	private float _airAcceleration;

	[SerializeField]
	private float _airMaxVelocity;

	[Inject]
	private InputProvider _input;

	private CharacterController _controller;

	private Gravity _gravity;

	private JumpHandler _jumpHandler;

	private bool _isJumping;

	private Vector3 _horizontalVelocity;

	private Vector3 _verticalVelocity;

	private InputActions InputActions => _input.InputActions;

	public bool Active { get; set; } = true;

	public Vector3 HorizontalVelocity => _horizontalVelocity;

	private void Start()
	{
		_controller = GetComponent<CharacterController>();
		_gravity = GetComponent<Gravity>();
		_jumpHandler = GetComponent<JumpHandler>();
		_jumpHandler.Jumping.AddListener(OnJump);
		_jumpHandler.FinishedJump.AddListener(OnJumpEnd);
	}

	private void Update()
	{
		if (!Active)
		{
			_horizontalVelocity = Vector3.zero;
			return;
		}
		Vector2 vector = InputActions.Player.Move.ReadValue<Vector2>();
		Vector3 vector2 = Vector3.zero;
		if (vector != Vector2.zero)
		{
			Vector3 direction = new Vector3(vector.x, 0f, vector.y);
			direction = base.transform.TransformDirection(direction);
			direction *= _maxVelocity * Time.deltaTime;
			if (_controller.isGrounded)
			{
				vector2 = ApplyFriction(_horizontalVelocity, _friction);
				vector2 = AccelerateHorizontal(direction, vector2, _acceleration, _maxVelocity);
			}
			else
			{
				vector2 = ApplyFriction(_horizontalVelocity, _airFriction);
				vector2 = AccelerateHorizontal(direction, vector2, _airAcceleration, _airMaxVelocity);
			}
		}
		else if (!_controller.isGrounded)
		{
			vector2 = _horizontalVelocity;
		}
		_horizontalVelocity = vector2;
		if (!_isJumping)
		{
			_verticalVelocity = _gravity.GetVerticalVelocity();
		}
		Vector3 vector3 = vector2 + _verticalVelocity;
		if (vector3 != Vector3.zero)
		{
			_controller.Move(vector3);
		}
	}

	private Vector3 ApplyFriction(Vector3 previousVelocity, float friction)
	{
		float magnitude = previousVelocity.magnitude;
		if (magnitude != 0f)
		{
			float num = magnitude * friction * Time.deltaTime;
			previousVelocity *= Mathf.Max(magnitude - num, 0f) / magnitude;
		}
		return previousVelocity;
	}

	private Vector3 AccelerateHorizontal(Vector3 desiredVelocity, Vector3 previousVelocity, float acceleration, float maxVelocity)
	{
		float num = Vector3.Dot(previousVelocity, desiredVelocity);
		float num2 = acceleration * Time.deltaTime;
		if (num + num2 > maxVelocity * Time.deltaTime)
		{
			num2 = maxVelocity * Time.deltaTime - num;
		}
		return previousVelocity + desiredVelocity.normalized * num2 * Time.deltaTime;
	}

	private void OnJump(Vector3 velocity)
	{
		_isJumping = true;
		_verticalVelocity = velocity;
	}

	private void OnJumpEnd()
	{
		_isJumping = false;
	}
}
