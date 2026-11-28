using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class StopTime : MonoBehaviour
{
	[Inject]
	private TimeManager _timeManager;

	[Inject]
	private PauseManager _pauseManager;

	public bool _hasWatch;

	public void Start()
	{
		Shader.SetGlobalFloat("_MaxDistance", 0.5f);
		Shader.SetGlobalFloat("_MinDistance", 0.2f);
	}

	public void ToggleTime(InputAction.CallbackContext ctx)
	{
		if (!_pauseManager.Paused && SaveManager.CurrentSaveData.HasWatch && ctx.performed)
		{
			if (_timeManager.TimePaused)
			{
				_timeManager.UnpauseTime();
			}
			else
			{
				_timeManager.PauseTime();
			}
		}
	}
}
