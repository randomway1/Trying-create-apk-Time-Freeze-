using System.Collections.Generic;
using Assets.Scripts.Utility;
using UnityEngine;

public class SoundStopManager : MonoBehaviour
{
	[SerializeField]
	private Transform _pausableRoot;

	private List<AudioSource> _pausable = new List<AudioSource>();

	private void Start()
	{
		foreach (Transform item in _pausableRoot)
		{
			if (item.TryGetComponent<AudioSource>(out var component))
			{
				_pausable.Add(component);
			}
		}
		EventManager.AddListener<TimePaused>(OnTimeStop);
		EventManager.AddListener<TimeUnpaused>(OnTimeResume);
	}

	private void OnTimeStop()
	{
		foreach (AudioSource item in _pausable)
		{
			item.Pause();
		}
	}

	private void OnTimeResume()
	{
		foreach (AudioSource item in _pausable)
		{
			item.Play();
		}
	}
}
