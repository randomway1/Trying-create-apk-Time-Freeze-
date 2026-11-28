using System.Collections;
using TMPro;
using UnityEngine;
using Zenject;

public class MainMenu : MonoBehaviour
{
	[SerializeField]
	private TMP_Text _musicOn;

	[SerializeField]
	private TMP_Text _soundsOn;

	[SerializeField]
	private UITransition _uiTransition;

	[Inject]
	private SimpleSceneLoader _loader;

	[Inject]
	private SoundManager _soundManager;

	[Inject]
	private SaveManager _saveManager;

	private void Start()
	{
		_saveManager.SubscribeToInitialization(Init);
	}

	private void Init()
	{
		if (SaveManager.CurrentSaveData.SoundsOn)
		{
			SetSoundsOn();
		}
		else
		{
			SetSoundsOff();
		}
		if (SaveManager.CurrentSaveData.MusicOn)
		{
			SetMusicTextOn();
		}
		else
		{
			SetMusicTextOFf();
		}
	}

	public void Play()
	{
		StartCoroutine(LoadStart());
	}

	private IEnumerator LoadStart()
	{
		AsyncOperation op = _loader.LoadSceneAsync("New Scene");
		op.allowSceneActivation = false;
		_uiTransition.Close();
		yield return new WaitForSeconds(_uiTransition.Duration);
		op.allowSceneActivation = true;
	}

	public void Quit()
	{
		Application.Quit();
	}

	public void ToggleSounds()
	{
		if (_soundManager.ToggleMasterSound())
		{
			SetSoundsOn();
		}
		else
		{
			SetSoundsOff();
		}
	}

	public void ToggleMusic()
	{
		if (_soundManager.ToggleMusic())
		{
			SetMusicTextOn();
		}
		else
		{
			SetMusicTextOFf();
		}
	}

	private void SetSoundsOff()
	{
		_soundsOn.text = "Sounds: OFF";
	}

	private void SetSoundsOn()
	{
		_soundsOn.text = "Sounds: ON";
	}

	private void SetMusicTextOFf()
	{
		_musicOn.text = "Music: OFF";
	}

	private void SetMusicTextOn()
	{
		_musicOn.text = "Music: ON";
	}
}
