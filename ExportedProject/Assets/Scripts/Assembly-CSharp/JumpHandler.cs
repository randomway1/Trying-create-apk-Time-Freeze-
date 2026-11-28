using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class JumpHandler : MonoBehaviour
{
	[HideInInspector]
	public UnityEvent BeginJump = new UnityEvent();

	[HideInInspector]
	public UnityEvent<Vector3> Jumping = new UnityEvent<Vector3>();

	[HideInInspector]
	public UnityEvent FinishedJump = new UnityEvent();

	[SerializeField]
	private AnimationCurve _rawJumpCurve;

	[SerializeField]
	private float _jumpHeight;

	[SerializeField]
	private float _jumpDuration;

	[SerializeField]
	private LayerMask _notPlayer;

	private CharacterController _characterController;

	private AnimationCurve _normalizedJumpCurve;

	private IEnumerator _jumpCoroutine;

	public bool Active { get; set; } = true;

	private void Start()
	{
		_characterController = GetComponent<CharacterController>();
		_normalizedJumpCurve = NormalizeCurve(_rawJumpCurve);
	}

	public void OnJump(InputAction.CallbackContext context)
	{
		if (Active && context.started)
		{
			Jump();
		}
	}

	private void Jump()
	{
		if (_characterController.isGrounded)
		{
			BeginJump?.Invoke();
			_jumpCoroutine = JumpCoroutine(_normalizedJumpCurve);
			StartCoroutine(_jumpCoroutine);
		}
	}

	private IEnumerator JumpCoroutine(AnimationCurve curve)
	{
		float t = Time.fixedDeltaTime / _jumpDuration;
		while (t < 1f)
		{
			if (MustInterruptJump())
			{
				_jumpCoroutine = null;
				FinishedJump.Invoke();
				yield break;
			}
			float y = (curve.Evaluate(t) - curve.Evaluate(t - Time.fixedDeltaTime / _jumpDuration)) * _jumpHeight;
			Vector3 arg = new Vector3(0f, y, 0f);
			Jumping?.Invoke(arg);
			t += Time.fixedDeltaTime / _jumpDuration;
			yield return new WaitForFixedUpdate();
		}
		FinishedJump?.Invoke();
	}

	private bool MustInterruptJump()
	{
		return Physics.BoxCast(_characterController.transform.position + Vector3.up * _characterController.height, new Vector3(0.1f, 0.1f, 0.1f), Vector3.up, Quaternion.identity, 0.1f, _notPlayer);
	}

	private AnimationCurve NormalizeCurve(AnimationCurve curve)
	{
		curve = SetStartToZero(curve);
		Keyframe[] keys = curve.keys;
		float num = 1f / curve.keys[curve.length - 1].time;
		for (int i = 0; i < keys.Length; i++)
		{
			keys[i].time *= num;
		}
		float verticalRatio = GetVerticalRatio(curve);
		for (int j = 0; j < keys.Length; j++)
		{
			keys[j].value *= verticalRatio;
			keys[j].inTangent /= num;
			keys[j].outTangent /= num;
		}
		return new AnimationCurve(keys);
	}

	private float GetVerticalRatio(AnimationCurve curve)
	{
		float maxValue = GetMaxValue(curve);
		return 1f / maxValue;
	}

	private float GetMaxValue(AnimationCurve curve)
	{
		float time = curve.keys[^1].time;
		float num = float.NegativeInfinity;
		float num2 = 0.01f;
		num2 *= time;
		for (float num3 = 0f; num3 < time; num3 += num2)
		{
			float num4 = curve.Evaluate(num3);
			if (num4 > num)
			{
				num = num4;
			}
		}
		return num;
	}

	private AnimationCurve SetStartToZero(AnimationCurve curve)
	{
		Keyframe[] keys = curve.keys;
		if (keys[0].value != 0f)
		{
			float num = 0f - keys[0].value;
			for (int i = 0; i < keys.Length; i++)
			{
				keys[i].value += num;
			}
		}
		if (keys[0].time != 0f)
		{
			float num2 = 0f - keys[0].time;
			for (int j = 0; j < keys.Length; j++)
			{
				keys[j].time += num2;
			}
		}
		return new AnimationCurve(keys);
	}

	public void InterruptJump()
	{
		if (_jumpCoroutine != null)
		{
			StopCoroutine(_jumpCoroutine);
			_jumpCoroutine = null;
			FinishedJump?.Invoke();
		}
	}
}
