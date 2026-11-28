using Assets.Scripts.Utility;

public class TimeManager
{
	public bool TimePaused { get; private set; }

	public void PauseTime()
	{
		EventManager.Trigger<TimePaused>();
		TimePaused = true;
	}

	public void UnpauseTime()
	{
		EventManager.Trigger<TimeUnpaused>();
		TimePaused = false;
	}
}
