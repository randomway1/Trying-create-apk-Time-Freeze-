using System.Collections;
using UnityEngine;
using Zenject;

public class DelayHelper
{
	[Inject]
	private TimeManager TimeManager;

	public IEnumerator WaitWithTimeStopped(float delay)
	{
		float t = 0f;
		while (t < 1f)
		{
			if (!TimeManager.TimePaused)
			{
				t += Time.deltaTime / delay;
			}
			yield return null;
		}
	}
}
