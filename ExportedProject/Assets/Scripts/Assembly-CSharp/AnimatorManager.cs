using Assets.Scripts.Utility;
using UnityEngine;
using Zenject;

public class AnimatorManager : MonoBehaviour
{
	[Inject]
	private GirlProvider _girlProvider;

	[Inject]
	private TimeManager _timeManager;

	private Animator[] _animators;

	private static readonly int GlobalSpeed = Animator.StringToHash("GlobalSpeed");

	private void Start()
	{
		_girlProvider.ExecuteAfterInitialization(Init);
		EventManager.AddListener<TimePaused>(OnPause);
		EventManager.AddListener<TimeUnpaused>(OnUnpause);
		OnUnpause();
	}

	private void OnPause()
	{
		Animator[] animators = _animators;
		for (int i = 0; i < animators.Length; i++)
		{
			animators[i].SetFloat(GlobalSpeed, 0f);
		}
	}

	private void OnUnpause()
	{
		Animator[] animators = _animators;
		for (int i = 0; i < animators.Length; i++)
		{
			animators[i].SetFloat(GlobalSpeed, 1f);
		}
	}

	private void Init()
	{
		_animators = _girlProvider.Animators;
	}
}
