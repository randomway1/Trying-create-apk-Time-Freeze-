using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class Watch : MonoBehaviour
{
	[SerializeField]
	private Animator _animator;

	[SerializeField]
	private AudioSource _timeStop;

	[SerializeField]
	private AudioSource _timeResume;

	[Inject]
	private TimeManager _timeManager;

	[Inject]
	private PauseManager _pauseManager;

	private static readonly int StoppingTime = Animator.StringToHash("StoppingTime");

	private bool _succeeded;

	private void Start()
	{
		EventManager.AddListener<TimePaused>(OnTimePause);
		EventManager.AddListener<TimeUnpaused>(OnTimeUnpaused);
	}

	private void OnEnable()
	{
		_animator.SetFloat("GlobalSpeed", (!_timeManager.TimePaused) ? 1 : 0);
	}

	private void OnTimeUnpaused()
	{
		_animator.SetFloat("GlobalSpeed", 1f);
		_succeeded = true;
		Stop();
	}

	private void OnTimePause()
	{
		_animator.SetFloat("GlobalSpeed", 0f);
		_succeeded = true;
		Stop();
	}

	public void PlayAnimation(InputAction.CallbackContext ctx)
	{
		if (_pauseManager.Paused || !SaveManager.CurrentSaveData.HasWatch)
		{
			return;
		}
		if (ctx.started)
		{
			Begin();
			if (!_timeManager.TimePaused)
			{
				_timeStop.Play();
			}
			else
			{
				_timeResume.Play();
			}
		}
		if (ctx.canceled)
		{
			Stop();
			if (!_succeeded)
			{
				_timeStop.Stop();
				_timeResume.Stop();
			}
			else
			{
				_succeeded = false;
			}
		}
	}

	private void Stop()
	{
		_animator.SetBool(StoppingTime, value: false);
	}

	private void Begin()
	{
		_animator.SetBool(StoppingTime, value: true);
	}
}
