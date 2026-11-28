using UnityEngine;

public class Gravity : MonoBehaviour
{
	[SerializeField]
	private Vector3 _gravity;

	[SerializeField]
	private float _stickingForce;

	private CharacterController _characterController;

	private Vector3 _verticalVelocity;

	private bool _isSticking;

	private void Start()
	{
		_characterController = GetComponent<CharacterController>();
	}

	public Vector3 GetVerticalVelocity()
	{
		if (!_characterController.isGrounded)
		{
			if (_isSticking)
			{
				_isSticking = false;
				_verticalVelocity = Vector3.zero;
			}
			_verticalVelocity += _gravity * Time.deltaTime * Time.deltaTime;
		}
		else
		{
			_isSticking = true;
			_verticalVelocity = _gravity.normalized * _stickingForce;
		}
		return _verticalVelocity;
	}
}
