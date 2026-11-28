using System.Collections;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Audio;
using Zenject;

public class SoundManager : MonoBehaviour
{
	[SerializeField]
	private AudioMixer _mixer;

	[SerializeField]
	private AudioSource _fx;

	[SerializeField]
	private SoundsDB _soundsDB;

	[Inject]
	private SaveManager _saveManager;

	private AudioMixerSnapshot _normal;

	private AudioMixerSnapshot _timeStopped;

	private AudioMixerSnapshot _paused;

	private AudioMixerSnapshot _beforePause;

	private AudioMixerSnapshot _current;

	private string _pausableroot = "PausableRoot";

	private void Start()
	{
		_normal = _mixer.FindSnapshot("Normal");
		_timeStopped = _mixer.FindSnapshot("TimeStopped");
		_paused = _mixer.FindSnapshot("Paused1");
		_current = _normal;
		EventManager.AddListener<TimePaused>(OnTimeStop);
		EventManager.AddListener<TimeUnpaused>(OnTimeResume);
		EventManager.AddListener<ActuallyPaused>(OnPause);
		EventManager.AddListener<ActuallyUnpaused>(OnUnpause);
		_saveManager.SubscribeToInitialization(Init);
	}

	private void Init()
	{
		if (!SaveManager.CurrentSaveData.SoundsOn)
		{
			DisableMasterSound();
		}
		if (!SaveManager.CurrentSaveData.MusicOn)
		{
			DisableMusic();
		}
	}

	private void OnPause()
	{
		_beforePause = _current;
		_paused.TransitionTo(0.1f);
		_current = _paused;
		AudioListener.pause = true;
	}

	private void OnUnpause()
	{
		_beforePause.TransitionTo(0.1f);
		_current = _beforePause;
		AudioListener.pause = false;
	}

	public bool ToggleMasterSound()
	{
		if (SaveManager.CurrentSaveData.SoundsOn)
		{
			DisableMasterSound();
		}
		else
		{
			EnableMasterSound();
		}
		return SaveManager.CurrentSaveData.SoundsOn;
	}

	private void EnableMasterSound()
	{
		_mixer.SetFloat("MasterVolume", 0f);
		SaveManager.CurrentSaveData.SoundsOn = true;
	}

	private void DisableMasterSound()
	{
		_mixer.SetFloat("MasterVolume", -80f);
		SaveManager.CurrentSaveData.SoundsOn = false;
	}

	public bool ToggleMusic()
	{
		if (SaveManager.CurrentSaveData.MusicOn)
		{
			DisableMusic();
		}
		else
		{
			EnableMusic();
		}
		return SaveManager.CurrentSaveData.MusicOn;
	}

	private void EnableMusic()
	{
		_mixer.SetFloat("MusicVolume", 0f);
		SaveManager.CurrentSaveData.MusicOn = true;
	}

	private void DisableMusic()
	{
		_mixer.SetFloat("MusicVolume", -80f);
		SaveManager.CurrentSaveData.MusicOn = false;
	}

	public void PlaySound(string sound)
	{
		SoundsDB.SoundPair[] sounds = _soundsDB.Sounds;
		foreach (SoundsDB.SoundPair soundPair in sounds)
		{
			if (soundPair.Name == sound)
			{
				_fx.PlayOneShot(soundPair.Sound, soundPair.Volume);
				_fx.pitch = 1f;
			}
		}
	}

	public void PlaySoundDelayed(string sound, float delay)
	{
		StartCoroutine(PlayDelayedCoroutine(sound, delay));
	}

	private IEnumerator PlayDelayedCoroutine(string sound, float delay)
	{
		yield return new WaitForSeconds(delay);
		PlaySound(sound);
	}

	public void PlayRandomSound(string sound)
	{
		SoundsDB.MultipleSoundPair[] randomizedSounds = _soundsDB.RandomizedSounds;
		foreach (SoundsDB.MultipleSoundPair multipleSoundPair in randomizedSounds)
		{
			if (multipleSoundPair.Name == sound)
			{
				int num = Random.Range(0, multipleSoundPair.Sounds.Length);
				float num2 = Random.Range(-0.2f, 0.2f);
				_fx.PlayOneShot(multipleSoundPair.Sounds[num], multipleSoundPair.Volume);
				_fx.pitch = 1f + num2;
			}
		}
	}

	private void OnTimeStop()
	{
		_timeStopped.TransitionTo(0.2f);
		_current = _timeStopped;
	}

	private void OnTimeResume()
	{
		_normal.TransitionTo(0.2f);
		_current = _normal;
	}
}
