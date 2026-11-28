using Assets.Scripts.Services;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using Zenject;

public class PauseMenu : MonoBehaviour
{
	private bool _previousCursorLocked;

	[SerializeField]
	private Menu _menu;

	[SerializeField]
	private TMP_Text _musicOn;

	[SerializeField]
	private TMP_Text _soundsOn;

	[Inject]
	private PauseManager _pauseManager;

	[Inject]
	private SoundManager _soundManager;

	[Inject]
	private SimpleSceneLoader _loader;

	[Inject]
	private SaveManager _saveManager;

	private void Awake()
	{
		EventManager.AddListener<ActuallyPaused>(OnPaused);
		EventManager.AddListener<ActuallyUnpaused>(OnUnpaused);
		CursorManager.LockCursor();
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

	private void OnPaused()
	{
		_previousCursorLocked = CursorManager.IsLocked;
		CursorManager.FreeCursor();
		_menu.Show();
	}

	private void OnUnpaused()
	{
		if (_previousCursorLocked)
		{
			CursorManager.LockCursor();
		}
		else
		{
			CursorManager.FreeCursor();
		}
		_menu.Hide();
	}

	public void Resume()
	{
		_pauseManager.Unpause();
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

	private void SetSoundsOff()
	{
		_soundsOn.text = "Sounds: OFF";
	}

	private void SetSoundsOn()
	{
		_soundsOn.text = "Sounds: ON";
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

	private void SetMusicTextOFf()
	{
		_musicOn.text = "Music: OFF";
	}

	private void SetMusicTextOn()
	{
		_musicOn.text = "Music: ON";
	}

	public void Quit()
	{
		_loader.LoadSceneAsync("MainMenu");
		_pauseManager.Unpause();
		CursorManager.FreeCursor();
		SaveManager.Save();
	}
}
