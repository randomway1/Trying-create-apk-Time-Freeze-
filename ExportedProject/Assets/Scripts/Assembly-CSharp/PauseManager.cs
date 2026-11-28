using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
	public bool Paused;

	public void OnPauseButton(InputAction.CallbackContext ctx)
	{
		if (ctx.performed)
		{
			if (!Paused)
			{
				Pause();
			}
			else
			{
				Unpause();
			}
		}
	}

	public void Pause()
	{
		Time.timeScale = 0f;
		Paused = true;
		EventManager.Trigger<ActuallyPaused>();
	}

	public void Unpause()
	{
		Time.timeScale = 1f;
		Paused = false;
		EventManager.Trigger<ActuallyUnpaused>();
	}
}
