using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
	[SerializeField]
	private AudioSource _footSteps;

	[SerializeField]
	private AudioSource _jump;

	[SerializeField]
	private JumpHandler _jumpHandler;

	[SerializeField]
	private Movement _movement;

	private void Start()
	{
		_jumpHandler.BeginJump.AddListener(OnJump);
	}

	private void OnJump()
	{
		_jump.Play();
	}

	private void Update()
	{
		if (_movement.HorizontalVelocity.magnitude > 0f)
		{
			if (!_footSteps.isPlaying)
			{
				_footSteps.Play();
			}
		}
		else if (_footSteps.isPlaying)
		{
			_footSteps.Pause();
		}
	}
}
