using Assets.Scripts.Utility;
using UnityEngine;

public class TimeParticles : MonoBehaviour
{
	[SerializeField]
	private GameObject _particleSystem;

	private void Start()
	{
		EventManager.AddListener<TimePaused>(StartParticles);
		EventManager.AddListener<TimeUnpaused>(StopParticles);
		EventManager.AddListener<InteractedWithGirl, Girl>((Girl g) =>
		{
			StopParticles();
		});
		EventManager.AddListener<StoppedGirlInteraction, Girl>((Girl g) =>
		{
			StartParticles();
		});
	}

	private void StartParticles()
	{
		_particleSystem.SetActive(value: true);
	}

	private void StopParticles()
	{
		_particleSystem.SetActive(value: false);
	}
}
